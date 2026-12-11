// ail-derived-from: UploadText@c4fe99f0f5c19762
using System.Net;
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

    private sealed record Upload(string? FileName, string? MediaType, string? CharSet, byte[] Data);

    private static string? Unquote(string? value) => value?.Trim('"');

    private static Upload? ReadUpload(HttpRequestMessage request)
    {
        if (request.Content is not MultipartFormDataContent multipart)
        {
            return null;
        }

        foreach (var part in multipart)
        {
            var disposition = part.Headers.ContentDisposition;
            if (disposition is null || Unquote(disposition.Name) != "fileToUpload")
            {
                continue;
            }

            using var stream = part.ReadAsStream();
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            var fileName = disposition.FileNameStar ?? Unquote(disposition.FileName);
            return new Upload(
                fileName,
                part.Headers.ContentType?.MediaType,
                part.Headers.ContentType?.CharSet,
                buffer.ToArray());
        }

        return null;
    }

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body) };

    private static byte[] WithBom(string text) => [0xEF, 0xBB, 0xBF, .. Encoding.UTF8.GetBytes(text)];

    [Fact(DisplayName = "example 1: ExecuteAsync(text \"héllo wörld\" captured 2026-11-20 13:05:09 local) => uploads \"Text 2026-11-20 13.05.09.txt\" as text/plain; charset=utf-8, holding EF BB BF then \"héllo wörld\" in UTF-8")]
    public async Task Example1UploadsNamedTextFileWithByteOrderMark()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "héllo wörld" });
        item.CapturedAt = new DateTimeOffset(new DateTime(2026, 11, 20, 13, 5, 9, DateTimeKind.Local));
        Upload? upload = null;
        harness.Handler.Respond = request =>
        {
            upload = ReadUpload(request);
            return Answer(HttpStatusCode.OK, Link);
        };

        await new UploadTextAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.NotNull(upload);
        Assert.Equal("Text 2026-11-20 13.05.09.txt", upload.FileName);
        Assert.Equal("text/plain", upload.MediaType);
        Assert.Equal("utf-8", upload.CharSet);
        Assert.Equal(WithBom("héllo wörld"), upload.Data);
    }

    [Fact(DisplayName = "example 2: Catbox answers 200 \"https://files.catbox.moe/abc123.txt\" => pastes the text \"https://files.catbox.moe/abc123.txt\", and adds it to the history as its newest item")]
    public async Task Example2PastesLinkAndAddsItToHistory()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some log" });
        var countBefore = harness.History.Items.Count;
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);

        await new UploadTextAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Equal(1, harness.Paste.Calls);
        Assert.NotEmpty(harness.Backend.Writes);
        var written = harness.Backend.Writes[harness.Backend.Writes.Count - 1];
        Assert.Equal(Link, written.Text);
        Assert.Null(written.Image);
        Assert.Empty(written.Files);
        Assert.Equal(countBefore + 1, harness.History.Items.Count);
        Assert.Equal(Link, harness.History.Items[0].Snapshot.Text);
    }

    [Fact(DisplayName = "example 3: ExecuteAsync(the same item again) => no second upload; the link remembered for that item is pasted again")]
    public async Task Example3SameItemIsUploadedOnlyOnce()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some log" });
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);
        var action = new UploadTextAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);
        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.Equal(2, harness.Paste.Calls);
        Assert.Equal(Link, harness.Backend.Writes[harness.Backend.Writes.Count - 1].Text);
    }

    [Fact(DisplayName = "example 4: Catbox answers 412 \"Invalid uploader\" => HttpRequestException; nothing pasted, nothing added to the history")]
    public async Task Example4RefusedUploadThrowsAndPastesNothing()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "some log" });
        var countBefore = harness.History.Items.Count;
        harness.Handler.Respond = _ => Answer(HttpStatusCode.PreconditionFailed, "Invalid uploader");

        await Assert.ThrowsAnyAsync<HttpRequestException>(
            () => new UploadTextAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct));

        Assert.Equal(0, harness.Paste.Calls);
        Assert.Empty(harness.Backend.Writes);
        Assert.Equal(countBefore, harness.History.Items.Count);
    }

    [Fact(DisplayName = "example 5: CanExecute(text \"   \") => false")]
    public void Example5WhitespaceTextCannotBeUploaded()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "   " });

        Assert.False(new UploadTextAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 6: CanExecute(raw \"text/html\" only, no plain text) => false")]
    public void Example6NoPlainTextCannotBeUploaded()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot());

        Assert.False(new UploadTextAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"caption\" + image, as office suites copy) => true; the text is uploaded, not the image")]
    public async Task Example7TextWithImageUploadsTheText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "caption", Image = [1, 2, 3, 4] });
        Upload? upload = null;
        harness.Handler.Respond = request =>
        {
            upload = ReadUpload(request);
            return Answer(HttpStatusCode.OK, Link);
        };
        var action = new UploadTextAction();

        Assert.True(action.CanExecute(item));

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.NotNull(upload);
        Assert.Equal("text/plain", upload.MediaType);
        Assert.Equal(WithBom("caption"), upload.Data);
    }
}
