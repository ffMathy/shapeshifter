using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// Converts moments between Unix times and ISO 8601 dates and times, so a copied timestamp can be pasted in the other notation.
/// </summary>
public static partial class ConvertTimestamp
{
    /// <summary>
    /// Reads a Unix time: 10 digits of seconds or 13 digits of milliseconds since 1970-01-01T00:00:00Z, from 2001 on; anything else gives null.
    /// </summary>
    /// <param name="text">The text to read; white space at its start and end is ignored.</param>
    /// <returns>The moment and whether it was given in milliseconds, or null when the text is not such a Unix time.</returns>
    public static (DateTimeOffset Instant, bool Milliseconds)? ParseUnix(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var trimmed = text.Trim();
        if (trimmed.Length != 10 && trimmed.Length != 13)
        {
            return null;
        }

        foreach (var character in trimmed)
        {
            if (!char.IsAsciiDigit(character))
            {
                return null;
            }
        }

        var value = long.Parse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture);
        if (trimmed.Length == 10)
        {
            if (value < 1000000000L)
            {
                return null;
            }

            return (DateTimeOffset.FromUnixTimeSeconds(value), false);
        }

        if (value < 1000000000000L)
        {
            return null;
        }

        return (DateTimeOffset.FromUnixTimeMilliseconds(value), true);
    }

    /// <summary>
    /// Reads an ISO 8601 date and time; without Z or an offset it is read as a time in the computer's time zone.
    /// </summary>
    /// <param name="text">The text to read; white space at its start and end is ignored.</param>
    /// <returns>The moment, or null when the text is not an ISO 8601 date with a time.</returns>
    public static DateTimeOffset? ParseDate(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var match = DatePattern().Match(text.Trim());
        if (!match.Success)
        {
            return null;
        }

        var year = ParseNumber(match.Groups[1].Value);
        var month = ParseNumber(match.Groups[2].Value);
        var day = ParseNumber(match.Groups[3].Value);
        var hour = ParseNumber(match.Groups[4].Value);
        var minute = ParseNumber(match.Groups[5].Value);
        var second = match.Groups[6].Success ? ParseNumber(match.Groups[6].Value) : 0;

        if (year < 1 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month)
            || hour > 23 || minute > 59 || second > 59)
        {
            return null;
        }

        long fractionTicks = 0;
        if (match.Groups[7].Success)
        {
            var digits = match.Groups[7].Value;
            digits = digits.Length > 7 ? digits[..7] : digits.PadRight(7, '0');
            fractionTicks = long.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        }

        try
        {
            if (!match.Groups[8].Success)
            {
                var local = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Local).AddTicks(fractionTicks);
                return new DateTimeOffset(local);
            }

            var zone = match.Groups[8].Value;
            var offset = TimeSpan.Zero;
            if (zone != "Z")
            {
                var offsetHours = ParseNumber(zone.Substring(1, 2));
                var rest = zone[3..].TrimStart(':');
                var offsetMinutes = rest.Length == 0 ? 0 : ParseNumber(rest);
                if (offsetMinutes > 59)
                {
                    return null;
                }

                offset = new TimeSpan(offsetHours, offsetMinutes, 0);
                if (offset > TimeSpan.FromHours(14))
                {
                    return null;
                }

                if (zone[0] == '-')
                {
                    offset = -offset;
                }
            }

            var unspecified = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Unspecified).AddTicks(fractionTicks);
            return new DateTimeOffset(unspecified, offset);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    /// <summary>
    /// Writes a moment as "yyyy-MM-ddTHH:mm:ss" at the given offset, with ".fff" when asked, then "Z" for a zero offset or the offset as "+HH:mm" or "-HH:mm".
    /// </summary>
    /// <param name="instant">The moment to write.</param>
    /// <param name="offset">The offset from UTC to write it at.</param>
    /// <param name="milliseconds">Whether to write the milliseconds.</param>
    /// <returns>The ISO 8601 text.</returns>
    public static string FormatDate(DateTimeOffset instant, TimeSpan offset, bool milliseconds)
    {
        var shifted = instant.ToOffset(offset);
        var text = shifted.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
        if (milliseconds)
        {
            text += shifted.ToString(".fff", CultureInfo.InvariantCulture);
        }

        if (offset == TimeSpan.Zero)
        {
            return text + "Z";
        }

        var sign = offset < TimeSpan.Zero ? "-" : "+";
        var size = offset.Duration();
        return text + sign
            + size.Hours.ToString("00", CultureInfo.InvariantCulture) + ":"
            + size.Minutes.ToString("00", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Writes a moment as the whole seconds since 1970-01-01T00:00:00Z, rounded down.
    /// </summary>
    /// <param name="instant">The moment to write.</param>
    /// <returns>The Unix time as digits.</returns>
    public static string FormatUnix(DateTimeOffset instant)
    {
        return instant.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
    }

    private static int ParseNumber(string digits)
    {
        return int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"^([0-9]{4})-([0-9]{2})-([0-9]{2})[T ]([0-9]{2}):([0-9]{2})(?::([0-9]{2})(?:\.([0-9]+))?)?(Z|[+-][0-9]{2}(?::?[0-9]{2})?)?\z", RegexOptions.CultureInvariant)]
    private static partial Regex DatePattern();
}

