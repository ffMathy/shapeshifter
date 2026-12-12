// ail-derived-from: FilePath@304a8043588306e7
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the FilePath node: resolving copied text to a local path, and the two actions built on it.</summary>
public sealed class FilePathTests
{
    private static readonly byte[] PngBytes = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

    [Fact(DisplayName = "example 1: Resolve(the path of an existing file, such as \"/home/anna/report.pdf\") => \"/home/anna/report.pdf\"")]
    public void Example1ResolvesAnExistingFile()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("report.pdf");

        Assert.Equal(path, FilePath.Resolve(path));
    }

    [Fact(DisplayName = "example 2: Resolve(\"\\\"/home/anna/My report.pdf\\\"\") => \"/home/anna/My report.pdf\", when it exists")]
    public void Example2ResolvesAQuotedPath()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("My report.pdf");

        Assert.Equal(path, FilePath.Resolve("\"" + path + "\""));
    }

    [Fact(DisplayName = "example 3: Resolve(\"file:///home/anna/My%20report.pdf\") => \"/home/anna/My report.pdf\", when it exists")]
    public void Example3ResolvesAFileLink()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("My report.pdf");
        var link = new Uri(path).AbsoluteUri;

        Assert.Equal(path, FilePath.Resolve(link));
    }

    [Fact(DisplayName = "example 4: Resolve(\"~/report.pdf\") => the home folder's report.pdf, when it exists")]
    public void Example4ResolvesAPathInTheHomeFolder()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var name = "ail-filepath-report-" + Guid.NewGuid().ToString("N") + ".pdf";
        var path = Path.Combine(home, name);
        File.WriteAllText(path, "report");
        try
        {
            Assert.Equal(path, FilePath.Resolve("~/" + name));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact(DisplayName = "example 5: Resolve(\"~\") => the home folder")]
    public void Example5ResolvesTheHomeFolder()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        Assert.Equal(home, FilePath.Resolve("~"));
    }

    [Fact(DisplayName = "example 6: Resolve(the path of an existing folder) => that path")]
    public void Example6ResolvesAnExistingFolder()
    {
        using var folder = new TempFolder();

        Assert.Equal(folder.Path, FilePath.Resolve(folder.Path));
    }

    [Fact(DisplayName = "example 7: Resolve(the path of nothing that exists) => nothing")]
    public void Example7GivesNothingForAMissingPath()
    {
        using var folder = new TempFolder();
        var missing = System.IO.Path.Combine(folder.Path, Guid.NewGuid().ToString("N") + ".pdf");

        Assert.Null(FilePath.Resolve(missing));
    }

    [Fact(DisplayName = "example 8: Resolve(\"report.pdf\") => nothing; not absolute")]
    public void Example8GivesNothingForARelativePath()
    {
        Assert.Null(FilePath.Resolve("report.pdf"));
    }

    [Fact(DisplayName = "example 9: Resolve(\"\\\\\\\\server\\\\share\\\\a.txt\") => nothing; a network path")]
    public void Example9GivesNothingForAUncPath()
    {
        Assert.Null(FilePath.Resolve(@"\\server\share\a.txt"));
    }

    [Fact(DisplayName = "example 10: Resolve(\"file://server/share/a.txt\") => nothing")]
    public void Example10GivesNothingForAFileLinkWithAHost()
    {
        Assert.Null(FilePath.Resolve("file://server/share/a.txt"));
    }

    [Fact(DisplayName = "example 11: Resolve(\"/home/anna/a.txt and /home/anna/b.txt\") => nothing, unless a file has that whole name")]
    public void Example11GivesNothingForTwoPathsInOneLine()
    {
        using var folder = new TempFolder();
        var a = folder.CreateFile("a.txt");
        var b = folder.CreateFile("b.txt");

        Assert.Null(FilePath.Resolve(a + " and " + b));
    }

    [Fact(DisplayName = "example 12: Resolve(two paths on two lines) => nothing")]
    public void Example12GivesNothingForTwoPathsOnTwoLines()
    {
        using var folder = new TempFolder();
        var a = folder.CreateFile("a.txt");
        var b = folder.CreateFile("b.txt");

        Assert.Null(FilePath.Resolve(a + "\n" + b));
    }

    [Fact(DisplayName = "example 13: CanExecute of either action(text: an existing file's path) => true")]
    public void Example13BothActionsCanExecuteOnAnExistingFilesPath()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("report.pdf");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = path });

        Assert.True(new CopyFileAtPathAction().CanExecute(item));
        Assert.True(new ShowPathInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 14: CanExecute of either action(PNG image) => false")]
    public void Example14NeitherActionCanExecuteOnAnImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });

        Assert.False(new CopyFileAtPathAction().CanExecute(item));
        Assert.False(new ShowPathInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 15: ExecuteAsync of CopyFileAtPathAction(text \"/home/anna/report.pdf\", which exists) => the clipboard holds { Files: [\"/home/anna/report.pdf\"] }, which is the history's newest item; nothing is pasted")]
    public async Task Example15CopyFileAtPathPutsTheFileOnTheClipboard()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("report.pdf");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = path });

        await new CopyFileAtPathAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var writes = harness.Backend.Writes;
        Assert.True(writes.Count > 0);
        Assert.Equal(new[] { path }, writes[writes.Count - 1].Files);
        Assert.Equal(new[] { path }, harness.History.Items[0].Snapshot.Files);
        Assert.Equal(0, harness.Paste.Calls);
    }

    [Fact(DisplayName = "example 16: ExecuteAsync of ShowPathInFileManagerAction(the same) => Launcher.RevealInFileManager(\"/home/anna/report.pdf\"); the history is unchanged")]
    public async Task Example16ShowPathInFileManagerRevealsThePath()
    {
        using var folder = new TempFolder();
        var path = folder.CreateFile("report.pdf");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = path });
        var historyCount = harness.History.Items.Count;
        var newestId = harness.History.Items[0].Id;

        await new ShowPathInFileManagerAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Equal(new[] { path }, harness.Launcher.RevealedPaths);
        Assert.Equal(historyCount, harness.History.Items.Count);
        Assert.Equal(newestId, harness.History.Items[0].Id);
    }

    private sealed class TempFolder : IDisposable
    {
        public TempFolder()
        {
            Path = Directory.CreateTempSubdirectory("ail-filepath-").FullName;
        }

        public string Path { get; }

        public string CreateFile(string name)
        {
            var file = System.IO.Path.Combine(Path, name);
            File.WriteAllText(file, "content");
            return file;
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
