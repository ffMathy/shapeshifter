// ail-derived-from: PasteTrimmed@0a03e5e74abfd9f0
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
    ];

    /// <summary>Text with leading spaces and a trailing line break can be trimmed.</summary>
    [Fact(DisplayName = "example 1: CanExecute(text \"  hello\\n\") => true")]
    public void Example1CanExecuteLeadingSpacesAndTrailingLineBreak()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "  hello\n" });
        var action = new PasteTrimmedAction();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>Text without white space at its ends is not offered.</summary>
    [Fact(DisplayName = "example 2: CanExecute(text \"hello\") => false")]
    public void Example2CanExecuteNoWhiteSpace()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>White space inside the text does not count.</summary>
    [Fact(DisplayName = "example 3: CanExecute(text \"a b\") => false; white space inside the text does not count")]
    public void Example3CanExecuteInnerWhiteSpaceOnly()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a b" });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Text made only of white space is not offered.</summary>
    [Fact(DisplayName = "example 4: CanExecute(text \"   \") => false")]
    public void Example4CanExecuteOnlyWhiteSpace()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "   " });
        var action = new PasteTrimmedAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>A leading non-breaking space counts as white space.</summary>
    [Fact(DisplayName = "example 5: CanExecute(text \"\u00A0hello\") => true; a non-breaking space is white space")]
    public void Example5CanExecuteNonBreakingSpace()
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
        Assert.Empty(written.Files);
        Assert.Equal(1, harness.Paste.Calls);
    }

    /// <summary>Pasting trimmed text adds nothing to the history.</summary>
    [Fact(DisplayName = "example 8: ExecuteAsync(text \" x\") => the history is unchanged")]
    public async Task Example8ExecuteAsyncLeavesHistoryUnchanged()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = " x" });
        var action = new PasteTrimmedAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var only = Assert.Single(harness.History.Items);
        Assert.Same(item, only);
    }
}
