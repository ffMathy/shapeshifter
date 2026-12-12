// ail-derived-from: PasteTrimmed@3d85b777dd7b8f4f
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteTrimmed node's examples.</summary>
public sealed class PasteTrimmedTests
{
    private static readonly byte[] PngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4,
        0x89, 0x00, 0x00, 0x00, 0x0A, 0x49, 0x44, 0x41,
        0x54, 0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00,
        0x05, 0x00, 0x01, 0x0D, 0x0A, 0x2D, 0xB4, 0x00,
        0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE,
        0x42, 0x60, 0x82,
    ];

    /// <summary>Text with a leading space and a trailing line break can be trimmed.</summary>
    [Fact(DisplayName = "example 1: CanExecute(text \"  hello\\n\") => true")]
    public void Example1CanExecuteTextWithLeadingSpacesAndTrailingLineBreak()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "  hello\n" });
        var action = new PasteTrimmedAction();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>Text with nothing to trim is not offered.</summary>
    [Fact(DisplayName = "example 2: CanExecute(text \"hello\") => false")]
    public void Example2CanExecuteTextWithNothingToTrim()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>White space inside the text does not count.</summary>
    [Fact(DisplayName = "example 3: CanExecute(text \"a b\") => false; white space inside the text does not count")]
    public void Example3CanExecuteTextWithInnerWhiteSpaceOnly()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a b" });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Text that is only white space is not offered.</summary>
    [Fact(DisplayName = "example 4: CanExecute(text \"   \") => false")]
    public void Example4CanExecuteTextOfOnlyWhiteSpace()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "   " });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>A leading non-breaking space counts as white space.</summary>
    [Fact(DisplayName = "example 5: CanExecute(text \"\u00A0hello\") => true; a non-breaking space is white space")]
    public void Example5CanExecuteTextWithLeadingNonBreakingSpace()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "\u00A0hello" });
        var action = new PasteTrimmedAction();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>An image is not offered.</summary>
    [Fact(DisplayName = "example 6: CanExecute(PNG image) => false")]
    public void Example6CanExecutePngImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Only the start and end are trimmed; the inner layout stays.</summary>
    [Fact(DisplayName = "example 7: ExecuteAsync(text \"\\n\\n  two\\n  lines \\t\\r\\n\") => pastes { Text: \"two\\n  lines\" }")]
    public async Task Example7ExecuteAsyncPastesTrimmedText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "\n\n  two\n  lines \t\r\n" });
        var action = new PasteTrimmedAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("two\n  lines", written.Text);
        Assert.Null(written.Image);
        Assert.Equal(1, harness.Paste.Calls);
    }

    /// <summary>What is pasted is not added to the history.</summary>
    [Fact(DisplayName = "example 8: ExecuteAsync(text \" x\") => the history is unchanged")]
    public async Task Example8ExecuteAsyncLeavesHistoryUnchanged()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = " x" });
        var action = new PasteTrimmedAction();
        var before = harness.History.Items.Select(i => i.Id).ToList();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var after = harness.History.Items.Select(i => i.Id).ToList();
        Assert.Equal(before, after);
    }
}
