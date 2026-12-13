// ail-derived-from: WriteEmail@16bc0d8fd1f6c351
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the WriteEmail node: its examples, translated once into tests.</summary>
public sealed class WriteEmailTests
{
    /// <summary>Checks example 1.</summary>
    [Fact(DisplayName = "example 1: ParseAddress(\"anna@example.com\") => \"anna@example.com\"")]
    public void Example1()
    {
        Assert.Equal("anna@example.com", WriteEmailAction.ParseAddress("anna@example.com"));
    }

    /// <summary>Checks example 2.</summary>
    [Fact(DisplayName = "example 2: ParseAddress(\"  mailto:Anna.Berg+news@mail.example.co.uk \") => \"Anna.Berg+news@mail.example.co.uk\"")]
    public void Example2()
    {
        Assert.Equal(
            "Anna.Berg+news@mail.example.co.uk",
            WriteEmailAction.ParseAddress("  mailto:Anna.Berg+news@mail.example.co.uk "));
    }

    /// <summary>Checks example 3.</summary>
    [Fact(DisplayName = "example 3: ParseAddress(\"søren@eksempel.dk\") => \"søren@eksempel.dk\"; any letters")]
    public void Example3()
    {
        Assert.Equal("søren@eksempel.dk", WriteEmailAction.ParseAddress("søren@eksempel.dk"));
    }

    /// <summary>Checks example 4.</summary>
    [Fact(DisplayName = "example 4: ParseAddress(\"anna@localhost\") => nothing; one label")]
    public void Example4()
    {
        Assert.Null(WriteEmailAction.ParseAddress("anna@localhost"));
    }

    /// <summary>Checks example 5.</summary>
    [Fact(DisplayName = "example 5: ParseAddress(\"anna@example.c\") => nothing; the last label is too short")]
    public void Example5()
    {
        Assert.Null(WriteEmailAction.ParseAddress("anna@example.c"));
    }

    /// <summary>Checks example 6.</summary>
    [Fact(DisplayName = "example 6: ParseAddress(\"anna@@example.com\") => nothing")]
    public void Example6()
    {
        Assert.Null(WriteEmailAction.ParseAddress("anna@@example.com"));
    }

    /// <summary>Checks example 7.</summary>
    [Fact(DisplayName = "example 7: ParseAddress(\".anna@example.com\") => nothing")]
    public void Example7()
    {
        Assert.Null(WriteEmailAction.ParseAddress(".anna@example.com"));
    }

    /// <summary>Checks example 8.</summary>
    [Fact(DisplayName = "example 8: ParseAddress(\"write to anna@example.com\") => nothing; only an address on its own")]
    public void Example8()
    {
        Assert.Null(WriteEmailAction.ParseAddress("write to anna@example.com"));
    }

    /// <summary>Checks example 9.</summary>
    [Fact(DisplayName = "example 9: ParseAddress(\"anna@example.com, bo@example.com\") => nothing; one address")]
    public void Example9()
    {
        Assert.Null(WriteEmailAction.ParseAddress("anna@example.com, bo@example.com"));
    }

    /// <summary>Checks example 10.</summary>
    [Fact(DisplayName = "example 10: CanExecute(text \"anna@example.com\") => true;  GetDescription => \"Opens a new email to anna@example.com.\"")]
    public void Example10()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "anna@example.com" });
        var action = new WriteEmailAction();

        Assert.True(action.CanExecute(item));
        Assert.Equal(
            Localizer.Format(Strings.ActionWriteEmailDescription, "anna@example.com"),
            action.GetDescription(item));
    }

    /// <summary>Checks example 11.</summary>
    [Fact(DisplayName = "example 11: CanExecute(PNG image) => false")]
    public void Example11()
    {
        using var harness = new ActionTestHarness();
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = png });
        var action = new WriteEmailAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Checks example 12.</summary>
    [Fact(DisplayName = "example 12: ExecuteAsync(text \"anna@example.com\") => opens mailto:anna@example.com; nothing is pasted, the clipboard and the history are unchanged")]
    public async Task Example12()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "anna@example.com" });
        var action = new WriteEmailAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var opened = Assert.Single(harness.Launcher.OpenedUrls);
        Assert.Equal("mailto:anna@example.com", opened.ToString());
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Empty(harness.Backend.Writes);
        var remaining = Assert.Single(harness.History.Items);
        Assert.Equal(item.Id, remaining.Id);
        Assert.Equal("anna@example.com", remaining.Snapshot.Text);
    }
}
