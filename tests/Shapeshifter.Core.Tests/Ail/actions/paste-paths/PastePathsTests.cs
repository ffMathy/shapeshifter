// ail-derived-from: PastePaths@fe9cd22ba08f2a4c
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Checks derived from the PastePaths spec examples.</summary>
public sealed class PastePathsTests
{
    private static readonly byte[] PngBytes =
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52];

    [Fact(DisplayName = "example 1: Join([\"/home/anna/report.pdf\"]) => \"/home/anna/report.pdf\"")]
    public void Example1()
    {
        var result = PastePathsAction.Join(["/home/anna/report.pdf"]);

        Assert.Equal("/home/anna/report.pdf", result);
    }

    [Fact(DisplayName = "example 2: Join([\"/a/x.txt\", \"/a/y.txt\"]) on Linux => \"/a/x.txt\\n/a/y.txt\"")]
    public void Example2()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "This example is stated for Linux.");

        var result = PastePathsAction.Join(["/a/x.txt", "/a/y.txt"]);

        Assert.Equal("/a/x.txt\n/a/y.txt", result);
    }

    [Fact(DisplayName = "example 3: Join([\"C:\\\\a\\\\x.txt\", \"C:\\\\a\\\\y.txt\"]) on Windows => \"C:\\\\a\\\\x.txt\\r\\nC:\\\\a\\\\y.txt\"")]
    public void Example3()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "This example is stated for Windows.");

        var result = PastePathsAction.Join(["C:\\a\\x.txt", "C:\\a\\y.txt"]);

        Assert.Equal("C:\\a\\x.txt\r\nC:\\a\\y.txt", result);
    }

    [Fact(DisplayName = "example 4: Join([\"/a/My file.txt\"]) => \"/a/My file.txt\"; no quotes are added")]
    public void Example4()
    {
        var result = PastePathsAction.Join(["/a/My file.txt"]);

        Assert.Equal("/a/My file.txt", result);
    }

    [Fact(DisplayName = "example 5: GetTitle(files [\"/a/x.txt\"]) => \"Paste path\";  GetTitle(files [\"/a/x.txt\", \"/a/y.txt\"]) => \"Paste paths\"")]
    public void Example5()
    {
        using var harness = new ActionTestHarness();
        var one = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt"] });
        var two = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt", "/a/y.txt"] });
        var action = new PastePathsAction();

        Assert.Equal(Strings.ActionPastePath, action.GetTitle(one));
        Assert.Equal(Strings.ActionPastePaths, action.GetTitle(two));
    }

    [Fact(DisplayName = "example 6: CanExecute(files [\"/a/x.txt\"]) => true")]
    public void Example6()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt"] });
        var action = new PastePathsAction();

        Assert.True(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"/a/x.txt\") => false")]
    public void Example7()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "/a/x.txt" });
        var action = new PastePathsAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 8: CanExecute(PNG image) => false")]
    public void Example8()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var action = new PastePathsAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 9: ExecuteAsync(files [\"/a/x.txt\", \"/a/y.txt\"]) => pastes { Text: Join([\"/a/x.txt\", \"/a/y.txt\"]) }; the history is unchanged")]
    public async Task Example9()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Files = ["/a/x.txt", "/a/y.txt"] });
        var historyBefore = harness.History.Items.Select(i => i.Id).ToList();
        var action = new PastePathsAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal(PastePathsAction.Join(["/a/x.txt", "/a/y.txt"]), written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        var historyAfter = harness.History.Items.Select(i => i.Id).ToList();
        Assert.Equal(historyBefore, historyAfter);
    }
}
