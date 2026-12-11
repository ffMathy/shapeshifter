// ail-derived-from: PasteFileAsImage@bce1c4cf960b61f7
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteFileAsImage node's examples.</summary>
public sealed class PasteFileAsImageTests
{
    private static byte[] PngBytes() =>
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4,
        0x89,
    ];

    private static byte[] OtherPngBytes() =>
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x02,
        0x08, 0x02, 0x00, 0x00, 0x00, 0xFD, 0xD4, 0x9A,
        0x73,
    ];

    private static byte[] JpegBytes() =>
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46,
        0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01,
        0x00, 0x01, 0x00, 0x00, 0xFF, 0xD9,
    ];

    [Fact(DisplayName = "example 1: ReadImage(a file holding a PNG's bytes) => those bytes")]
    public void Example1ReadImageOfPngFile()
    {
        using var dir = new TempDirectory();
        var bytes = PngBytes();
        var path = dir.WriteFile("picture.png", bytes);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.NotNull(result);
        Assert.Equal(bytes, result);
    }

    [Fact(DisplayName = "example 2: ReadImage(a file named photo.txt holding a JPEG's bytes) => those bytes; the start counts, not the name")]
    public void Example2ReadImageOfJpegNamedTxt()
    {
        using var dir = new TempDirectory();
        var bytes = JpegBytes();
        var path = dir.WriteFile("photo.txt", bytes);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.NotNull(result);
        Assert.Equal(bytes, result);
    }

    [Fact(DisplayName = "example 3: ReadImage(a file named image.png holding \"hello\") => nothing")]
    public void Example3ReadImageOfTextNamedPng()
    {
        using var dir = new TempDirectory();
        var path = dir.WriteFile("image.png", "hello"u8.ToArray());

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 4: ReadImage(a file holding the 4 bytes 89 50 4E 47) => nothing; too short for a PNG's start")]
    public void Example4ReadImageOfTooShortPngStart()
    {
        using var dir = new TempDirectory();
        var path = dir.WriteFile("short.png", [0x89, 0x50, 0x4E, 0x47]);

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 5: ReadImage(a folder's path) => nothing")]
    public void Example5ReadImageOfFolder()
    {
        using var dir = new TempDirectory();
        var folder = Path.Combine(dir.Path, "folder.png");
        Directory.CreateDirectory(folder);

        var result = PasteFileAsImageAction.ReadImage(folder);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 6: ReadImage(a file of 26214401 bytes starting as a PNG) => nothing; larger than MaxBytes")]
    public void Example6ReadImageOfFileLargerThanMaxBytes()
    {
        using var dir = new TempDirectory();
        var path = System.IO.Path.Combine(dir.Path, "huge.png");
        using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
        {
            stream.Write(PngBytes());
            stream.SetLength(26214401);
        }

        var result = PasteFileAsImageAction.ReadImage(path);

        Assert.Null(result);
    }

    [Fact(DisplayName = "example 7: CanExecute(files [a PNG file]) => true")]
    public void Example7CanExecuteOnePngFile()
    {
        using var dir = new TempDirectory();
        using var harness = new ActionTestHarness();
        var path = dir.WriteFile("picture.png", PngBytes());
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        var action = new PasteFileAsImageAction();

        Assert.True(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 8: CanExecute(files [a PNG file, another PNG file]) => false; only one file")]
    public void Example8CanExecuteTwoPngFiles()
    {
        using var dir = new TempDirectory();
        using var harness = new ActionTestHarness();
        var first = dir.WriteFile("first.png", PngBytes());
        var second = dir.WriteFile("second.png", OtherPngBytes());
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });
        var action = new PasteFileAsImageAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 9: CanExecute(PNG image) => false; already an image")]
    public void Example9CanExecutePngImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes() });
        var action = new PasteFileAsImageAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 10: ExecuteAsync(files [a PNG file]) => pastes { Image: the file's bytes }; the history is unchanged")]
    public async Task Example10ExecuteAsyncPastesTheFilesBytes()
    {
        using var dir = new TempDirectory();
        using var harness = new ActionTestHarness();
        var bytes = PngBytes();
        var path = dir.WriteFile("picture.png", bytes);
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
        var historyCountBefore = harness.History.Items.Count;
        var newestBefore = harness.History.Items[0].Id;
        var action = new PasteFileAsImageAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes).Image;
        Assert.NotNull(written);
        Assert.Equal(bytes, written);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
        Assert.Equal(newestBefore, harness.History.Items[0].Id);
    }

    private sealed class TempDirectory : IDisposable
    {
        public TempDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "PasteFileAsImageTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string WriteFile(string name, byte[] contents)
        {
            var path = System.IO.Path.Combine(Path, name);
            File.WriteAllBytes(path, contents);
            return path;
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Path, recursive: true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
