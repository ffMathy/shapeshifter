using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that decodes a copied Base64 text and pastes the text it holds, without adding it to the history.
/// </summary>
public sealed class DecodeBase64Action : IClipboardAction
{
    /// <summary>
    /// The longest text, in characters after trimming and removing line breaks, that is looked at; longer texts are not decoded.
    /// </summary>
    public const int MaxLength = 1048576;

    private const int MinLength = 8;

    /// <summary>
    /// The action's unique id.
    /// </summary>
    public string Id => "decode-base64";

    /// <summary>
    /// The action's position among the actions an item offers.
    /// </summary>
    public int Order => 42;

    /// <summary>
    /// Gives the action's title, as shown in the picker.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionDecodeBase64;
    }

    /// <summary>
    /// Gives the action's description, as shown in the picker.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionDecodeBase64Description;
    }

    /// <summary>
    /// Tells whether the item is a text that decodes from Base64 to readable UTF-8 text.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can be offered for the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && TryDecode(item.Snapshot.Text) is not null;
    }

    /// <summary>
    /// Pastes the decoded text of the item; nothing is added to the history.
    /// </summary>
    /// <param name="item">The item whose Base64 text is decoded.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the decoded text has been pasted.</returns>
    public System.Threading.Tasks.Task ExecuteAsync(
        ClipboardItem item,
        ActionContext context,
        System.Threading.CancellationToken cancellationToken = default)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        System.ArgumentNullException.ThrowIfNull(context);

        var decoded = TryDecode(item.Snapshot.Text)
            ?? throw new System.InvalidOperationException("The item does not hold Base64 text.");

        return context.WriteAndPasteAsync(new ClipboardSnapshot { Text = decoded }, cancellationToken);
    }

    /// <summary>
    /// Decodes a Base64 text, standard or URL-safe, with or without padding, when it holds readable UTF-8 text.
    /// </summary>
    /// <param name="text">The text to decode, or null.</param>
    /// <returns>The decoded text, or null when the text is not Base64 of readable UTF-8 text.</returns>
    public static string? TryDecode(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var cleaned = text.Trim().Replace("\r", string.Empty, System.StringComparison.Ordinal)
            .Replace("\n", string.Empty, System.StringComparison.Ordinal);

        if (cleaned.Length < MinLength || cleaned.Length > MaxLength)
        {
            return null;
        }

        var normalized = new char[cleaned.Length];
        var dataLength = cleaned.Length;
        for (var i = 0; i < cleaned.Length; i++)
        {
            var c = cleaned[i];
            if (c == '=')
            {
                if (dataLength == cleaned.Length)
                {
                    dataLength = i;
                }

                normalized[i] = c;
                continue;
            }

            if (dataLength != cleaned.Length)
            {
                return null;
            }

            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '+' || c == '/')
            {
                normalized[i] = c;
            }
            else if (c == '-')
            {
                normalized[i] = '+';
            }
            else if (c == '_')
            {
                normalized[i] = '/';
            }
            else
            {
                return null;
            }
        }

        if (cleaned.Length - dataLength > 2)
        {
            return null;
        }

        var remainder = dataLength % 4;
        if (remainder == 1)
        {
            return null;
        }

        if (remainder != 0)
        {
            var last = SixBitValue(normalized[dataLength - 1]);
            var unusedMask = remainder == 2 ? 0x0F : 0x03;
            if ((last & unusedMask) != 0)
            {
                return null;
            }
        }

        var body = new string(normalized);
        var padded = body + new string('=', (4 - (body.Length % 4)) % 4);

        var bytes = new byte[padded.Length / 4 * 3];
        if (!System.Convert.TryFromBase64String(padded, bytes, out var written))
        {
            return null;
        }

        var decodedBytes = new System.ReadOnlySpan<byte>(bytes, 0, written);
        if (!System.Text.Unicode.Utf8.IsValid(decodedBytes))
        {
            return null;
        }

        var decoded = System.Text.Encoding.UTF8.GetString(decodedBytes);
        foreach (var c in decoded)
        {
            if (char.IsControl(c) && c != '\t' && c != '\n' && c != '\r')
            {
                return null;
            }
        }

        return decoded;
    }

    private static int SixBitValue(char c)
    {
        if (c >= 'A' && c <= 'Z')
        {
            return c - 'A';
        }

        if (c >= 'a' && c <= 'z')
        {
            return c - 'a' + 26;
        }

        if (c >= '0' && c <= '9')
        {
            return c - '0' + 52;
        }

        return c == '+' ? 62 : 63;
    }
}
