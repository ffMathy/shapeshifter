// ail-derived-from: ReformatJson@7afd5a8e7379a4e7
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the ReformatJson node: its examples, one test each.</summary>
public sealed class ReformatJsonTests
{
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52];

    private static ClipboardItem TextItem(ActionTestHarness harness, string text) =>
        harness.AddToHistory(new ClipboardSnapshot { Text = text });

    [Fact(DisplayName = @"example 1: Format(""{\""a\"":1,\""b\"":[true,null,\""x\""]}"") => ""{\n  \""a\"": 1,\n  \""b\"": [\n    true,\n    null,\n    \""x\""\n  ]\n}""")]
    public void Example01FormatNestedObject()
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
    public void Example03FormatKeepsNumbersAsWritten()
    {
        Assert.Equal("[\n  1.50,\n  2e3\n]", ReformatJsonAction.Format("[1.50,2e3]"));
    }

    [Fact(DisplayName = @"example 4: Format(""{\""name\"":\""Søren & <co>\""}"") => ""{\n  \""name\"": \""Søren & <co>\""\n}""")]
    public void Example04FormatWritesCharactersAsThemselves()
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
    public void Example06MinifyRemovesWhiteSpace()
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
        var action = new ReformatJsonAction();
        var item = TextItem(harness, "{\"a\":1}");

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionFormatJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 9: CanExecute(text ""  [1, 2]\n"") => true;  GetTitle => ""Paste formatted JSON""; white space around the text does not count")]
    public void Example09SurroundingWhiteSpaceDoesNotCount()
    {
        using var harness = new ActionTestHarness();
        var action = new ReformatJsonAction();
        var item = TextItem(harness, "  [1, 2]\n");

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionFormatJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 10: CanExecute(text ""{\n  \""a\"": 1\n}"") => true;  GetTitle => ""Paste minified JSON""")]
    public void Example10MultiLineObjectOffersMinify()
    {
        using var harness = new ActionTestHarness();
        var action = new ReformatJsonAction();
        var item = TextItem(harness, "{\n  \"a\": 1\n}");

        Assert.True(action.CanExecute(item));
        Assert.Equal(Strings.ActionMinifyJson, action.GetTitle(item));
    }

    [Fact(DisplayName = @"example 11: CanExecute(text ""42"") => false; only an object or an array")]
    public void Example11NumberIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "42")));
    }

    [Fact(DisplayName = @"example 12: CanExecute(text ""\""just a string\"""") => false")]
    public void Example12StringIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "\"just a string\"")));
    }

    [Fact(DisplayName = @"example 13: CanExecute(text ""{a: 1}"") => false; names must be quoted")]
    public void Example13UnquotedNameIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "{a: 1}")));
    }

    [Fact(DisplayName = @"example 14: CanExecute(text ""{\""a\"":1,}"") => false; a trailing comma")]
    public void Example14TrailingCommaIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "{\"a\":1,}")));
    }

    [Fact(DisplayName = @"example 15: CanExecute(text ""{\""a\"":1} // note"") => false; a comment")]
    public void Example15CommentIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "{\"a\":1} // note")));
    }

    [Fact(DisplayName = @"example 16: CanExecute(text ""{\""a\"":1}{\""b\"":2}"") => false; two values")]
    public void Example16TwoValuesAreNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "{\"a\":1}{\"b\":2}")));
    }

    [Fact(DisplayName = @"example 17: CanExecute(text ""hello"") => false")]
    public void Example17PlainTextIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        Assert.False(new ReformatJsonAction().CanExecute(TextItem(harness, "hello")));
    }

    [Fact(DisplayName = "example 18: CanExecute(PNG image) => false")]
    public void Example18ImageIsNotOffered()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = PngBytes });

        Assert.False(new ReformatJsonAction().CanExecute(item));
    }

    [Fact(DisplayName = @"example 19: ExecuteAsync(text ""{\""a\"":1}"") => pastes { Text: ""{\n  \""a\"": 1\n}"" }; the history is unchanged")]
    public async Task Example19ExecutePastesFormattedJson()
    {
        using var harness = new ActionTestHarness();
        var action = new ReformatJsonAction();
        var item = TextItem(harness, "{\"a\":1}");
        var historyCount = harness.History.Items.Count;

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("{\n  \"a\": 1\n}", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCount, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }

    [Fact(DisplayName = @"example 20: ExecuteAsync(text ""{\n  \""a\"": 1\n}"") => pastes { Text: ""{\""a\"":1}"" }")]
    public async Task Example20ExecutePastesMinifiedJson()
    {
        using var harness = new ActionTestHarness();
        var action = new ReformatJsonAction();
        var item = TextItem(harness, "{\n  \"a\": 1\n}");

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("{\"a\":1}", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
    }
}
