// ail-derived-from: UrlDecode@df827876ada1e417
using System.Threading.Tasks;
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the UrlDecode node: the examples of its spec.</summary>
public sealed class UrlDecodeTests
{
    /// <summary>A link with a %-encoded space and UTF-8 letters is decoded.</summary>
    [Fact(DisplayName = "example 1: TryDecode(\"https://example.com/a%20b?q=%C3%A6%C3%B8\") => \"https://example.com/a b?q=æø\"")]
    public void Example1()
    {
        Assert.Equal("https://example.com/a b?q=æø", UrlDecodeAction.TryDecode("https://example.com/a%20b?q=%C3%A6%C3%B8"));
    }

    /// <summary>Upper- and lower-case hexadecimal digits both decode.</summary>
    [Fact(DisplayName = "example 2: TryDecode(\"name%3Dvalue%26x%3d1\") => \"name=value&x=1\"; lower-case hexadecimal digits work too")]
    public void Example2()
    {
        Assert.Equal("name=value&x=1", UrlDecodeAction.TryDecode("name%3Dvalue%26x%3d1"));
    }

    /// <summary>A + stays a +.</summary>
    [Fact(DisplayName = "example 3: TryDecode(\"a+b%21\") => \"a+b!\"; + is not a space")]
    public void Example3()
    {
        Assert.Equal("a+b!", UrlDecodeAction.TryDecode("a+b%21"));
    }

    /// <summary>A stray % is not a %-code.</summary>
    [Fact(DisplayName = "example 4: TryDecode(\"50% off\") => nothing; no %-code")]
    public void Example4()
    {
        Assert.Null(UrlDecodeAction.TryDecode("50% off"));
    }

    /// <summary>A trailing % is not a %-code.</summary>
    [Fact(DisplayName = "example 5: TryDecode(\"100%\") => nothing")]
    public void Example5()
    {
        Assert.Null(UrlDecodeAction.TryDecode("100%"));
    }

    /// <summary>A % followed by non-hexadecimal characters is not a %-code.</summary>
    [Fact(DisplayName = "example 6: TryDecode(\"%zz\") => nothing")]
    public void Example6()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%zz"));
    }

    /// <summary>Half a UTF-8 character is rejected.</summary>
    [Fact(DisplayName = "example 7: TryDecode(\"%C3\") => nothing; half a character is not UTF-8")]
    public void Example7()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%C3"));
    }

    /// <summary>A decoded control character is rejected.</summary>
    [Fact(DisplayName = "example 8: TryDecode(\"%00\") => nothing; a control character")]
    public void Example8()
    {
        Assert.Null(UrlDecodeAction.TryDecode("%00"));
    }

    /// <summary>An encoded % decodes to a %.</summary>
    [Fact(DisplayName = "example 9: TryDecode(\"100%25 sure\") => \"100% sure\"")]
    public void Example9()
    {
        Assert.Equal("100% sure", UrlDecodeAction.TryDecode("100%25 sure"));
    }

    /// <summary>No text gives nothing.</summary>
    [Fact(DisplayName = "example 10: TryDecode(nothing) => nothing")]
    public void Example10()
    {
        Assert.Null(UrlDecodeAction.TryDecode(null));
    }

    /// <summary>The action is offered for a text with a %-code.</summary>
    [Fact(DisplayName = "example 11: CanExecute(text \"a%20b\") => true")]
    public void Example11()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a%20b" });
        var action = new UrlDecodeAction();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>The action is not offered for a text without a %-code.</summary>
    [Fact(DisplayName = "example 12: CanExecute(text \"hello world\") => false")]
    public void Example12()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });
        var action = new UrlDecodeAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Executing pastes the decoded text and leaves the history unchanged.</summary>
    [Fact(DisplayName = "example 13: ExecuteAsync(text \"a%20b\") => pastes { Text: \"a b\" }; the history is unchanged")]
    public async Task Example13()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "a%20b" });
        var historyCountBefore = harness.History.Items.Count;
        var action = new UrlDecodeAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var write = Assert.Single(harness.Backend.Writes);
        Assert.Equal("a b", write.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
