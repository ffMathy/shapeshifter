// ail-derived-from: PasteAsMarkdown@2c23558c8f233514
using System.Text;
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteAsMarkdown node: one test per example in its spec.</summary>
public sealed class PasteAsMarkdownTests
{
    /// <summary>Converts a heading and a paragraph with bold, italic and a link.</summary>
    [Fact(DisplayName = "example 1: Convert(\"<h1>Title</h1><p>Some <b>bold</b> and <i>italic</i> and a <a href=\\\"https://example.com\\\">link</a>.</p>\") => \"# Title\\n\\nSome **bold** and *italic* and a [link](https://example.com).\"")]
    public void Example1ConvertHeadingAndParagraph()
    {
        var result = PasteAsMarkdownAction.Convert(
            "<h1>Title</h1><p>Some <b>bold</b> and <i>italic</i> and a <a href=\"https://example.com\">link</a>.</p>");

        Assert.Equal("# Title\n\nSome **bold** and *italic* and a [link](https://example.com).", result);
    }

    /// <summary>Converts an unordered list.</summary>
    [Fact(DisplayName = "example 2: Convert(\"<ul><li>one</li><li>two</li></ul>\") => \"- one\\n- two\"")]
    public void Example2ConvertUnorderedList()
    {
        var result = PasteAsMarkdownAction.Convert("<ul><li>one</li><li>two</li></ul>");

        Assert.Equal("- one\n- two", result);
    }

    /// <summary>Converts an ordered list.</summary>
    [Fact(DisplayName = "example 3: Convert(\"<ol><li>a</li><li>b</li></ol>\") => \"1. a\\n2. b\"")]
    public void Example3ConvertOrderedList()
    {
        var result = PasteAsMarkdownAction.Convert("<ol><li>a</li><li>b</li></ol>");

        Assert.Equal("1. a\n2. b", result);
    }

    /// <summary>Converts a table to a GitHub-flavoured table.</summary>
    [Fact(DisplayName = "example 4: Convert(\"<table><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>\") => \"| A | B |\\n| --- | --- |\\n| 1 | 2 |\"")]
    public void Example4ConvertTable()
    {
        var result = PasteAsMarkdownAction.Convert(
            "<table><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>");

        Assert.Equal("| A | B |\n| --- | --- |\n| 1 | 2 |", result);
    }

    /// <summary>Drops the fragment comments browsers add and keeps inline code.</summary>
    [Fact(DisplayName = "example 5: Convert(\"<html><body><!--StartFragment--><p>Hi <code>code</code></p><!--EndFragment--></body></html>\") => \"Hi `code`\"; the comments browsers add are dropped")]
    public void Example5ConvertDropsComments()
    {
        var result = PasteAsMarkdownAction.Convert(
            "<html><body><!--StartFragment--><p>Hi <code>code</code></p><!--EndFragment--></body></html>");

        Assert.Equal("Hi `code`", result);
    }

    /// <summary>Keeps a link whose text is its address plain, and keeps only the text of unknown tags.</summary>
    [Fact(DisplayName = "example 6: Convert(\"<p>Hi <a href=\\\"https://e.com\\\">https://e.com</a> <blink>odd</blink></p>\") => \"Hi https://e.com odd\"; a link whose text is its address stays plain, unknown tags keep only their text")]
    public void Example6ConvertSmartHrefAndUnknownTags()
    {
        var result = PasteAsMarkdownAction.Convert(
            "<p>Hi <a href=\"https://e.com\">https://e.com</a> <blink>odd</blink></p>");

        Assert.Equal("Hi https://e.com odd", result);
    }

    /// <summary>Is offered for text with an HTML format.</summary>
    [Fact(DisplayName = "example 7: CanExecute(text \"Hello World\" + raw \"text/html\" \"<b>Hello</b> World\") => true")]
    public void Example7CanExecuteTextWithHtml()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            Text = "Hello World",
            RawFormats = [new RawClipboardFormat("text/html", Encoding.UTF8.GetBytes("<b>Hello</b> World"))],
        });
        IClipboardAction action = new PasteAsMarkdownAction();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>Is not offered for text without an HTML format.</summary>
    [Fact(DisplayName = "example 8: CanExecute(text \"hello world\") => false; no HTML format")]
    public void Example8CanExecutePlainText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });
        IClipboardAction action = new PasteAsMarkdownAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Is not offered when the HTML converts to nothing but white space.</summary>
    [Fact(DisplayName = "example 9: CanExecute(raw \"text/html\" \"<p> </p>\" only) => false; nothing to paste")]
    public void Example9CanExecuteBlankHtml()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            RawFormats = [new RawClipboardFormat("text/html", Encoding.UTF8.GetBytes("<p> </p>"))],
        });
        IClipboardAction action = new PasteAsMarkdownAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Is not offered for an image.</summary>
    [Fact(DisplayName = "example 10: CanExecute(PNG image) => false")]
    public void Example10CanExecuteImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            Image = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A],
        });
        IClipboardAction action = new PasteAsMarkdownAction();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Pastes the Markdown and leaves the history unchanged.</summary>
    [Fact(DisplayName = "example 11: ExecuteAsync(text \"Hello World\" + raw \"text/html\" \"<b>Hello</b> World\") => pastes { Text: \"**Hello** World\" }; the history is unchanged")]
    public async Task Example11ExecuteAsyncPastesMarkdown()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            Text = "Hello World",
            RawFormats = [new RawClipboardFormat("text/html", Encoding.UTF8.GetBytes("<b>Hello</b> World"))],
        });
        IClipboardAction action = new PasteAsMarkdownAction();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("**Hello** World", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        var remaining = Assert.Single(harness.History.Items);
        Assert.Equal(item.Id, remaining.Id);
    }
}
