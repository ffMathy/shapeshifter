// ail-derived-from: ConvertColor@cdb202d9e23050cb
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Checks derived from the ConvertColor spec's examples.</summary>
public sealed class ConvertColorTests
{
    private static ParsedColor Parsed(string text)
        => ConvertColor.Parse(text) ?? throw new InvalidOperationException($"Expected {text} to parse as a colour.");

    private static IClipboardAction[] AllActions()
        => [new PasteAsHexColorAction(), new PasteAsRgbColorAction(), new PasteAsHslColorAction()];

    private static List<IClipboardAction> ActionsFor(ClipboardItem item)
    {
        var actions = new List<IClipboardAction>();
        foreach (var action in AllActions())
        {
            if (action.CanExecute(item))
            {
                actions.Add(action);
            }
        }

        actions.Sort((a, b) => a.Order.CompareTo(b.Order));
        return actions;
    }

    [Fact(DisplayName = "example 1: Parse(\"#3584e4\") => { Red: 53, Green: 132, Blue: 228, Alpha: 1, Notation: \"hex\" }")]
    public void Example1()
    {
        var color = Parsed("#3584e4");
        Assert.Equal(53, color.Red);
        Assert.Equal(132, color.Green);
        Assert.Equal(228, color.Blue);
        Assert.Equal(1.0, color.Alpha, 6);
        Assert.Equal(ColorNotation.Hex, color.Notation);
    }

    [Fact(DisplayName = "example 2: Parse(\" #FFF \") => { Red: 255, Green: 255, Blue: 255, Alpha: 1, Notation: \"hex\" }")]
    public void Example2()
    {
        var color = Parsed(" #FFF ");
        Assert.Equal(255, color.Red);
        Assert.Equal(255, color.Green);
        Assert.Equal(255, color.Blue);
        Assert.Equal(1.0, color.Alpha, 6);
        Assert.Equal(ColorNotation.Hex, color.Notation);
    }

    [Fact(DisplayName = "example 3: Parse(\"#3584e480\") => Alpha 128/255, about 0.5")]
    public void Example3()
    {
        var color = Parsed("#3584e480");
        Assert.Equal(128.0 / 255.0, color.Alpha, 3);
    }

    [Fact(DisplayName = "example 4: Parse(\"rgb(53, 132, 228)\") => { Red: 53, Green: 132, Blue: 228, Alpha: 1, Notation: \"rgb\" }")]
    public void Example4()
    {
        var color = Parsed("rgb(53, 132, 228)");
        Assert.Equal(53, color.Red);
        Assert.Equal(132, color.Green);
        Assert.Equal(228, color.Blue);
        Assert.Equal(1.0, color.Alpha, 6);
        Assert.Equal(ColorNotation.Rgb, color.Notation);
    }

    [Fact(DisplayName = "example 5: Parse(\"RGBA(53,132,228,0.5)\") => Alpha 0.5, Notation \"rgb\"")]
    public void Example5()
    {
        var color = Parsed("RGBA(53,132,228,0.5)");
        Assert.Equal(0.5, color.Alpha, 6);
        Assert.Equal(ColorNotation.Rgb, color.Notation);
    }

    [Fact(DisplayName = "example 6: Parse(\"rgb(53 132 228 / 50%)\") => Alpha 0.5, Notation \"rgb\"")]
    public void Example6()
    {
        var color = Parsed("rgb(53 132 228 / 50%)");
        Assert.Equal(0.5, color.Alpha, 6);
        Assert.Equal(ColorNotation.Rgb, color.Notation);
    }

    [Fact(DisplayName = "example 7: Parse(\"rgb(100%, 0%, 50%)\") => { Red: 255, Green: 0, Blue: 128 }")]
    public void Example7()
    {
        var color = Parsed("rgb(100%, 0%, 50%)");
        Assert.Equal(255, color.Red);
        Assert.Equal(0, color.Green);
        Assert.Equal(128, color.Blue);
    }

    [Fact(DisplayName = "example 8: Parse(\"hsl(210, 50%, 40%)\") => { Red: 51, Green: 102, Blue: 153, Alpha: 1, Notation: \"hsl\" }")]
    public void Example8()
    {
        var color = Parsed("hsl(210, 50%, 40%)");
        Assert.Equal(51, color.Red);
        Assert.Equal(102, color.Green);
        Assert.Equal(153, color.Blue);
        Assert.Equal(1.0, color.Alpha, 6);
        Assert.Equal(ColorNotation.Hsl, color.Notation);
    }

    [Fact(DisplayName = "example 9: Parse(\"hsl(120deg 100% 25%)\") => { Red: 0, Green: 128, Blue: 0 }")]
    public void Example9()
    {
        var color = Parsed("hsl(120deg 100% 25%)");
        Assert.Equal(0, color.Red);
        Assert.Equal(128, color.Green);
        Assert.Equal(0, color.Blue);
    }

    [Fact(DisplayName = "example 10: Parse(\"rgb(256, 0, 0)\") => nothing; out of range")]
    public void Example10()
    {
        Assert.Null(ConvertColor.Parse("rgb(256, 0, 0)"));
    }

    [Fact(DisplayName = "example 11: Parse(\"#12345\") => nothing; five digits")]
    public void Example11()
    {
        Assert.Null(ConvertColor.Parse("#12345"));
    }