/// <summary>
/// Pastes a copied Unix time as an ISO 8601 date and time in the computer's time zone.
/// </summary>
public sealed class PasteAsDateAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "paste-as-date";

    /// <summary>Where the action is listed among the others.</summary>
    public int Order => 49;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteAsDate;
    }

    /// <summary>Gives the action's description, which shows what it pastes.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Localizer.Format(Strings.ActionTimestampDescription, Result(item));
    }

    /// <summary>Tells whether the item is text holding a Unix time.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can convert the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && ConvertTimestamp.ParseUnix(item.Snapshot.Text) is not null;
    }

    /// <summary>Pastes the date and time without adding it to the history.</summary>
    /// <param name="item">The item to convert.</param>
    /// <param name="context">The services the action uses.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes once pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var snapshot = new ClipboardSnapshot { Text = Result(item) };
        await context.WriteAndPasteAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }

    private static string Result(ClipboardItem item)
    {
        var parsed = ConvertTimestamp.ParseUnix(item.Snapshot.Text)
            ?? throw new ArgumentException("The item does not hold a Unix time.", nameof(item));
        var offset = TimeZoneInfo.Local.GetUtcOffset(parsed.Instant);
        return ConvertTimestamp.FormatDate(parsed.Instant, offset, parsed.Milliseconds);
    }
}

/// <summary>
/// Pastes a copied ISO 8601 date and time as a Unix time in whole seconds.
/// </summary>
public sealed class PasteAsUnixTimeAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "paste-as-unix-time";

    /// <summary>Where the action is listed among the others.</summary>
    public int Order => 50;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteAsUnixTime;
    }

    /// <summary>Gives the action's description, which shows what it pastes.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Localizer.Format(Strings.ActionTimestampDescription, Result(item));
    }

    /// <summary>Tells whether the item is text holding an ISO 8601 date and time.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can convert the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && ConvertTimestamp.ParseDate(item.Snapshot.Text) is not null;
    }

    /// <summary>Pastes the Unix time without adding it to the history.</summary>
    /// <param name="item">The item to convert.</param>
    /// <param name="context">The services the action uses.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes once pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var snapshot = new ClipboardSnapshot { Text = Result(item) };
        await context.WriteAndPasteAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }

    private static string Result(ClipboardItem item)
    {
        var instant = ConvertTimestamp.ParseDate(item.Snapshot.Text)
            ?? throw new ArgumentException("The item does not hold an ISO 8601 date and time.", nameof(item));
        return ConvertTimestamp.FormatUnix(instant);
    }
}
