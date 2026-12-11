// ail-derived-from: ExtractZip@656490094e30e766
using System.IO.Compression;
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Checks derived from the ExtractZip spec's examples.</summary>
public sealed class ExtractZipTests
{
    private const string HexPattern = "^[0-9a-fA-F]{8}$";

    [Fact(DisplayName = "example 1: IsZip(an existing file \"photos.zip\" made by a zip tool) => true")]
    public void IsZipAcceptsArchiveMadeByZipTool()
    {
        using var scratch = new Scratch();
        var path = Path.Combine(scratch.Root, "photos.zip");
        WriteZip(path, ("a.jpg", "image"));

        Assert.True(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 2: IsZip(an existing file \"PHOTOS.ZIP\") => true")]
    public void IsZipAcceptsUpperCaseExtension()
    {
        using var scratch = new Scratch();
        var path = Path.Combine(scratch.Root, "PHOTOS.ZIP");
        WriteZip(path, ("a.jpg", "image"));

        Assert.True(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 3: IsZip(an existing file \"photos.zip\" holding \"hello\") => false; not an archive")]
    public void IsZipRejectsFileThatIsNotAnArchive()
    {
        using var scratch = new Scratch();
        var path = Path.Combine(scratch.Root, "photos.zip");
        File.WriteAllText(path, "hello");

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 4: IsZip(an existing archive named \"photos.bin\") => false; the name must end in .zip")]
    public void IsZipRejectsArchiveWithOtherExtension()
    {
        using var scratch = new Scratch();
        var path = Path.Combine(scratch.Root, "photos.bin");
        WriteZip(path, ("a.jpg", "image"));

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 5: IsZip(the path of nothing) => false")]
    public void IsZipRejectsMissingFile()
    {
        using var scratch = new Scratch();
        var path = Path.Combine(scratch.Root, "missing.zip");

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 6: Extract(an archive \"trip.zip\" holding \"a.jpg\", \"b.jpg\" and \"notes/day1.txt\", temp \"/tmp/s\") => [\"/tmp/s/Extracted files/<8 hex>/trip/a.jpg\", \"/tmp/s/Extracted files/<8 hex>/trip/b.jpg\", \"/tmp/s/Extracted files/<8 hex>/trip/notes\"]; notes/day1.txt is inside the notes folder")]
    public void ExtractGivesTopLevelEntriesInFolderNamedAfterArchive()
    {
        using var scratch = new Scratch();
        var zip = Path.Combine(scratch.Root, "trip.zip");
        WriteZip(zip, ("a.jpg", "a"), ("b.jpg", "b"), ("notes/day1.txt", "day one"));
        var temp = Path.Combine(scratch.Root, "s");
        Directory.CreateDirectory(temp);

        IReadOnlyList<string> paths = ExtractZipAction.Extract(zip, temp);

        Assert.Equal(3, paths.Count);
        var a = PartsUnder(temp, paths[0]);
        var b = PartsUnder(temp, paths[1]);
        var notes = PartsUnder(temp, paths[2]);
        Assert.Equal(3, a.Length);
        Assert.Equal(3, b.Length);
        Assert.Equal(3, notes.Length);
        Assert.Matches(HexPattern, a[0]);
        Assert.Equal(a[0], b[0]);
        Assert.Equal(a[0], notes[0]);
        Assert.Equal(["trip", "a.jpg"], a[1..]);
        Assert.Equal(["trip", "b.jpg"], b[1..]);
        Assert.Equal(["trip", "notes"], notes[1..]);
        Assert.True(File.Exists(paths[0]));
        Assert.True(File.Exists(paths[1]));
        Assert.True(Directory.Exists(paths[2]));
        Assert.True(File.Exists(Path.Combine(paths[2], "day1.txt")));
    }

    [Fact(DisplayName = "example 7: Extract(an archive holding an entry \"../evil.txt\") => InvalidDataException; nothing is written")]
    public void ExtractRefusesEntryEscapingFolder()
    {
        using var scratch = new Scratch();
        var zip = Path.Combine(scratch.Root, "trip.zip");
        WriteZip(zip, ("../evil.txt", "evil"));
        var temp = Path.Combine(scratch.Root, "s");
        Directory.CreateDirectory(temp);

        Assert.Throws<InvalidDataException>(() => ExtractZipAction.Extract(zip, temp));

        Assert.Empty(Directory.EnumerateFiles(temp, "*", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFiles(scratch.Root, "evil.txt", SearchOption.AllDirectories));
    }

    [Fact(DisplayName = "example 8: CanExecute(files [an archive \"trip.zip\"]) => true")]
    public void CanExecuteForOneArchive()
    {
        using var harness = new ActionTestHarness();
        using var scratch = new Scratch();
        var zip = Path.Combine(scratch.Root, "trip.zip");
        WriteZip(zip, ("a.jpg", "a"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [zip] });

        Assert.True(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 9: CanExecute(files [an archive, another archive]) => false; only one file")]
    public void CannotExecuteForTwoArchives()
    {
        using var harness = new ActionTestHarness();
        using var scratch = new Scratch();
        var first = Path.Combine(scratch.Root, "trip.zip");
        var second = Path.Combine(scratch.Root, "other.zip");
        WriteZip(first, ("a.jpg", "a"));
        WriteZip(second, ("b.jpg", "b"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        Assert.False(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 10: CanExecute(text \"trip.zip\") => false")]
    public void CannotExecuteForText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "trip.zip" });

        Assert.False(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 11: ExecuteAsync(files [\"trip.zip\" holding \"a.jpg\"]) => pastes { Files: [\"<temp>/Extracted files/<8 hex>/trip/a.jpg\"] }; the history is unchanged")]
    public async Task ExecutePastesExtractedFilesWithoutAddingToHistory()
    {
        using var harness = new ActionTestHarness();
        using var scratch = new Scratch();
        var zip = Path.Combine(scratch.Root, "trip.zip");
        WriteZip(zip, ("a.jpg", "a"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [zip] });
        IReadOnlyList<ClipboardItem> before = harness.History.Items;
        var countBefore = before.Count;

        await new ExtractZipAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        IReadOnlyList<ClipboardSnapshot> writes = harness.Backend.Writes;
        Assert.Equal(1, writes.Count);
        IReadOnlyList<string> files = writes[0].Files;
        Assert.Equal(1, files.Count);
        var parts = PartsUnder(harness.Paths.TempDirectory, files[0]);
        Assert.Equal(3, parts.Length);
        Assert.Matches(HexPattern, parts[0]);
        Assert.Equal(["trip", "a.jpg"], parts[1..]);
        Assert.True(File.Exists(files[0]));
        Assert.Equal(1, harness.Paste.Calls);

        IReadOnlyList<ClipboardItem> after = harness.History.Items;
        Assert.Equal(countBefore, after.Count);
        Assert.Equal(item.Id, after[0].Id);
    }

    private static string[] PartsUnder(string temp, string path) =>
        Path.GetRelativePath(Path.Combine(temp, "Extracted files"), path)
            .Split(Path.DirectorySeparatorChar);

    private static void WriteZip(string path, params (string Name, string Content)[] entries)
    {
        using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, content) in entries)
        {
            var entry = archive.CreateEntry(name);
            using var stream = entry.Open();
            using var writer = new StreamWriter(stream);
            writer.Write(content);
        }
    }

    private sealed class Scratch : IDisposable
    {
        public Scratch() => Root = Directory.CreateTempSubdirectory("extract-zip-tests").FullName;

        public string Root { get; }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Root, recursive: true);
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
