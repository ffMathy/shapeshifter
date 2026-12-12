// ail-derived-from: UrlDecode@ce32b7ea6ee00ffb
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the UrlDecode node's examples.</summary>
public sealed class UrlDecodeTests
{
    /// <summary>A link with a %-encoded space and UTF-8 letters is decoded.</summary>
    [Fact(DisplayName = "example 1: TryDecode(\"https://example.com/a%20b?q=%C3%A6%C3%B8\") => \"https://example.com/a b?q=æø\"")]
    public void Example01DecodesLinkWithSpaceAndUtf8()
    {
        Assert.Equal("https://example.com/a b?q=æø", UrlDecodeAction.TryDecode("https://example.com/a%20b?q=%C3%A6%C3%B8"));
    }

    /// <summary>Upper- and lower-case hexadecimal digits both decode.</summary>
    [Fact(DisplayName = "example 2: TryDecode(\"name%3Dvalue%26x%3d1\") => \"name=value&x=1\"; lower-case hexadecimal digits work too")]
    public void Example02DecodesEitherCaseOfHexDigits()
    {
        Assert.Equal("name=value&x=1", UrlDecodeAction.TryDecode("name%3Dvalue%26x%3d1"));
    }

    /// <summary>A plus sign stays a plus sign.</summary>
    [Fact(DisplayName = "example 3: TryDecode(\"a+b%21\") => \"a+b!\"; + is not a space")]
    public void Example03KeepsPlus()
    {
        Assert.Equal("a+b!", UrlDecodeAction.TryDecode("a+b%21"));
    }

    /// <summary>A stray % without two hexadecimal digits is not a %-code.</summary>
    [Fact(DisplayName = "example 4: TryDecode(\"50% off\") => nothing; no %-code")]
    public void Example04StrayPercentGivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode("50% off"));
    }

    /// <summary>A trailing % is not a %-code.</summary>
    [Fact(DisplayName = "example 5: TryDecode(\"100%\") => nothing")]
    public void Example05TrailingPercentGivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode("100%"));
    }

    /// <summary>A % followed by non-hexadecimal characters is not a %-code.</summary>
    [Fact(DisplayName = "example 6: TryDecode(\"%zz\") => nothing")]
    public void Example06NonHexGivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%zz"));
    }

    /// <summary>Half a UTF-8 character is rejected.</summary>
    [Fact(DisplayName = "example 7: TryDecode(\"%C3\") => nothing; half a character is not UTF-8")]
    public void Example07InvalidUtf8GivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%C3"));
    }

    /// <summary>A decoded control character is rejected.</summary>
    [Fact(DisplayName = "example 8: TryDecode(\"%00\") => nothing; a control character")]
    public void Example08ControlCharacterGivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%00"));
    }

    /// <summary>An encoded percent sign decodes to a percent sign.</summary>
    [Fact(DisplayName = "example 9: TryDecode(\"100%25 sure\") => \"100% sure\"")]
    public void Example09EncodedPercentDecodes()
    {
        Assert.Equal("100% sure", UrlDecodeAction.TryDecode("100%25 sure"));
    }

    /// <summary>No text gives nothing.</summary>
    [Fact(DisplayName = "example 10: TryDecode(nothing) => nothing")]
    public void Example10NullGivesNothing()
    {
        Assert.Null(UrlDecodeAction.TryDecode(null));
    }

    /// <summary>The action is offered for text holding a %-code.</summary>
    [Fact(DisplayName = "example 11: CanExecute(text \"a%20b\") => true")]
    public void Example11CanExecuteWithPercentCode()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a%20b" });

        Assert.True(new UrlDecodeAction().CanExecute(item));
    }

    /// <summary>The action is not offered for text without a %-code.</summary>
    [Fact(DisplayName = "example 12: CanExecute(text \"hello world\") => false")]
    public void Example12CannotExecuteWithoutPercentCode()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });

        Assert.False(new UrlDecodeAction().CanExecute(item));
    }

    /// <summary>Executing pastes the decoded text and leaves the history unchanged.</summary>
    [Fact(DisplayName = "example 13: ExecuteAsync(text \"a%20b\") => pastes { Text: \"a b\" }; the history is unchanged")]
    public async Task Example13ExecutePastesDecodedText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a%20b" });
        var countBefore = harness.History.Items.Count;

        await new UrlDecodeAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var write = Assert.Single(harness.Backend.Writes);
        Assert.Equal("a b", write.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(countBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
