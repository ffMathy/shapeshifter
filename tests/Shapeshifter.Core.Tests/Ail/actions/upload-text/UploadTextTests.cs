// ail-derived-from: UploadText@49c42f8e822b5d21
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the UploadText node's examples.</summary>
public sealed class UploadTextTests
{
    private const string Link = "https://files.catbox.moe/abc123.txt";

    private static readonly byte[] ByteOrderMark = [0xEF, 0xBB, 0xBF];

    /// <summary>The file part of one upload, as Catbox received it.</summary>
    private sealed record Upload(string? FileName, string? MediaType, byte[] Bytes);

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body) };

    private static Upload ReadUpload(HttpRequestMessage request)
    {
        var form = Assert.IsType<MultipartFormDataContent>(request.Content);
        foreach (var part in form)
        {
            ContentDispositionHeaderValue? disposition = part.Headers.ContentDisposition;
            if (disposition?.Name?.Trim('"') != "fileToUpload")
            {
                continue;
            }

            using var stream = part.ReadAsStream();
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            var fileName = (disposition.FileNameStar ?? disposition.FileName)?.Trim('"');
            return new Upload(fileName, part.Headers.ContentType?.ToString(), buffer.ToArray());
        }

        throw new InvalidOperationException("The request holds no fileToUpload part.");
    }

    private static byte[] WithByteOrderMark(string text) =>
        [.. ByteOrderMark, .. Encoding.UTF8.GetBytes(text)];

    [Fact(DisplayName = "example 1: ExecuteAsync(text \"héllo wörld\" captured 2026-11-20 13:05:09 local) => uploads \"Text 2026-11-20 13.05.09.txt\" as text/plain; charset=utf-8, holding EF BB BF then \"héllo wörld\" in UTF-8")]
    public async Task Example1UploadsTextFileWithByteOrderMark()
    {
        using var harness = new ActionTestHarness();
        Upload? upload = null;
        harness.Handler.Respond = request =>
        {
            upload = ReadUpload(request);
            return Answer(HttpStatusCode.OK, Link);
        };
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "héllo wörld" });
        item.CapturedAt = new DateTimeOffset(new DateTime(2026, 11, 20, 13, 5, 9, DateTimeKind.Local));
        var action = new UploadTextAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.NotNull(upload);
        Assert.Equal("Text 2026-11-20 13.05.09.txt", upload.FileName);
        Assert.Equal("text/plain; charset=utf-8", upload.MediaType);
        Assert.Equal(WithByteOrderMark("héllo wörld"), upload.Bytes);
    }

    [Fact(DisplayName = "example 2: Catbox answers 200 \"https://files.catbox.moe/abc123.txt\" => pastes the text \"https://files.catbox.moe/abc123.txt\", and adds it to the history as its newest item")]
    public async Task Example2PastesLinkAndAddsItToHistory()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some log" });
        var action = new UploadTextAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal(Link, written.Text);
        Assert.Null(written.Image);
        Assert.Empty(written.Files);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(Link, harness.History.Items[0].Snapshot.Text);
    }

    [Fact(DisplayName = "example 3: ExecuteAsync(the same item again) => no second upload; the link remembered for that item is pasted again")]
    public async Task Example3SameItemAgainPastesRememberedLink()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some snippet" });
        var action = new UploadTextAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);
        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.Equal(2, harness.Backend.Writes.Count);
        Assert.Equal(Link, harness.Backend.Writes[1].Text);
        Assert.Equal(2, harness.Paste.Calls);
        Assert.Equal(Link, harness.History.Items[0].Snapshot.Text);
    }

    [Fact(DisplayName = "example 4: Catbox answers 412 \"Invalid uploader\" => HttpRequestException; nothing pasted, nothing added to the history")]
    public async Task Example4RefusedUploadPastesNothing()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.PreconditionFailed, "Invalid uploader");
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some message" });
        var historyCount = harness.History.Items.Count;
        var action = new UploadTextAction();

        await Assert.ThrowsAsync<HttpRequestException>(
            () => action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct));

        Assert.Empty(harness.Backend.Writes);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Equal(historyCount, harness.History.Items.Count);
    }

    [Fact(DisplayName = "example 5: CanExecute(text \"   \") => false")]
    public void Example5WhitespaceTextCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "   " });
        var action = new UploadTextAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 6: CanExecute(raw \"text/html\" only, no plain text) => false")]
    public void Example6NoPlainTextCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot());
        var action = new UploadTextAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"caption\" + image, as office suites copy) => true; the text is uploaded, not the image")]
    public async Task Example7TextWithImageUploadsTheText()
    {
        using var harness = new ActionTestHarness();
        Upload? upload = null;
        harness.Handler.Respond = request =>
        {
            upload = ReadUpload(request);
            return Answer(HttpStatusCode.OK, Link);
        };
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "caption", Image = new byte[] { 0x89, 0x50, 0x4E, 0x47 } });
        var action = new UploadTextAction();

        Assert.True(action.CanExecute(item));

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.NotNull(upload);
        Assert.Equal("text/plain; charset=utf-8", upload.MediaType);
        Assert.Equal(WithByteOrderMark("caption"), upload.Bytes);
    }
}
