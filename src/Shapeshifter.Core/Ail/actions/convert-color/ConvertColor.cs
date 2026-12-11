using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Shapeshifter.Core.Ail;

/// <summary>The notations a copied colour can be read from and written in.</summary>
public enum ColorNotation
{
    /// <summary>Hexadecimal, such as #3584e4.</summary>
    Hex,

    /// <summary>The CSS rgb() function, such as rgb(53, 132, 228).</summary>
    Rgb,

    /// <summary>The CSS hsl() function, such as hsl(213, 76%, 55%).</summary>
    Hsl,
}

/// <summary>A colour read from text, with the notation it was written in.</summary>
/// <param name="Red">The red channel, 0 to 255.</param>
/// <param name="Green">The green channel, 0 to 255.</param>
/// <param name="Blue">The blue channel, 0 to 255.</param>
/// <param name="Alpha">The opacity, 0 to 1 (1 when the colour gives none).</param>
/// <param name="Notation">The notation the colour was written in.</param>
public sealed record ParsedColor(int Red, int Green, int Blue, double Alpha, ColorNotation Notation);

/// <summary>Reads a copied colour and writes it in another notation.</summary>
public static partial class ConvertColor
{
    /// <summary>Reads text that is exactly one colour, ignoring white space at its start and end; gives null when it is not.</summary>
    /// <param name="text">The text to read, or null.</param>
    /// <returns>The colour, or null when the text is not exactly one colour.</returns>
    public static ParsedColor? Parse(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var trimmed = text.Trim();
        var hex = HexRegex().Match(trimmed);
        if (hex.Success)
        {
            return ParseHex(hex.Groups["digits"].Value);
        }

        var function = FunctionRegex().Match(trimmed);
        if (!function.Success)
        {
            return null;
        }

        var tokens = SplitArguments(function.Groups["arguments"].Value);
        if (tokens is null)
        {
            return null;
        }

        double alpha = 1;
        if (tokens.Length == 4 && !TryReadAlpha(tokens[3], out alpha))
        {
            return null;
        }

        return function.Groups["name"].Value.StartsWith("rgb", StringComparison.OrdinalIgnoreCase)
            ? ParseRgb(tokens, alpha)
            : ParseHsl(tokens, alpha);
    }

    /// <summary>Writes a colour in the given notation.</summary>
    /// <param name="color">The colour to write.</param>
    /// <param name="notation">The notation to write it in.</param>
    /// <returns>The colour as text.</returns>
    public static string Format(ParsedColor color, ColorNotation notation)
    {
        ArgumentNullException.ThrowIfNull(color);

        var translucent = color.Alpha < 1;
        return notation switch
        {
            ColorNotation.Hex => FormatHex(color, translucent),
            ColorNotation.Rgb => translucent
                ? string.Create(CultureInfo.InvariantCulture, $"rgba({color.Red}, {color.Green}, {color.Blue}, {FormatAlpha(color.Alpha)})")
                : string.Create(CultureInfo.InvariantCulture, $"rgb({color.Red}, {color.Green}, {color.Blue})"),
            ColorNotation.Hsl => FormatHsl(color, translucent),
            _ => throw new ArgumentOutOfRangeException(nameof(notation)),
        };
    }

    internal static bool CanConvert(ClipboardItem item, ColorNotation notation)
    {
        ArgumentNullException.ThrowIfNull(item);

        return item.Kind == ClipboardContentKind.Text
            && Parse(item.Snapshot.Text) is { } color
            && color.Notation != notation;
    }

    internal static string Describe(ClipboardItem item, ColorNotation notation)
    {
        ArgumentNullException.ThrowIfNull(item);

        var color = Parse(item.Snapshot.Text);
        return color is null
            ? Strings.ActionColorDescription
            : Localizer.Format(Strings.ActionColorDescription, Format(color, notation));
    }

    internal static Task PasteAsync(ClipboardItem item, ActionContext context, ColorNotation notation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        return PasteCoreAsync(item, context, notation, cancellationToken);
    }

    private static async Task PasteCoreAsync(ClipboardItem item, ActionContext context, ColorNotation notation, CancellationToken cancellationToken)
    {
        var color = Parse(item.Snapshot.Text) ?? throw new InvalidOperationException();
        await context.WriteAndPasteAsync(new ClipboardSnapshot { Text = Format(color, notation) }, cancellationToken).ConfigureAwait(false);
    }

