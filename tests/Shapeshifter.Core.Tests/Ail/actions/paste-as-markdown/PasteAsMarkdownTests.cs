// ail-derived-from: PasteAsMarkdown@afb54e9f62b1ffa9
using System.Text;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteAsMarkdown node's examples.</summary>
public sealed class PasteAsMarkdownTests
{
    private static RawClipboardFormat Html(string html) =>
        new("text/html", Encoding.UTF8.GetBytes(html));

    [Fact(DisplayName = "example 1: Convert(\"<h1>Title</h1><p>Some <b>bold</b> and <i>italic</i> and a <a href=\\\"https://example.com\\\">link</a>.</p>\") => \"# Title\\n\\nSome **bold** and *italic* and a [link](https://example.com).\"")]
    public void Example1()
    {
        var result = PasteAsMarkdownAction.Convert("<h1>Title</h1><p>Some <b>bold</b> and <i>italic</i> and a <a href=\"https://example.com\">link</a>.</p>");

        Assert.Equal("# Title\n\nSome **bold** and *italic* and a [link](https://example.com).", result);
    }

    [Fact(DisplayName = "example 2: Convert(\"<ul><li>one</li><li>two</li></ul>\") => \"- one\\n- two\"")]
    public void Example2()
    {
        var result = PasteAsMarkdownAction.Convert("<ul><li>one</li><li>two</li></ul>");

        Assert.Equal("- one\n- two", result);
    }

    [Fact(DisplayName = "example 3: Convert(\"<ol><li>a</li><li>b</li></ol>\") => \"1. a\\n2. b\"")]
    public void Example3()
    {
        var result = PasteAsMarkdownAction.Convert("<ol><li>a</li><li>b</li></ol>");

        Assert.Equal("1. a\n2. b", result);
    }

    [Fact(DisplayName = "example 4: Convert(\"<table><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>\") => \"| A | B |\\n| --- | --- |\\n| 1 | 2 |\"")]
    public void Example4()
    {
        var result = PasteAsMarkdownAction.Convert("<table><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>");

        Assert.Equal("| A | B |\n| --- | --- |\n| 1 | 2 |", result);
    }

    [Fact(DisplayName = "example 5: Convert(\"<html><body><!--StartFragment--><p>Hi <code>code</code></p><!--EndFragment--></body></html>\") => \"Hi `code`\"; the comments browsers add are dropped")]
    public void Example5()
    {
        var result = PasteAsMarkdownAction.Convert("<html><body><!--StartFragment--><p>Hi <code>code</code></p><!--EndFragment--></body></html>");

        Assert.Equal("Hi `code`", result);
    }

    [Fact(DisplayName = "example 6: Convert(\"<p>Hi <a href=\\\"https://e.com\\\">https://e.com</a> <blink>odd</blink></p>\") => \"Hi https://e.com odd\"; a link whose text is its address stays plain, unknown tags keep only their text")]
    public void Example6()
    {
        var result = PasteAsMarkdownAction.Convert("<p>Hi <a href=\"https://e.com\">https://e.com</a> <blink>odd</blink></p>");

        Assert.Equal("Hi https://e.com odd", result);
    }

    [Fact(DisplayName = "example 7: CanExecute(text \"Hello World\" + raw \"text/html\" \"<b>Hello</b> World\") => true")]
    public void Example7()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            Text = "Hello World",
            RawFormats = [Html("<b>Hello</b> World")],
        });

        Assert.True(new PasteAsMarkdownAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 8: CanExecute(text \"hello world\") => false; no HTML format")]
    public void Example8()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello world" });

        Assert.False(new PasteAsMarkdownAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 9: CanExecute(raw \"text/html\" \"<p> </p>\" only) => false; nothing to paste")]
    public void Example9()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            RawFormats = [Html("<p> </p>")],
        });

        Assert.False(new PasteAsMarkdownAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 10: CanExecute(PNG image) => false")]
    public void Example10()
    {
        using var harness = new ActionTestHarness();
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52];
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = png });

        Assert.False(new PasteAsMarkdownAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 11: ExecuteAsync(text \"Hello World\" + raw \"text/html\" \"<b>Hello</b> World\") => pastes { Text: \"**Hello** World\" }; the history is unchanged")]
    public async Task Example11()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot
        {
            Text = "Hello World",
            RawFormats = [Html("<b>Hello</b> World")],
        });
        var countBefore = harness.History.Items.Count;

        await new PasteAsMarkdownAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        Assert.Equal("**Hello** World", harness.Backend.Writes[0].Text);
        Assert.Null(harness.Backend.Writes[0].Image);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(countBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
