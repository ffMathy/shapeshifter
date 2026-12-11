// ail-derived-from: ExtractZip@6f81a8b85dffca0d
using System.IO.Compression;
using System.Text;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the ExtractZip node's examples.</summary>
public sealed class ExtractZipTests
{
    private static string InputDirectory(ActionTestHarness harness)
    {
        var dir = Path.Combine(harness.Context.Paths.TempDirectory, "input");
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static string MakeZip(string directory, string fileName, params (string Entry, string Content)[] entries)
    {
        var path = Path.Combine(directory, fileName);
        using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
        {
            foreach (var (entry, content) in entries)
            {
                var zipEntry = archive.CreateEntry(entry);
                using var entryStream = zipEntry.Open();
                var bytes = Encoding.UTF8.GetBytes(content);
                entryStream.Write(bytes, 0, bytes.Length);
            }
        }

        return path;
    }

    private static string Normalize(string path) =>
        Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static bool IsEightHex(string name) =>
        name.Length == 8 && name.All(Uri.IsHexDigit);

    /// <summary>Asserts the folder is temp/Extracted files/&lt;8 hex&gt;/&lt;archiveName&gt;.</summary>
    private static void AssertExtractionFolder(string folder, string temp, string archiveName)
    {
        Assert.Equal(archiveName, Path.GetFileName(folder));
        var random = Path.GetDirectoryName(folder);
        Assert.NotNull(random);
        Assert.True(IsEightHex(Path.GetFileName(random)), $"'{Path.GetFileName(random)}' is not 8 hexadecimal digits");
        var extracted = Path.GetDirectoryName(random);
        Assert.NotNull(extracted);
        Assert.Equal(Normalize(Path.Combine(temp, "Extracted files")), Normalize(extracted));
    }

    [Fact(DisplayName = "example 1: IsZip(an existing file \"photos.zip\" made by a zip tool) => true")]
    public void Example1IsZipOfRealArchiveIsTrue()
    {
        using var harness = new ActionTestHarness();
        var path = MakeZip(InputDirectory(harness), "photos.zip", ("a.jpg", "image"));

        Assert.True(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 2: IsZip(an existing file \"PHOTOS.ZIP\") => true")]
    public void Example2IsZipIgnoresExtensionCase()
    {
        using var harness = new ActionTestHarness();
        var path = MakeZip(InputDirectory(harness), "PHOTOS.ZIP", ("a.jpg", "image"));

        Assert.True(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 3: IsZip(an existing file \"photos.zip\" holding \"hello\") => false; not an archive")]
    public void Example3IsZipOfNonArchiveIsFalse()
    {
        using var harness = new ActionTestHarness();
        var path = Path.Combine(InputDirectory(harness), "photos.zip");
        File.WriteAllText(path, "hello");

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 4: IsZip(an existing archive named \"photos.bin\") => false; the name must end in .zip")]
    public void Example4IsZipRequiresZipName()
    {
        using var harness = new ActionTestHarness();
        var path = MakeZip(InputDirectory(harness), "photos.bin", ("a.jpg", "image"));

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 5: IsZip(the path of nothing) => false")]
    public void Example5IsZipOfMissingPathIsFalse()
    {
        using var harness = new ActionTestHarness();
        var path = Path.Combine(InputDirectory(harness), "missing.zip");

        Assert.False(ExtractZipAction.IsZip(path));
    }

    [Fact(DisplayName = "example 6: Extract(an archive \"trip.zip\" holding \"a.jpg\", \"b.jpg\" and \"notes/day1.txt\", temp \"/tmp/s\") => [\"/tmp/s/Extracted files/<8 hex>/trip/a.jpg\", \"/tmp/s/Extracted files/<8 hex>/trip/b.jpg\", \"/tmp/s/Extracted files/<8 hex>/trip/notes\"]; notes/day1.txt is inside the notes folder")]
    public void Example6ExtractGivesTopLevelEntries()
    {
        using var harness = new ActionTestHarness();
        var temp = harness.Context.Paths.TempDirectory;
        var zip = MakeZip(InputDirectory(harness), "trip.zip",
            ("a.jpg", "a"), ("b.jpg", "b"), ("notes/day1.txt", "day one"));

        var result = ExtractZipAction.Extract(zip, temp);

        Assert.Equal(3, result.Count);
        var folder = Path.GetDirectoryName(result[0]);
        Assert.NotNull(folder);
        AssertExtractionFolder(folder, temp, "trip");
        Assert.Equal(Path.Combine(folder, "a.jpg"), result[0]);
        Assert.Equal(Path.Combine(folder, "b.jpg"), result[1]);
        Assert.Equal(Path.Combine(folder, "notes"), result[2]);
        Assert.True(File.Exists(result[0]));
        Assert.True(File.Exists(result[1]));
        Assert.True(Directory.Exists(result[2]));
        Assert.Equal("day one", File.ReadAllText(Path.Combine(result[2], "day1.txt")));
    }

    [Fact(DisplayName = "example 7: Extract(an archive holding an entry \"../evil.txt\") => InvalidDataException; nothing is written")]
    public void Example7ExtractRefusesEscapingEntry()
    {
        using var harness = new ActionTestHarness();
        var temp = harness.Context.Paths.TempDirectory;
        var zip = MakeZip(InputDirectory(harness), "evil.zip", ("../evil.txt", "evil"));

        Assert.Throws<InvalidDataException>(() => ExtractZipAction.Extract(zip, temp));

        var extracted = Path.Combine(temp, "Extracted files");
        if (Directory.Exists(extracted))
        {
            Assert.Empty(Directory.EnumerateFiles(extracted, "*", SearchOption.AllDirectories));
        }

        Assert.Empty(Directory.EnumerateFiles(temp, "evil.txt", SearchOption.AllDirectories));
    }

    [Fact(DisplayName = "example 8: CanExecute(files [an archive \"trip.zip\"]) => true")]
    public void Example8CanExecuteOneArchive()
    {
        using var harness = new ActionTestHarness();
        var zip = MakeZip(InputDirectory(harness), "trip.zip", ("a.jpg", "a"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [zip] });

        Assert.True(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 9: CanExecute(files [an archive, another archive]) => false; only one file")]
    public void Example9CanExecuteTwoArchivesIsFalse()
    {
        using var harness = new ActionTestHarness();
        var dir = InputDirectory(harness);
        var first = MakeZip(dir, "trip.zip", ("a.jpg", "a"));
        var second = MakeZip(dir, "other.zip", ("b.jpg", "b"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        Assert.False(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 10: CanExecute(text \"trip.zip\") => false")]
    public void Example10CanExecuteTextIsFalse()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "trip.zip" });

        Assert.False(new ExtractZipAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 11: ExecuteAsync(files [\"trip.zip\" holding \"a.jpg\"]) => pastes { Files: [\"<temp>/Extracted files/<8 hex>/trip/a.jpg\"] }; the history is unchanged")]
    public async Task Example11ExecuteAsyncPastesExtractedFiles()
    {
        using var harness = new ActionTestHarness();
        var temp = harness.Context.Paths.TempDirectory;
        var zip = MakeZip(InputDirectory(harness), "trip.zip", ("a.jpg", "a"));
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [zip] });
        var historyCount = harness.History.Items.Count;

        await new ExtractZipAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var write = Assert.Single(harness.Backend.Writes);
        var file = Assert.Single(write.Files);
        Assert.Equal("a.jpg", Path.GetFileName(file));
        var folder = Path.GetDirectoryName(file);
        Assert.NotNull(folder);
        AssertExtractionFolder(folder, temp, "trip");
        Assert.True(File.Exists(file));
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCount, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
