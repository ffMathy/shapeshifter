// ail-derived-from: ReformatJson@46cee1ee30af2ef5
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the ReformatJson node's examples.</summary>
public sealed class ReformatJsonTests
{
    private static readonly byte[] PngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4, 0x89,
    ];

    [Fact(DisplayName = @"example 1: Format(""{\""a\"":1,\""b\"":[true,null,\""x\""]}"") => ""{\n  \""a\"": 1,\n  \""b\"": [\n    true,\n    null,\n    \""x\""\n  ]\n}""")]
    public void Example01FormatNested()
    {
        Assert.Equal(
            "{\n  \"a\": 1,\n  \"b\": [\n    true,\n    null,\n    \"x\"\n  ]\n}",
            ReformatJsonAction.Format("{\"a\":1,\"b\":[true,null,\"x\"]}"));
    }

    [Fact(DisplayName = @"example 2: Format(""{\""empty\"":{},\""none\"":[]}"") => ""{\n  \""empty\"": {},\n  \""none\"": []\n}""")]
    public void Example02FormatEmptyContainers()
    {
        Assert.Equal(
            "{\n  \"empty\": {},\n  \"none\": []\n}",
            ReformatJsonAction.Format("{\"empty\":{},\"none\":[]}"));
    }

    [Fact(DisplayName = @"example 3: Format(""[1.50,2e3]"") => ""[\n  1.50,\n  2e3\n]""; numbers stay as written")]
    public void Example03FormatKeepsNumbers()
    {
        Assert.Equal("[\n  1.50,\n  2e3\n]", ReformatJsonAction.Format("[1.50,2e3]"));
    }

    [Fact(DisplayName = @"example 4: Format(""{\""name\"":\""Søren & <co>\""}"") => ""{\n  \""name\"": \""Søren & <co>\""\n}""")]
    public void Example04FormatKeepsCharacters()
    {
        Assert.Equal(
            "{\n  \"name\": \"Søren & <co>\"\n}",
            ReformatJsonAction.Format("{\"name\":\"Søren & <co>\"}"));
    }

    [Fact(DisplayName = @"example 5: Format(""{\""a\"":1,\""a\"":2}"") => ""{\n  \""a\"": 1,\n  \""a\"": 2\n}""")]
    public void Example05FormatKeepsRepeatedNames()
    {
        Assert.Equal(
            "{\n  \"a\": 1,\n  \"a\": 2\n}",
            ReformatJsonAction.Format("{\"a\":1,\"a\":2}"));
    }

    [Fact(DisplayName = @"example 6: Minify(""{\n  \""a\"": 1,\n  \""b\"": [ true, \""x y\"" ]\n}"") => ""{\""a\"":1,\""b\"":[true,\""x y\""]}""")]
    public void Example06Minify()
    {
        Assert.Equal(
            "{\"a\":1,\"b\":[true,\"x y\"]}",
            ReformatJsonAction.Minify("{\n  \"a\": 1,\n  \"b\": [ true, \"x y\" ]\n}"));
    }

    [Fact(DisplayName = @"example 7: Minify(""[\""line\\nbreak\""]"") => ""[\""line\\nbreak\""]""")]
    public void Example07MinifyKeepsEscapes()
    {
        Assert.Equal("[\"line\\nbreak\"]", ReformatJsonAction.Minify("[\"line\\nbreak\"]"));
    }

    [Fact(DisplayName = @"example 8: CanExecute(text ""{\""a\"":1}"") => true;  GetTitle => ""Paste formatted JSON""")]
    public void Example08OneLineObjectOffersFormat()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\"a\":1}" });
        var action = new ReformatJsonAction();

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionFormatJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 9: CanExecute(text ""  [1, 2]\n"") => true;  GetTitle => ""Paste formatted JSON""; white space around the text does not count")]
    public void Example09SurroundingWhiteSpaceDoesNotCount()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "  [1, 2]\n" });
        var action = new ReformatJsonAction();

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionFormatJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 10: CanExecute(text ""{\n  \""a\"": 1\n}"") => true;  GetTitle => ""Paste minified JSON""")]
    public void Example10MultiLineObjectOffersMinify()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\n  \"a\": 1\n}" });
        var action = new ReformatJsonAction();

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionMinifyJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 11: CanExecute(text ""42"") => false; only an object or an array")]
    public void Example11NumberIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "42" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 12: CanExecute(text ""\""just a string\"""") => false")]
    public void Example12StringIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "\"just a string\"" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 13: CanExecute(text ""{a: 1}"") => false; names must be quoted")]
    public void Example13UnquotedNameIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{a: 1}" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 14: CanExecute(text ""{\""a\"":1,}"") => false; a trailing comma")]
    public void Example14TrailingCommaIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\"a\":1,}" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 15: CanExecute(text ""{\""a\"":1} // note"") => false; a comment")]
    public void Example15CommentIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\"a\":1} // note" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 16: CanExecute(text ""{\""a\"":1}{\""b\"":2}"") => false; two values")]
    public void Example16TwoValuesAreNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\"a\":1}{\"b\":2}" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 17: CanExecute(text ""hello"") => false")]
    public void Example17PlainTextIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 18: CanExecute(PNG image) => false")]
    public void Example18ImageIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 19: ExecuteAsync(text ""{\""a\"":1}"") => pastes { Text: ""{\n  \""a\"": 1\n}"" }; the history is unchanged")]
    public async Task Example19ExecutePastesFormatted()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\"a\":1}" });
        var countBefore = harness.History.Items.Count;

        await new ReformatJsonAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        Assert.Equal("{\n  \"a\": 1\n}", harness.Backend.Writes[0].Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(countBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }

    [Fact(DisplayName = @"example 20: ExecuteAsync(text ""{\n  \""a\"": 1\n}"") => pastes { Text: ""{\""a\"":1}"" }")]
    public async Task Example20ExecutePastesMinified()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "{\n  \"a\": 1\n}" });

        await new ReformatJsonAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        Assert.Equal("{\"a\":1}", harness.Backend.Writes[0].Text);
        Assert.Equal(1, harness.Paste.Calls);
    }
}
