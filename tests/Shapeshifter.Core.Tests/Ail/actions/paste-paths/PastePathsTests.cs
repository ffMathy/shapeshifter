// ail-derived-from: PastePaths@bf06306e05438e28
using System.Globalization;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PastePaths node: the examples of its spec.</summary>
public sealed class PastePathsTests
{
    /// <summary>The first eight bytes of every PNG file, enough to stand in for an image.</summary>
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Fact(DisplayName = "example 1: Join([\"/home/anna/report.pdf\"]) => \"/home/anna/report.pdf\"")]
    public void Example1()
    {
        Assert.Equal("/home/anna/report.pdf", PastePathsAction.Join(["/home/anna/report.pdf"]));
    }

    [Fact(DisplayName = "example 2: Join([\"/a/x.txt\", \"/a/y.txt\"]) on Linux => \"/a/x.txt\\n/a/y.txt\"")]
    public void Example2()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "This example is about Linux.");

        Assert.Equal("/a/x.txt\n/a/y.txt", PastePathsAction.Join(["/a/x.txt", "/a/y.txt"]));
    }

    [Fact(DisplayName = "example 3: Join([\"C:\\\\a\\\\x.txt\", \"C:\\\\a\\\\y.txt\"]) on Windows => \"C:\\\\a\\\\x.txt\\r\\nC:\\\\a\\\\y.txt\"")]
    public void Example3()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "This example is about Windows.");

        Assert.Equal("C:\\a\\x.txt\r\nC:\\a\\y.txt", PastePathsAction.Join(["C:\\a\\x.txt", "C:\\a\\y.txt"]));
    }

    [Fact(DisplayName = "example 4: Join([\"/a/My file.txt\"]) => \"/a/My file.txt\"; no quotes are added")]
    public void Example4()
    {
        var joined = PastePathsAction.Join(["/a/My file.txt"]);

        Assert.Equal("/a/My file.txt", joined);
        Assert.DoesNotContain("\"", joined, StringComparison.Ordinal);
        Assert.DoesNotContain("'", joined, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "example 5: GetTitle(files [\"/a/x.txt\"]) => \"Paste path\";  GetTitle(files [\"/a/x.txt\", \"/a/y.txt\"]) => \"Paste paths\"")]
    public void Example5()
    {
        var previousCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        try
        {
            using var harness = new ActionTestHarness();
            var oneFile = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt"] });
            var twoFiles = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt", "/a/y.txt"] });
            var action = new PastePathsAction();

            Assert.Equal("Paste path", action.GetTitle(oneFile));
            Assert.Equal("Paste paths", action.GetTitle(twoFiles));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousCulture;
        }
    }

    [Fact(DisplayName = "example 6: CanExecute(files [\"/a/x.txt\"]) => true")]
    public void Example6()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt"] });

        Assert.True(new PastePathsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"/a/x.txt\") => false")]
    public void Example7()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "/a/x.txt" });

        Assert.False(new PastePathsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 8: CanExecute(PNG image) => false")]
    public void Example8()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });

        Assert.False(new PastePathsAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 9: ExecuteAsync(files [\"/a/x.txt\", \"/a/y.txt\"]) => pastes { Text: Join([\"/a/x.txt\", \"/a/y.txt\"]) }; the history is unchanged")]
    public async Task Example9()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt", "/a/y.txt"] });
        var historyCountBefore = harness.History.Items.Count;

        await new PastePathsAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var write = Assert.Single(harness.Backend.Writes);
        Assert.Equal(PastePathsAction.Join(["/a/x.txt", "/a/y.txt"]), write.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
    }
}
