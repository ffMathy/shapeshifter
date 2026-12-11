// ail-derived-from: UploadFile@eb22b5b03b86dd51
using System.Globalization;
using System.Net;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Checks derived from the examples of the UploadFile node.</summary>
public sealed class UploadFileTests : IDisposable
{
    private readonly string _directory;

    /// <summary>Creates a fresh temporary folder for this test's files.</summary>
    public UploadFileTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "UploadFileTests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    /// <summary>Removes this test's temporary folder.</summary>
    public void Dispose()
    {
        try
        {
            Directory.Delete(_directory, recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        GC.SuppressFinalize(this);
    }

    private string CreateFile(string name, byte[] content)
    {
        var path = Path.Combine(_directory, name);
        File.WriteAllBytes(path, content);
        return path;
    }

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body) };

    [Fact(DisplayName = "example 1: CanExecute(files [an existing file \"report.pdf\" of 3 bytes]) => true")]
    public void Example01ExistingFileCanExecute()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("report.pdf", [1, 2, 3]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        Assert.True(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 2: CanExecute(files [an existing empty file]) => false")]
    public void Example02EmptyFileCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("empty.txt", []);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 3: CanExecute(files [a folder]) => false")]
    public void Example03FolderCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var folder = Path.Combine(_directory, "folder");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, "inside.txt"), [1, 2, 3]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [folder] });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 4: CanExecute(files [a file, another file]) => false; one file only")]
    public void Example04TwoFilesCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var first = CreateFile("a.txt", [1, 2, 3]);
        var second = CreateFile("b.txt", [4, 5, 6]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 5: CanExecute(files [the path of nothing]) => false")]
    public void Example05MissingPathCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var path = Path.Combine(_directory, "does-not-exist.pdf");
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 6: CanExecute(files [\"\\\\\\\\server\\\\share\\\\a.txt\"]) => false; a network path")]
    public void Example06NetworkPathCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [@"\\server\share\a.txt"] });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"report.pdf\") => false")]
    public void Example07TextCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "report.pdf" });

        Assert.False(new UploadFileAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 8: GetTitle(files [an existing file]) => \"Upload and paste link\"")]
    public void Example08Title()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            using var harness = new ActionTestHarness();
            var path = CreateFile("report.pdf", [1, 2, 3]);
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

            Assert.Equal("Upload and paste link", new UploadFileAction().GetTitle(item));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact(DisplayName = "example 9: ExecuteAsync(files [\"…/report.pdf\" holding 01 02 03]) => uploads \"report.pdf\" as application/octet-stream holding 01 02 03")]
    public async Task Example09UploadsFileWithItsNameAndType()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("report.pdf", [0x01, 0x02, 0x03]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        string? fileName = null;
        string? mediaType = null;
        byte[]? data = null;
        harness.Handler.Respond = request =>
        {
            if (request.Content is MultipartContent multipart)
            {
                foreach (var part in multipart)
                {
                    var disposition = part.Headers.ContentDisposition;
                    if (disposition?.Name?.Trim('"') != "fileToUpload")
                    {
                        continue;
                    }

                    fileName = (disposition.FileNameStar ?? disposition.FileName)?.Trim('"');
                    mediaType = part.Headers.ContentType?.MediaType;
                    using var stream = part.ReadAsStream();
                    using var buffer = new MemoryStream();
                    stream.CopyTo(buffer);
                    data = buffer.ToArray();
                }
            }

            return Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.pdf");
        };

        await new UploadFileAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.Equal("report.pdf", fileName);
        Assert.Equal("application/octet-stream", mediaType);
        Assert.Equal(new byte[] { 0x01, 0x02, 0x03 }, data);
    }

    [Fact(DisplayName = "example 10: Catbox answers 200 \"https://files.catbox.moe/abc123.pdf\" => pastes the text \"https://files.catbox.moe/abc123.pdf\", and adds it to the history as its newest item")]
    public async Task Example10PastesLinkAndAddsToHistory()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("report.pdf", [1, 2, 3]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.pdf");

        await new UploadFileAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("https://files.catbox.moe/abc123.pdf", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal("https://files.catbox.moe/abc123.pdf", harness.History.Items[0].Snapshot.Text);
    }

    [Fact(DisplayName = "example 11: ExecuteAsync(the same item again) => no second upload; the link remembered for that item is pasted again")]
    public async Task Example11SameItemIsUploadedOnce()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("report.pdf", [1, 2, 3]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        harness.Handler.Respond = _ => Answer(HttpStatusCode.OK, "https://files.catbox.moe/abc123.pdf");
        var action = new UploadFileAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);
        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Handler.RequestedUris);
        Assert.Equal(2, harness.Backend.Writes.Count);
        Assert.Equal("https://files.catbox.moe/abc123.pdf", harness.Backend.Writes[1].Text);
        Assert.Equal(2, harness.Paste.Calls);
    }

    [Fact(DisplayName = "example 12: Catbox answers 412 \"Invalid uploader\" => HttpRequestException; nothing pasted, nothing added to the history")]
    public async Task Example12RefusedUploadPastesNothing()
    {
        using var harness = new ActionTestHarness();
        var path = CreateFile("report.pdf", [1, 2, 3]);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        var historyCount = harness.History.Items.Count;
        harness.Handler.Respond = _ => Answer(HttpStatusCode.PreconditionFailed, "Invalid uploader");

        await Assert.ThrowsAsync<HttpRequestException>(
            () => new UploadFileAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct));

        Assert.Empty(harness.Backend.Writes);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Equal(historyCount, harness.History.Items.Count);
    }
}
