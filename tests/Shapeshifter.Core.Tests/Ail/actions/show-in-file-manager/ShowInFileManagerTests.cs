// ail-derived-from: ShowInFileManager@8ff22676c8d200e9
using System.Globalization;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the ShowInFileManager node's examples.</summary>
public sealed class ShowInFileManagerTests
{
    [Fact(DisplayName = "example 1: CanExecute(files [an existing file]) => true")]
    public void Example1()
    {
        using var temp = new TempDirectory();
        var file = temp.CreateFile("a.txt");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [file] });

        Assert.True(new ShowInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 2: CanExecute(files [an existing folder]) => true")]
    public void Example2()
    {
        using var temp = new TempDirectory();
        var folder = temp.CreateFolder("photos");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [folder] });

        Assert.True(new ShowInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 3: CanExecute(files [the path of nothing]) => false; it was moved or deleted since it was copied")]
    public void Example3()
    {
        using var temp = new TempDirectory();
        var missing = Path.Combine(temp.Path, "gone.txt");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [missing] });

        Assert.False(new ShowInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 4: CanExecute(files [\"\\\\\\\\server\\\\share\\\\a.txt\"]) => false")]
    public void Example4()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [@"\\server\share\a.txt"] });

        Assert.False(new ShowInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 5: CanExecute(text \"hello\") => false")]
    public void Example5()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });

        Assert.False(new ShowInFileManagerAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 6: GetDescription(files [an existing file, another]) => \"Opens the folder these files are in, with them selected.\"")]
    public void Example6()
    {
        using var temp = new TempDirectory();
        var first = temp.CreateFile("a.txt");
        var second = temp.CreateFile("b.txt");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        try
        {
            Assert.Equal(
                "Opens the folder these files are in, with them selected.",
                new ShowInFileManagerAction().GetDescription(item));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact(DisplayName = "example 7: ExecuteAsync(files [\"/home/anna/a.txt\", \"/home/anna/b.txt\"], both existing) => the launcher reveals \"/home/anna/a.txt\"; nothing is pasted")]
    public async Task Example7()
    {
        using var temp = new TempDirectory();
        var first = temp.CreateFile("a.txt");
        var second = temp.CreateFile("b.txt");
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = [first, second] });

        await new ShowInFileManagerAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var revealed = Assert.Single(harness.Launcher.RevealedPaths);
        Assert.Equal(first, revealed);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Empty(harness.Backend.Writes);
    }

    private sealed class TempDirectory : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("shapeshifter-tests-");

        public string Path => _directory.FullName;

        public string CreateFile(string name)
        {
            var path = System.IO.Path.Combine(Path, name);
            File.WriteAllText(path, "content");
            return path;
        }

        public string CreateFolder(string name)
        {
            var path = System.IO.Path.Combine(Path, name);
            Directory.CreateDirectory(path);
            return path;
        }

        public void Dispose()
        {
            try
            {
                _directory.Delete(recursive: true);
            }
            catch (IOException)
            {
            }
        }
    }
}
