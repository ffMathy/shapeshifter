using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System;
using System.Text;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that pastes a copied text with its %-codes turned back into characters.
/// </summary>
public sealed class UrlDecodeAction : IClipboardAction
{
    /// <summary>
    /// The longest text that is looked at; longer texts are never decoded.
    /// </summary>
    public const int MaxLength = 1048576;

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "url-decode";

    /// <summary>
    /// The position of this action among the others.
    /// </summary>
    public int Order => 44;

    /// <summary>
    /// Gets the title shown for this action.
    /// </summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionUrlDecode;
    }

    /// <summary>
    /// Gets the description shown for this action.
    /// </summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionUrlDecodeDescription;
    }

    /// <summary>
    /// Tells whether the item is a text with %-codes that decode to readable UTF-8.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can be offered for the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && TryDecode(item.Snapshot.Text) is not null;
    }

    /// <summary>
    /// Pastes the item's text with its %-codes decoded, without adding it to the history.
    /// </summary>
    /// <param name="item">The item to decode.</param>
    /// <param name="context">The context used to write and paste.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the text was pasted.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var snapshot = new ClipboardSnapshot { Text = TryDecode(item.Snapshot.Text) };
        return context.WriteAndPasteAsync(snapshot, cancellationToken);
    }

    /// <summary>
    /// Decodes the %-codes in a text as UTF-8, leaving every other character as it is.
    /// </summary>
    /// <param name="text">The text to decode.</param>
    /// <returns>The decoded text, or null when there is nothing to decode or the result is not readable.</returns>
    public static string? TryDecode(string? text)
    {
        if (text is null || text.Length > MaxLength)
        {
            return null;
        }

        var builder = new StringBuilder(text.Length);
        var buffer = new byte[text.Length / 3];
        var found = false;
        var i = 0;
        while (i < text.Length)
        {
            if (!IsCode(text, i))
            {
                builder.Append(text[i]);
                i++;
                continue;
            }

            found = true;
            var count = 0;
            while (IsCode(text, i))
            {
                buffer[count] = (byte)((HexValue(text[i + 1]) * 16) + HexValue(text[i + 2]));
                count++;
                i += 3;
            }

            var bytes = new ReadOnlySpan<byte>(buffer, 0, count);
            if (!Utf8.IsValid(bytes))
            {
                return null;
            }

            builder.Append(Encoding.UTF8.GetString(bytes));
        }

        if (!found)
        {
            return null;
        }

        for (var j = 0; j < builder.Length; j++)
        {
            var c = builder[j];
            if (char.IsControl(c) && c != '\t' && c != '\n' && c != '\r')
            {
                return null;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Tells whether a %-code starts at the given index.
    /// </summary>
    private static bool IsCode(string text, int index) =>
        index + 2 < text.Length
        && text[index] == '%'
        && char.IsAsciiHexDigit(text[index + 1])
        && char.IsAsciiHexDigit(text[index + 2]);

    /// <summary>
    /// Gives the value of one hexadecimal digit, in either case.
    /// </summary>
    private static int HexValue(char c) =>
        c <= '9' ? c - '0' : (c | 0x20) - 'a' + 10;
}
