// ail-derived-from: PasteFileContents@d6bc5720da1ffc14
using System.Text;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteFileContents node's examples.</summary>
public sealed class PasteFileContentsTests
{
    [Fact(DisplayName = "example 1: ReadText(a file holding the UTF-8 bytes of \"line one\\nline two\\n\") => \"line one\\nline two\\n\"")]
    public void Example01ReadTextUtf8LinesUnchanged()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("lines.txt", new UTF8Encoding(false).GetBytes("line one\nline two\n"));

        Assert.Equal("line one\nline two\n", PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 2: ReadText(a file holding EF BB BF and then \"héllo\") => \"héllo\"")]
    public void Example02ReadTextDropsUtf8ByteOrderMark()
    {
        using var dir = new TempDir();
        byte[] bom = [0xEF, 0xBB, 0xBF];
        byte[] bytes = [.. bom, .. new UTF8Encoding(false).GetBytes("héllo")];
        var path = dir.WriteFile("bom.txt", bytes);

        Assert.Equal("héllo", PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 3: ReadText(a file holding FF FE and then \"hi\" in UTF-16 little endian) => \"hi\"")]
    public void Example03ReadTextUtf16LittleEndian()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("utf16.txt", [0xFF, 0xFE, 0x68, 0x00, 0x69, 0x00]);

        Assert.Equal("hi", PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 4: ReadText(a file holding the bytes 89 50 4E 47 00 01, a PNG's start) => nothing")]
    public void Example04ReadTextPngStartGivesNothing()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("image.png", [0x89, 0x50, 0x4E, 0x47, 0x00, 0x01]);

        Assert.Null(PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 5: ReadText(a file holding C3 28) => nothing; not valid UTF-8")]
    public void Example05ReadTextInvalidUtf8GivesNothing()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("bad.txt", [0xC3, 0x28]);

        Assert.Null(PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 6: ReadText(an empty file) => nothing")]
    public void Example06ReadTextEmptyFileGivesNothing()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("empty.txt", []);

        Assert.Null(PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 7: ReadText(a file of 1048577 bytes of \"a\") => nothing; larger than MaxBytes")]
    public void Example07ReadTextLargerThanMaxBytesGivesNothing()
    {
        using var dir = new TempDir();
        var bytes = new byte[1048577];
        Array.Fill(bytes, (byte)'a');
        var path = dir.WriteFile("large.txt", bytes);

        Assert.Null(PasteFileContentsAction.ReadText(path));
    }

    [Fact(DisplayName = "example 8: ReadText(a folder's path) => nothing")]
    public void Example08ReadTextFolderGivesNothing()
    {
        using var dir = new TempDir();
        var folder = Path.Combine(dir.Path, "folder");
        Directory.CreateDirectory(folder);

        Assert.Null(PasteFileContentsAction.ReadText(folder));
    }

    [Fact(DisplayName = "example 9: ReadText(the path of nothing) => nothing")]
    public void Example09ReadTextMissingPathGivesNothing()
    {
        using var dir = new TempDir();
        var missing = Path.Combine(dir.Path, "does-not-exist.txt");

        Assert.Null(PasteFileContentsAction.ReadText(missing));
    }

    [Fact(DisplayName = "example 10: CanExecute(files [a text file]) => true")]
    public void Example10CanExecuteOneTextFile()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("notes.txt", new UTF8Encoding(false).GetBytes("some notes"));
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        Assert.True(new PasteFileContentsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 11: CanExecute(files [a text file, another text file]) => false; only one file")]
    public void Example11CanExecuteTwoTextFilesIsFalse()
    {
        using var dir = new TempDir();
        var first = dir.WriteFile("one.txt", new UTF8Encoding(false).GetBytes("first"));
        var second = dir.WriteFile("two.txt", new UTF8Encoding(false).GetBytes("second"));
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        Assert.False(new PasteFileContentsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 12: CanExecute(text \"hello\") => false")]
    public void Example12CanExecuteTextIsFalse()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });

        Assert.False(new PasteFileContentsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 13: ExecuteAsync(files [a file holding \"a\\r\\nb\"]) => pastes { Text: \"a\\r\\nb\" }; the history is unchanged")]
    public async Task Example13ExecuteAsyncPastesFileTextAndLeavesHistory()
    {
        using var dir = new TempDir();
        var path = dir.WriteFile("crlf.txt", new UTF8Encoding(false).GetBytes("a\r\nb"));
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });

        await new PasteFileContentsAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("a\r\nb", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        var only = Assert.Single(harness.History.Items);
        Assert.Equal(item.Id, only.Id);
    }

    /// <summary>A temporary folder for one test, removed when disposed.</summary>
    private sealed class TempDir : IDisposable
    {
        public TempDir()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ail-pfc-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string WriteFile(string name, byte[] bytes)
        {
            var path = System.IO.Path.Combine(Path, name);
            File.WriteAllBytes(path, bytes);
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