    private static ParsedColor ParseHex(string digits)
    {
        var size = digits.Length <= 4 ? 1 : 2;

        int Read(int index)
        {
            var value = int.Parse(digits.AsSpan(index * size, size), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
            return size == 1 ? value * 17 : value;
        }

        var alpha = digits.Length is 4 or 8 ? Read(3) / 255.0 : 1;
        return new ParsedColor(Read(0), Read(1), Read(2), alpha, ColorNotation.Hex);
    }

    private static string[]? SplitArguments(string arguments)
    {
        if (arguments.Contains(',', StringComparison.Ordinal))
        {
            var parts = arguments.Split(',');
            if (parts.Length is not (3 or 4))
            {
                return null;
            }

            for (var i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            return parts;
        }

        var halves = arguments.Split('/');
        if (halves.Length > 2)
        {
            return null;
        }

        var values = halves[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (values.Length != 3)
        {
            return null;
        }

        if (halves.Length == 1)
        {
            return values;
        }

        return [values[0], values[1], values[2], halves[1].Trim()];
    }

    private static ParsedColor? ParseRgb(string[] tokens, double alpha)
    {
        if (!TryReadChannel(tokens[0], out var red)
            || !TryReadChannel(tokens[1], out var green)
            || !TryReadChannel(tokens[2], out var blue))
        {
            return null;
        }

        return new ParsedColor(Round(red), Round(green), Round(blue), alpha, ColorNotation.Rgb);
    }

    private static ParsedColor? ParseHsl(string[] tokens, double alpha)
    {
        if (!TryReadHue(tokens[0], out var hue)
            || !TryReadPercentage(tokens[1], out var saturation)
            || !TryReadPercentage(tokens[2], out var lightness))
        {
            return null;
        }

        hue %= 360;
        if (hue < 0)
        {
            hue += 360;
        }

        var s = saturation / 100;
        var l = lightness / 100;

        double Channel(double n)
        {
            var k = (n + (hue / 30)) % 12;
            var a = s * Math.Min(l, 1 - l);
            return l - (a * Math.Max(-1, Math.Min(Math.Min(k - 3, 9 - k), 1)));
        }

        return new ParsedColor(
            Round(Channel(0) * 255),
            Round(Channel(8) * 255),
            Round(Channel(4) * 255),
            alpha,
            ColorNotation.Hsl);
    }

    private static bool TryReadNumber(string token, bool allowSign, out double value, out string unit)
    {
        value = 0;
        unit = string.Empty;

        var match = NumberRegex().Match(token);
        if (!match.Success || (!allowSign && match.Groups["sign"].Success))
        {
            return false;
        }

        value = double.Parse(
            match.Groups["number"].Value,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture);
        unit = match.Groups["unit"].Value;
        return true;
    }

    private static bool TryReadChannel(string token, out double channel)
    {
        channel = 0;
        if (!TryReadNumber(token, allowSign: false, out var value, out var unit))
        {
            return false;
        }

        if (unit.Length == 0)
        {
            channel = value;
            return value <= 255;
        }

        if (unit == "%")
        {
            channel = value * 255 / 100;
            return value <= 100;
        }

        return false;
    }

    private static bool TryReadHue(string token, out double hue)
    {
        if (!TryReadNumber(token, allowSign: true, out hue, out var unit))
        {
            return false;
        }

        return unit.Length == 0 || string.Equals(unit, "deg", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryReadPercentage(string token, out double percentage)
    {
        if (!TryReadNumber(token, allowSign: false, out percentage, out var unit))
        {
            return false;
        }

        return unit == "%" && percentage <= 100;
    }

    private static bool TryReadAlpha(string token, out double alpha)
    {
        alpha = 1;
        if (!TryReadNumber(token, allowSign: false, out var value, out var unit))
        {
            return false;
        }

        if (unit.Length == 0)
        {
            alpha = value;
            return value <= 1;
        }

        if (unit == "%")
        {
            alpha = value / 100;
            return value <= 100;
        }

        return false;
    }

    private static string FormatHex(ParsedColor color, bool translucent)
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"#{color.Red:x2}{color.Green:x2}{color.Blue:x2}");
        return translucent
            ? text + Round(color.Alpha * 255).ToString("x2", CultureInfo.InvariantCulture)
            : text;
    }

    private static string FormatHsl(ParsedColor color, bool translucent)
    {
        var r = color.Red / 255.0;
        var g = color.Green / 255.0;
        var b = color.Blue / 255.0;
        var max = Math.Max(r, Math.Max(g, b));
        var min = Math.Min(r, Math.Min(g, b));
        var l = (max + min) / 2;
        double h = 0;
        double s = 0;

        if (max != min)
        {
            var d = max - min;
            s = l > 0.5 ? d / (2 - max - min) : d / (max + min);

            if (max == r)
            {
                h = (g - b) / d;
                if (h < 0)
                {
                    h += 6;
                }
            }
            else if (max == g)
            {
                h = ((b - r) / d) + 2;
            }
            else
            {
                h = ((r - g) / d) + 4;
            }

            h *= 60;
        }

        var hue = Round(h);
        var saturation = Round(s * 100);
        var lightness = Round(l * 100);

        return translucent
            ? string.Create(CultureInfo.InvariantCulture, $"hsla({hue}, {saturation}%, {lightness}%, {FormatAlpha(color.Alpha)})")
            : string.Create(CultureInfo.InvariantCulture, $"hsl({hue}, {saturation}%, {lightness}%)");
    }

    private static string FormatAlpha(double alpha) =>
        Math.Round(alpha, 2, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture);

    private static int Round(double value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

    [GeneratedRegex(@"^#(?<digits>[0-9a-f]{8}|[0-9a-f]{6}|[0-9a-f]{4}|[0-9a-f]{3})\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HexRegex();

    [GeneratedRegex(@"^(?<name>rgba?|hsla?)\((?<arguments>[^()]*)\)\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex FunctionRegex();

    [GeneratedRegex(@"^(?<number>(?<sign>[+-])?(?:[0-9]+(?:\.[0-9]+)?|\.[0-9]+))(?<unit>%|deg)?\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex NumberRegex();
}

/// <summary>The action that pastes a copied colour in hexadecimal notation.</summary>
public sealed class PasteAsHexColorAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "paste-color-hex";

    /// <summary>Where the action appears among the actions.</summary>
    public int Order => 46;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionColorHex;
    }

    /// <summary>Gives the action's description, showing the colour that will be pasted.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The description.</returns>
    public string GetDescription(ClipboardItem item) => ConvertColor.Describe(item, ColorNotation.Hex);

    /// <summary>Tells whether the item is a colour not already in hexadecimal notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>True when the action applies to the item.</returns>
    public bool CanExecute(ClipboardItem item) => ConvertColor.CanConvert(item, ColorNotation.Hex);

    /// <summary>Pastes the item's colour in hexadecimal notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <param name="context">What the action may use.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the colour has been pasted.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default) =>
        ConvertColor.PasteAsync(item, context, ColorNotation.Hex, cancellationToken);
}

/// <summary>The action that pastes a copied colour in rgb() notation.</summary>
public sealed class PasteAsRgbColorAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "paste-color-rgb";

    /// <summary>Where the action appears among the actions.</summary>
    public int Order => 47;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionColorRgb;
    }

    /// <summary>Gives the action's description, showing the colour that will be pasted.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The description.</returns>
    public string GetDescription(ClipboardItem item) => ConvertColor.Describe(item, ColorNotation.Rgb);

    /// <summary>Tells whether the item is a colour not already in rgb() notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>True when the action applies to the item.</returns>
    public bool CanExecute(ClipboardItem item) => ConvertColor.CanConvert(item, ColorNotation.Rgb);

    /// <summary>Pastes the item's colour in rgb() notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <param name="context">What the action may use.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the colour has been pasted.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default) =>
        ConvertColor.PasteAsync(item, context, ColorNotation.Rgb, cancellationToken);
}

/// <summary>The action that pastes a copied colour in hsl() notation.</summary>
public sealed class PasteAsHslColorAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "paste-color-hsl";

    /// <summary>Where the action appears among the actions.</summary>
    public int Order => 48;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionColorHsl;
    }

    /// <summary>Gives the action's description, showing the colour that will be pasted.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>The description.</returns>
    public string GetDescription(ClipboardItem item) => ConvertColor.Describe(item, ColorNotation.Hsl);

    /// <summary>Tells whether the item is a colour not already in hsl() notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <returns>True when the action applies to the item.</returns>
    public bool CanExecute(ClipboardItem item) => ConvertColor.CanConvert(item, ColorNotation.Hsl);

    /// <summary>Pastes the item's colour in hsl() notation.</summary>
    /// <param name="item">The chosen item.</param>
    /// <param name="context">What the action may use.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the colour has been pasted.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default) =>
        ConvertColor.PasteAsync(item, context, ColorNotation.Hsl, cancellationToken);
}
