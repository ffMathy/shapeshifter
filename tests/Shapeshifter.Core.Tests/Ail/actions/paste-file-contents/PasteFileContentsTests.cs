// ail-derived-from: PasteFileContents@b3d9dca7d660a1ae
using System.Text;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>
/// Derived checks for the PasteFileContents node: one test per example in its spec.
/// </summary>
public sealed class PasteFileContentsTests
{
    private static string WriteTempFile(byte[] bytes)
    {
        var path = Path.Combine(Path.GetTempPath(), $"ail-pfc-{Guid.NewGuid():N}.txt");
        File.WriteAllBytes(path, bytes);
        return path;
    }

    private static void DeleteQuietly(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
        }
    }

    /// <summary>A UTF-8 file with line feeds is read unchanged.</summary>
    [Fact(DisplayName = "example 1: ReadText(a file holding the UTF-8 bytes of \"line one\\nline two\\n\") => \"line one\\nline two\\n\"")]
    public void Example1Utf8TextUnchanged()
    {
        var path = WriteTempFile(Encoding.UTF8.GetBytes("line one\nline two\n"));
        try
        {
            Assert.Equal("line one\nline two\n", PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>A UTF-8 byte order mark is dropped.</summary>
    [Fact(DisplayName = "example 2: ReadText(a file holding EF BB BF and then \"héllo\") => \"héllo\"")]
    public void Example2Utf8BomDropped()
    {
        byte[] bytes = [0xEF, 0xBB, 0xBF, .. Encoding.UTF8.GetBytes("héllo")];
        var path = WriteTempFile(bytes);
        try
        {
            Assert.Equal("héllo", PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>A UTF-16 little endian byte order mark means UTF-16 little endian.</summary>
    [Fact(DisplayName = "example 3: ReadText(a file holding FF FE and then \"hi\" in UTF-16 little endian) => \"hi\"")]
    public void Example3Utf16LittleEndian()
    {
        byte[] bytes = [0xFF, 0xFE, 0x68, 0x00, 0x69, 0x00];
        var path = WriteTempFile(bytes);
        try
        {
            Assert.Equal("hi", PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>A binary file gives nothing.</summary>
    [Fact(DisplayName = "example 4: ReadText(a file holding the bytes 89 50 4E 47 00 01, a PNG's start) => nothing")]
    public void Example4BinaryGivesNothing()
    {
        byte[] bytes = [0x89, 0x50, 0x4E, 0x47, 0x00, 0x01];
        var path = WriteTempFile(bytes);
        try
        {
            Assert.Null(PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>Invalid UTF-8 gives nothing.</summary>
    [Fact(DisplayName = "example 5: ReadText(a file holding C3 28) => nothing; not valid UTF-8")]
    public void Example5InvalidUtf8GivesNothing()
    {
        byte[] bytes = [0xC3, 0x28];
        var path = WriteTempFile(bytes);
        try
        {
            Assert.Null(PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>An empty file gives nothing.</summary>
    [Fact(DisplayName = "example 6: ReadText(an empty file) => nothing")]
    public void Example6EmptyFileGivesNothing()
    {
        var path = WriteTempFile([]);
        try
        {
            Assert.Null(PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>A file larger than MaxBytes gives nothing.</summary>
    [Fact(DisplayName = "example 7: ReadText(a file of 1048577 bytes of \"a\") => nothing; larger than MaxBytes")]
    public void Example7TooLargeGivesNothing()
    {
        var bytes = new byte[1048577];
        Array.Fill(bytes, (byte)'a');
        var path = WriteTempFile(bytes);
        try
        {
            Assert.Null(PasteFileContentsAction.ReadText(path));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>A folder's path gives nothing.</summary>
    [Fact(DisplayName = "example 8: ReadText(a folder's path) => nothing")]
    public void Example8FolderGivesNothing()
    {
        var folder = Directory.CreateTempSubdirectory("ail-pfc-");
        try
        {
            Assert.Null(PasteFileContentsAction.ReadText(folder.FullName));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>A path to nothing gives nothing.</summary>
    [Fact(DisplayName = "example 9: ReadText(the path of nothing) => nothing")]
    public void Example9MissingPathGivesNothing()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ail-pfc-missing-{Guid.NewGuid():N}.txt");
        Assert.Null(PasteFileContentsAction.ReadText(path));
    }

    /// <summary>One text file can be pasted as its contents.</summary>
    [Fact(DisplayName = "example 10: CanExecute(files [a text file]) => true")]
    public void Example10OneTextFileCanExecute()
    {
        using var harness = new ActionTestHarness();
        var path = WriteTempFile(Encoding.UTF8.GetBytes("some text"));
        try
        {
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
            Assert.True(new PasteFileContentsAction().CanExecute(item));
        }
        finally
        {
            DeleteQuietly(path);
        }
    }

    /// <summary>Several files cannot be pasted as contents.</summary>
    [Fact(DisplayName = "example 11: CanExecute(files [a text file, another text file]) => false; only one file")]
    public void Example11TwoFilesCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var first = WriteTempFile(Encoding.UTF8.GetBytes("first"));
        var second = WriteTempFile(Encoding.UTF8.GetBytes("second"));
        try
        {
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });
            Assert.False(new PasteFileContentsAction().CanExecute(item));
        }
        finally
        {
            DeleteQuietly(first);
            DeleteQuietly(second);
        }
    }

    /// <summary>A text item is not a file.</summary>
    [Fact(DisplayName = "example 12: CanExecute(text \"hello\") => false")]
    public void Example12TextCannotExecute()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        Assert.False(new PasteFileContentsAction().CanExecute(item));
    }

    /// <summary>Executing pastes the file's text unchanged and leaves the history alone.</summary>
    [Fact(DisplayName = "example 13: ExecuteAsync(files [a file holding \"a\\r\\nb\"]) => pastes { Text: \"a\\r\\nb\" }; the history is unchanged")]
    public async Task Example13ExecutePastesContents()
    {
        using var harness = new ActionTestHarness();
        var path = WriteTempFile(Encoding.UTF8.GetBytes("a\r\nb"));
        try
        {
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
            ClipboardItem[] before = [.. harness.History.Items];

            await new PasteFileContentsAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

            Assert.Single(harness.Backend.Writes);
            Assert.Equal("a\r\nb", harness.Backend.Writes[0].Text);
            Assert.Equal(1, harness.Paste.Calls);
            Assert.Equal(before, harness.History.Items);
        }
        finally
        {
            DeleteQuietly(path);
        }
    }
}
