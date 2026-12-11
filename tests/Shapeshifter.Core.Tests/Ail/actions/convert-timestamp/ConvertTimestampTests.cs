// ail-derived-from: ConvertTimestamp@3ed252ffdc26c7e4
using System;
using System.Globalization;
using System.Threading.Tasks;
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the ConvertTimestamp node's examples.</summary>
public sealed class ConvertTimestampTests
{
    private static DateTimeOffset Utc(int hour, int minute, int second, int millisecond = 0) =>
        new(2026, 11, 26, hour, minute, second, millisecond, TimeSpan.Zero);

    private static void InEnglish(Action body)
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            body();
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = uiCulture;
        }
    }

    [Fact(DisplayName = "example 1: ParseUnix(\"1795703400\") => 2026-11-26T14:30:00Z, Milliseconds false")]
    public void Example1()
    {
        var result = ConvertTimestamp.ParseUnix("1795703400");
        if (result is not { Instant: var instant, Milliseconds: var milliseconds })
        {
            Assert.Fail("ParseUnix gave nothing");
            return;
        }

        Assert.Equal(Utc(14, 30, 0), instant);
        Assert.False(milliseconds);
    }

    [Fact(DisplayName = "example 2: ParseUnix(\" 1795703400123 \") => 2026-11-26T14:30:00.123Z, Milliseconds true")]
    public void Example2()
    {
        var result = ConvertTimestamp.ParseUnix(" 1795703400123 ");
        if (result is not { Instant: var instant, Milliseconds: var milliseconds })
        {
            Assert.Fail("ParseUnix gave nothing");
            return;
        }

        Assert.Equal(Utc(14, 30, 0, 123), instant);
        Assert.True(milliseconds);
    }

    [Fact(DisplayName = "example 3: ParseUnix(\"999999999\") => nothing; nine digits")]
    public void Example3()
    {
        Assert.Null(ConvertTimestamp.ParseUnix("999999999"));
    }

    [Fact(DisplayName = "example 4: ParseUnix(\"0999999999\") => nothing; before 1000000000")]
    public void Example4()
    {
        Assert.Null(ConvertTimestamp.ParseUnix("0999999999"));
    }

    [Fact(DisplayName = "example 5: ParseUnix(\"12345678901\") => nothing; eleven digits")]
    public void Example5()
    {
        Assert.Null(ConvertTimestamp.ParseUnix("12345678901"));
    }

    [Fact(DisplayName = "example 6: ParseUnix(\"1795703400.5\") => nothing")]
    public void Example6()
    {
        Assert.Null(ConvertTimestamp.ParseUnix("1795703400.5"));
    }

    [Fact(DisplayName = "example 7: FormatDate(2026-11-26T14:30:00Z, +01:00, false) => \"2026-11-26T15:30:00+01:00\"")]
    public void Example7()
    {
        Assert.Equal(
            "2026-11-26T15:30:00+01:00",
            ConvertTimestamp.FormatDate(Utc(14, 30, 0), TimeSpan.FromHours(1), false));
    }

    [Fact(DisplayName = "example 8: FormatDate(2026-11-26T14:30:00Z, 0, false) => \"2026-11-26T14:30:00Z\"")]
    public void Example8()
    {
        Assert.Equal(
            "2026-11-26T14:30:00Z",
            ConvertTimestamp.FormatDate(Utc(14, 30, 0), TimeSpan.Zero, false));
    }

    [Fact(DisplayName = "example 9: FormatDate(2026-11-26T14:30:00.123Z, -05:00, true) => \"2026-11-26T09:30:00.123-05:00\"")]
    public void Example9()
    {
        Assert.Equal(
            "2026-11-26T09:30:00.123-05:00",
            ConvertTimestamp.FormatDate(Utc(14, 30, 0, 123), TimeSpan.FromHours(-5), true));
    }

    [Fact(DisplayName = "example 10: FormatDate(2026-11-26T14:30:00Z, +05:30, true) => \"2026-11-26T20:00:00.000+05:30\"")]
    public void Example10()
    {
        Assert.Equal(
            "2026-11-26T20:00:00.000+05:30",
            ConvertTimestamp.FormatDate(Utc(14, 30, 0), new TimeSpan(5, 30, 0), true));
    }

    [Fact(DisplayName = "example 11: ParseDate(\"2026-11-26T14:30:00Z\") => 2026-11-26T14:30:00Z")]
    public void Example11()
    {
        var result = ConvertTimestamp.ParseDate("2026-11-26T14:30:00Z");
        if (result is not { } instant)
        {
            Assert.Fail("ParseDate gave nothing");
            return;
        }

        Assert.Equal(Utc(14, 30, 0), instant);
    }

    [Fact(DisplayName = "example 12: ParseDate(\"2026-11-26 15:30+01:00\") => 2026-11-26T14:30:00Z")]
    public void Example12()
    {
        var result = ConvertTimestamp.ParseDate("2026-11-26 15:30+01:00");
        if (result is not { } instant)
        {
            Assert.Fail("ParseDate gave nothing");
            return;
        }

        Assert.Equal(Utc(14, 30, 0), instant);
    }

    [Fact(DisplayName = "example 13: ParseDate(\"2026-11-26T09:30:00.75-0500\") => 2026-11-26T14:30:00.75Z")]
    public void Example13()
    {
        var result = ConvertTimestamp.ParseDate("2026-11-26T09:30:00.75-0500");
        if (result is not { } instant)
        {
            Assert.Fail("ParseDate gave nothing");
            return;
        }

        Assert.Equal(Utc(14, 30, 0, 750), instant);
    }

    [Fact(DisplayName = "example 14: ParseDate(\"2026-11-26\") => nothing; a date alone")]
    public void Example14()
    {
        Assert.Null(ConvertTimestamp.ParseDate("2026-11-26"));
    }

    [Fact(DisplayName = "example 15: ParseDate(\"14:30\") => nothing")]
    public void Example15()
    {
        Assert.Null(ConvertTimestamp.ParseDate("14:30"));
    }

    [Fact(DisplayName = "example 16: ParseDate(\"26/11/2026 14:30\") => nothing; not ISO 8601")]
    public void Example16()
    {
        Assert.Null(ConvertTimestamp.ParseDate("26/11/2026 14:30"));
    }

    [Fact(DisplayName = "example 17: ParseDate(\"2026-13-01T00:00Z\") => nothing; no 13th month")]
    public void Example17()
    {
        Assert.Null(ConvertTimestamp.ParseDate("2026-13-01T00:00Z"));
    }

    [Fact(DisplayName = "example 18: FormatUnix(2026-11-26T14:30:00.75Z) => \"1795703400\"")]
    public void Example18()
    {
        Assert.Equal("1795703400", ConvertTimestamp.FormatUnix(Utc(14, 30, 0, 750)));
    }

    [Fact(DisplayName = "example 19: CanExecute of PasteAsDateAction(text \"1795703400\") => true;  of PasteAsUnixTimeAction => false")]
    public void Example19()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "1795703400" });

        Assert.True(new PasteAsDateAction().CanExecute(item));
        Assert.False(new PasteAsUnixTimeAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 20: CanExecute of PasteAsUnixTimeAction(text \"2026-11-26T14:30:00Z\") => true;  GetDescription => \"Pastes 1795703400.\"")]
    public void Example20()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "2026-11-26T14:30:00Z" });
        var action = new PasteAsUnixTimeAction();

        Assert.True(action.CanExecute(item));
        InEnglish(() => Assert.Equal("Pastes 1795703400.", action.GetDescription(item)));
    }

    [Fact(DisplayName = "example 21: ExecuteAsync of PasteAsUnixTimeAction(text \"2026-11-26T14:30:00Z\") => pastes { Text: \"1795703400\" }; the history is unchanged")]
    public async Task Example21()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "2026-11-26T14:30:00Z" });
        var countBefore = harness.History.Items.Count;

        await new PasteAsUnixTimeAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal("1795703400", written.Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(countBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
