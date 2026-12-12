// ail-derived-from: PasteFileAsImage@e970c44529de29b3
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteFileAsImage node's examples.</summary>
public sealed class PasteFileAsImageTests : IDisposable
{
    private static readonly byte[] PngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
    ];

    private static readonly byte[] OtherPngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x02,
    ];

    private static readonly byte[] JpegBytes =
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46,
        0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01,
    ];

    private static readonly byte[] ShortPngStart = [0x89, 0x50, 0x4E, 0x47];

    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly DirectoryInfo _dir = Directory.CreateTempSubdirectory("paste-file-as-image-");

    /// <summary>Removes the temporary folder this test used.</summary>
    public void Dispose()
    {
        try
        {
            _dir.Delete(recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        GC.SuppressFinalize(this);
    }

    private string WriteFile(string name, byte[] bytes)
    {
        var path = Path.Combine(_dir.FullName, name);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    [Fact(DisplayName = "example 1: ReadImage(a file holding a PNG's bytes) => those bytes")]
    public void Example01ReadImagePngFileGivesItsBytes()
    {
        var path = WriteFile("picture.png", PngBytes);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.NotNull(result);
        Assert.Equal(PngBytes, result);
    }

    [Fact(DisplayName = "example 2: ReadImage(a file named photo.txt holding a JPEG's bytes) => those bytes; the start counts, not the name")]
    public void Example02ReadImageJpegNamedTxtGivesItsBytes()
    {
        var path = WriteFile("photo.txt", JpegBytes);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.NotNull(result);
        Assert.Equal(JpegBytes, result);
    }

    [Fact(DisplayName = "example 3: ReadImage(a file named image.png holding \"hello\") => nothing")]
    public void Example03ReadImagePngNamedTextGivesNothing()
    {
        var path = WriteFile("image.png", "hello"u8.ToArray());

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 4: ReadImage(a file holding the 4 bytes 89 50 4E 47) => nothing; too short for a PNG's start")]
    public void Example04ReadImageTooShortGivesNothing()
    {
        var path = WriteFile("short.png", ShortPngStart);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 5: ReadImage(a folder's path) => nothing")]
    public void Example05ReadImageFolderGivesNothing()
    {
        var folder = Directory.CreateDirectory(Path.Combine(_dir.FullName, "folder.png"));

        var result = PasteFileAsImageAction.ReadImage(folder.FullName);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 6: ReadImage(a file of 26214401 bytes starting as a PNG) => nothing; larger than MaxBytes")]
    public void Example06ReadImageTooLargeGivesNothing()
    {
        var path = Path.Combine(_dir.FullName, "huge.png");
        using (var stream = File.Create(path))
        {
            stream.Write(PngHeader);
            stream.SetLength(26214401);
        }

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 7: CanExecute(files [a PNG file]) => true")]
    public void Example07CanExecuteOnePngFileIsTrue()
    {
        using var harness = new ActionTestHarness();
        var path = WriteFile("picture.png", PngBytes);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        var action = new PasteFileAsImageAction();

        Assert.True(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 8: CanExecute(files [a PNG file, another PNG file]) => false; only one file")]
    public void Example08CanExecuteTwoPngFilesIsFalse()
    {
        using var harness = new ActionTestHarness();
        var first = WriteFile("first.png", PngBytes);
        var second = WriteFile("second.png", OtherPngBytes);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });
        var action = new PasteFileAsImageAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 9: CanExecute(PNG image) => false; already an image")]
    public void Example09CanExecutePngImageIsFalse()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var action = new PasteFileAsImageAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 10: ExecuteAsync(files [a PNG file]) => pastes { Image: the file's bytes }; the history is unchanged")]
    public async Task Example10ExecuteAsyncPastesTheFilesBytes()
    {
        using var harness = new ActionTestHarness();
        var path = WriteFile("picture.png", PngBytes);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        var historyCountBefore = harness.History.Items.Count;
        var action = new PasteFileAsImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var write = Assert.Single(harness.Backend.Writes);
        Assert.Equal(PngBytes, write.Image);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
    }
}
