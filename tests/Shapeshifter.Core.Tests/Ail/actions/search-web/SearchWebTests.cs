// ail-derived-from: SearchWeb@3c82182b9731ab69
using System.Globalization;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the SearchWeb node: the examples of SearchWebAction.</summary>
public sealed class SearchWebTests
{
    private static void AssertUrl(string expected, Uri? actual)
    {
        Assert.NotNull(actual);
        Assert.Equal(expected, actual.AbsoluteUri);
    }

    /// <summary>Example 1.</summary>
    [Fact(DisplayName = "example 1: SearchUrl(\"shapeshifter clipboard\") => https://duckduckgo.com/?q=shapeshifter%20clipboard")]
    public void Example1SearchUrlEncodesSpace()
    {
        AssertUrl("https://duckduckgo.com/?q=shapeshifter%20clipboard", SearchWebAction.SearchUrl("shapeshifter clipboard"));
    }

    /// <summary>Example 2.</summary>
    [Fact(DisplayName = "example 2: SearchUrl(\"  NullReferenceException  \") => https://duckduckgo.com/?q=NullReferenceException")]
    public void Example2SearchUrlTrimsWhiteSpace()
    {
        AssertUrl("https://duckduckgo.com/?q=NullReferenceException", SearchWebAction.SearchUrl("  NullReferenceException  "));
    }

    /// <summary>Example 3.</summary>
    [Fact(DisplayName = "example 3: SearchUrl(\"C# & .NET?\") => https://duckduckgo.com/?q=C%23%20%26%20.NET%3F")]
    public void Example3SearchUrlEncodesReservedCharacters()
    {
        AssertUrl("https://duckduckgo.com/?q=C%23%20%26%20.NET%3F", SearchWebAction.SearchUrl("C# & .NET?"));
    }

    /// <summary>Example 4.</summary>
    [Fact(DisplayName = "example 4: SearchUrl(\"æble\") => https://duckduckgo.com/?q=%C3%A6ble")]
    public void Example4SearchUrlEncodesNonAscii()
    {
        AssertUrl("https://duckduckgo.com/?q=%C3%A6ble", SearchWebAction.SearchUrl("æble"));
    }

    /// <summary>Example 5.</summary>
    [Fact(DisplayName = "example 5: SearchUrl(\"two\\nlines\") => nothing")]
    public void Example5SearchUrlRejectsLineBreak()
    {
        Assert.Null(SearchWebAction.SearchUrl("two\nlines"));
    }

    /// <summary>Example 6.</summary>
    [Fact(DisplayName = "example 6: SearchUrl(\"   \") => nothing")]
    public void Example6SearchUrlRejectsWhiteSpaceOnly()
    {
        Assert.Null(SearchWebAction.SearchUrl("   "));
    }

    /// <summary>Example 7.</summary>
    [Fact(DisplayName = "example 7: SearchUrl(\"!!!\") => nothing; no letter or digit")]
    public void Example7SearchUrlRejectsTextWithoutLetterOrDigit()
    {
        Assert.Null(SearchWebAction.SearchUrl("!!!"));
    }

    /// <summary>Example 8.</summary>
    [Fact(DisplayName = "example 8: SearchUrl(\"https://example.com/page\") => nothing; Open link opens it")]
    public void Example8SearchUrlRejectsLinkOnItsOwn()
    {
        Assert.Null(SearchWebAction.SearchUrl("https://example.com/page"));
    }

    /// <summary>Example 9.</summary>
    [Fact(DisplayName = "example 9: SearchUrl(a text of 201 characters) => nothing")]
    public void Example9SearchUrlRejectsTooLongText()
    {
        Assert.Null(SearchWebAction.SearchUrl(new string('a', 201)));
    }

    /// <summary>Example 10.</summary>
    [Fact(DisplayName = "example 10: CanExecute(text \"hello world\") => true;  GetDescription => \"Searches DuckDuckGo for this text in your browser.\"")]
    public void Example10CanExecuteTextAndDescriptionNamesEngine()
    {
        var previousUi = CultureInfo.CurrentUICulture;
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });
            var action = new SearchWebAction();

            Assert.True(action.CanExecute(item));
            Assert.Equal("Searches DuckDuckGo for this text in your browser.", action.GetDescription(item));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUi;
            CultureInfo.CurrentCulture = previous;
        }
    }

    /// <summary>Example 11.</summary>
    [Fact(DisplayName = "example 11: CanExecute(PNG image) => false")]
    public void Example11CanExecuteImageIsFalse()
    {
        using var harness = new ActionTestHarness();
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = png });
        var action = new SearchWebAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Example 12.</summary>
    [Fact(DisplayName = "example 12: ExecuteAsync(text \"hello world\") => opens https://duckduckgo.com/?q=hello%20world; nothing is pasted, the clipboard and the history are unchanged")]
    public async Task Example12ExecuteOpensSearchAndPastesNothing()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });
        var action = new SearchWebAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var opened = Assert.Single(harness.Launcher.OpenedUrls);
        Assert.Equal("https://duckduckgo.com/?q=hello%20world", opened.AbsoluteUri);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Empty(harness.Backend.Writes);
        var remaining = Assert.Single(harness.History.Items);
        Assert.Equal(item.Id, remaining.Id);
    }
}