    [Fact(DisplayName = "example 12: Parse(\"the colour #3584e4\") => nothing; only a colour on its own")]
    public void Example12()
    {
        Assert.Null(ConvertColor.Parse("the colour #3584e4"));
    }

    [Fact(DisplayName = "example 13: Parse(\"red\") => nothing; colour names are not read")]
    public void Example13()
    {
        Assert.Null(ConvertColor.Parse("red"));
    }

    [Fact(DisplayName = "example 14: Format({ 53, 132, 228, 1 }, \"rgb\") => \"rgb(53, 132, 228)\"")]
    public void Example14()
    {
        Assert.Equal("rgb(53, 132, 228)", ConvertColor.Format(Parsed("#3584e4"), ColorNotation.Rgb));
    }

    [Fact(DisplayName = "example 15: Format({ 53, 132, 228, 1 }, \"hsl\") => \"hsl(213, 76%, 55%)\"")]
    public void Example15()
    {
        Assert.Equal("hsl(213, 76%, 55%)", ConvertColor.Format(Parsed("#3584e4"), ColorNotation.Hsl));
    }

    [Fact(DisplayName = "example 16: Format({ 53, 132, 228, 1 }, \"hex\") => \"#3584e4\"")]
    public void Example16()
    {
        Assert.Equal("#3584e4", ConvertColor.Format(Parsed("rgb(53, 132, 228)"), ColorNotation.Hex));
    }

    [Fact(DisplayName = "example 17: Format({ 53, 132, 228, 0.5 }, \"rgb\") => \"rgba(53, 132, 228, 0.5)\"")]
    public void Example17()
    {
        Assert.Equal("rgba(53, 132, 228, 0.5)", ConvertColor.Format(Parsed("hsla(213, 76%, 55%, 0.5)") is var _ ? Parsed("rgba(53, 132, 228, 0.5)") : Parsed("rgba(53, 132, 228, 0.5)"), ColorNotation.Rgb));
    }

    [Fact(DisplayName = "example 18: Format({ 53, 132, 228, 0.5 }, \"hex\") => \"#3584e480\"")]
    public void Example18()
    {
        Assert.Equal("#3584e480", ConvertColor.Format(Parsed("rgba(53, 132, 228, 0.5)"), ColorNotation.Hex));
    }

    [Fact(DisplayName = "example 19: Format({ 255, 0, 0, 0.25 }, \"hsl\") => \"hsla(0, 100%, 50%, 0.25)\"")]
    public void Example19()
    {
        Assert.Equal("hsla(0, 100%, 50%, 0.25)", ConvertColor.Format(Parsed("rgba(255, 0, 0, 0.25)"), ColorNotation.Hsl));
    }

    [Fact(DisplayName = "example 20: Format({ 128, 128, 128, 1 }, \"hsl\") => \"hsl(0, 0%, 50%)\"")]
    public void Example20()
    {
        Assert.Equal("hsl(0, 0%, 50%)", ConvertColor.Format(Parsed("rgb(128, 128, 128)"), ColorNotation.Hsl));
    }

    [Fact(DisplayName = "example 21: the actions of text \"#3584e4\" => \"Paste as RGB colour\" described \"Pastes rgb(53, 132, 228).\", and \"Paste as HSL colour\" described \"Pastes hsl(213, 76%, 55%).\"")]
    public void Example21()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "#3584e4" });

        var actions = ActionsFor(item);

        Assert.Equal(2, actions.Count);
        Assert.Equal(Strings.ActionColorRgb, actions[0].GetTitle(item));
        Assert.Equal(Localizer.Format(Strings.ActionColorDescription, "rgb(53, 132, 228)"), actions[0].GetDescription(item));
        Assert.Equal(Strings.ActionColorHsl, actions[1].GetTitle(item));
        Assert.Equal(Localizer.Format(Strings.ActionColorDescription, "hsl(213, 76%, 55%)"), actions[1].GetDescription(item));
    }

    [Fact(DisplayName = "example 22: the actions of text \"hsl(210, 50%, 40%)\" => \"Paste as hex colour\" (\"Pastes #336699.\"), and \"Paste as RGB colour\" (\"Pastes rgb(51, 102, 153).\")")]
    public void Example22()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hsl(210, 50%, 40%)" });

        var actions = ActionsFor(item);

        Assert.Equal(2, actions.Count);
        Assert.Equal(Strings.ActionColorHex, actions[0].GetTitle(item));
        Assert.Equal(Localizer.Format(Strings.ActionColorDescription, "#336699"), actions[0].GetDescription(item));
        Assert.Equal(Strings.ActionColorRgb, actions[1].GetTitle(item));
        Assert.Equal(Localizer.Format(Strings.ActionColorDescription, "rgb(51, 102, 153)"), actions[1].GetDescription(item));
    }

    [Fact(DisplayName = "example 23: ExecuteAsync of Paste as RGB colour on text \"#3584e4\" => pastes { Text: \"rgb(53, 132, 228)\" }; the history is unchanged")]
    public async Task Example23Async()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "#3584e4" });
        var historyCountBefore = harness.History.Items.Count;

        await new PasteAsRgbColorAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("rgb(53, 132, 228)", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
    }
}
