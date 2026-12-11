// ail-derived-from: UploadImage@90c8926ed488a753
using System.Globalization;
using System.Net;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the UploadImage node: the Upload image action.</summary>
public sealed class UploadImageTests
{
    private const string Link = "https://files.catbox.moe/abc123.png";

    private static readonly byte[] PngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
    ];

    private static readonly byte[] JpegBytes =
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46,
        0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01,
        0x00, 0x01, 0x00, 0x00, 0xFF, 0xD9,
    ];

    [Fact(DisplayName = "example 1: ExecuteAsync(PNG captured 2026-11-20 13:05:09 local) => uploads \"Image 2026-11-20 13.05.09.png\" as image/png")]
    public async Task Example1UploadsPngNamedAfterLocalCaptureTime()
    {
        using var harness = new ActionTestHarness();
        string? fileName = null;
        string? mediaType = null;
        harness.Handler.Respond = request =>
        {
            (fileName, mediaType) = ReadFilePart(request);
            return Answer(HttpStatusCode.OK, Link);
        };
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        item.CapturedAt = new DateTimeOffset(new DateTime(2026, 11, 20, 13, 5, 9, DateTimeKind.Local));
        var action = new UploadImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Equal("Image 2026-11-20 13.05.09.png", fileName);
        Assert.Equal("image/png", mediaType);
    }

    [Fact(DisplayName = "example 2: ExecuteAsync(JPEG image) => uploads \"Image <time>.jpg\" as image/jpeg")]
    public async Task Example2UploadsJpegWithJpgExtension()
    {
        using var harness = new ActionTestHarness();
        string? fileName = null;
        string? mediaType = null;
        harness.Handler.Respond = request =>
        {
            (fileName, mediaType) = ReadFilePart(request);
            return Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.jpg");
        };
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = JpegBytes });
        var action = new UploadImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var time = item.CapturedAt.ToLocalTime().ToString("yyyy-MM-dd HH.mm.ss", CultureInfo.InvariantCulture);
        Assert.Equal($"Image {time}.jpg", fileName);
        Assert.Equal("image/jpeg", mediaType);
    }

    [Fact(DisplayName = "example 3: Catbox answers 200 \"https://files.catbox.moe/abc123.png\" => pastes the text \"https://files.catbox.moe/abc123.png\", and adds it to the history as its newest item")]
    public async Task Example3PastesLinkAndAddsItToHistory()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var action = new UploadImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        Assert.Equal(Link, harness.Backend.Writes[0].Text);
        Assert.Null(harness.Backend.Writes[0].Image);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(Link, harness.History.Items[0].Snapshot.Text);
    }

    [Fact(DisplayName = "example 4: ExecuteAsync(the same item again) => no second upload; the link remembered for that item is pasted again")]
    public async Task Example4SameItemAgainPastesRememberedLink()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, Link);
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var action = new UploadImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);
        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.Equal(2, harness.Backend.Writes.Count);
        Assert.Equal(Link, harness.Backend.Writes[1].Text);
        Assert.Equal(2, harness.Paste.Calls);
    }

    [Fact(DisplayName = "example 5: CanExecute(text \"hello\") => false;  CanExecute(empty image) => false")]
    public void Example5CannotExecuteOnTextOrEmptyImage()
    {
        using var harness = new ActionTestHarness();
        var text = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        var emptyImage = harness.AddToHistory(new ClipboardSnapshot { Image = [] });
        var action = new UploadImageAction();

        Assert.False(action.CanExecute(text));
        Assert.False(action.CanExecute(emptyImage));
    }

    [Fact(DisplayName = "example 6: Catbox answers 412 \"File too large\" => HttpRequestException; nothing pasted, nothing added to the history")]
    public async Task Example6RefusedUploadPastesNothing()
    {
        using var harness = new ActionTestHarness();
        harness.Handler.Respond = _ => Answer(HttpStatusCode.PreconditionFailed, "File too large");
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var historyCount = harness.History.Items.Count;
        var action = new UploadImageAction();

        await Assert.ThrowsAsync<HttpRequestException>(
            () => action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct));

        Assert.Empty(harness.Backend.Writes);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Equal(historyCount, harness.History.Items.Count);
    }

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body) };

    private static (string? FileName, string? MediaType) ReadFilePart(HttpRequestMessage request)
    {
        if (request.Content is not MultipartFormDataContent form)
        {
            return (null, null);
        }

        foreach (var part in form)
        {
            var disposition = part.Headers.ContentDisposition;
            if (disposition is null || Unquote(disposition.Name) != "fileToUpload")
            {
                continue;
            }

            return (Unquote(disposition.FileNameStar ?? disposition.FileName), part.Headers.ContentType?.MediaType);
        }

        return (null, null);
    }

    private static string? Unquote(string? value) => value?.Trim('"');
}
