using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

using System.Text;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that opens a new email to an address copied on its own, through a mailto: link
/// handled by the user's default e-mail app.
/// </summary>
public sealed class WriteEmailAction : IClipboardAction
{
    private const string MailtoPrefix = "mailto:";
    private const int MaxAddressLength = 254;
    private const int MaxLocalPartLength = 64;

    /// <summary>The unique id of this action.</summary>
    public string Id => "write-email";

    /// <summary>The position of this action among the actions offered for an item.</summary>
    public int Order => 210;

    /// <summary>Gets the title shown for this action.</summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionWriteEmail;
    }

    /// <summary>Gets the description shown for this action, naming the address the email is to.</summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var address = ParseAddress(item.Snapshot.Text);
        return address is null
            ? Strings.ActionWriteEmailDescription
            : Localizer.Format(Strings.ActionWriteEmailDescription, address);
    }

    /// <summary>Tells whether the item is text holding one email address on its own.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can be executed on the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && ParseAddress(item.Snapshot.Text) is not null;
    }

    /// <summary>Opens a new email to the item's address with the system's default e-mail app; pastes nothing.</summary>
    /// <param name="item">The item holding the address.</param>
    /// <param name="context">The context giving access to the launcher.</param>
    /// <param name="cancellationToken">A token to cancel the action.</param>
    /// <returns>A task that completes once the link has been handed to the system.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var address = ParseAddress(item.Snapshot.Text);
        if (address is not null)
        {
            context.Launcher.OpenUrl(new Uri(MailtoPrefix + address));
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Gives the email address the text holds on its own, as written, ignoring surrounding white space
    /// and a leading "mailto:" in any letter case; otherwise nothing.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <returns>The address, or null when the text is not one address and nothing else.</returns>
    public static string? ParseAddress(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var candidate = text.Trim();
        if (candidate.StartsWith(MailtoPrefix, StringComparison.OrdinalIgnoreCase))
        {
            candidate = candidate[MailtoPrefix.Length..];
        }

        if (candidate.Length == 0 || candidate.Length > MaxAddressLength)
        {
            return null;
        }

        var at = candidate.IndexOf('@', StringComparison.Ordinal);
        if (at < 0 || candidate.IndexOf('@', at + 1) >= 0)
        {
            return null;
        }

        var local = candidate[..at];
        var domain = candidate[(at + 1)..];
        return IsValidLocalPart(local) && IsValidDomain(domain) ? candidate : null;
    }

    private static bool IsValidLocalPart(string local)
    {
        if (local.Length < 1 || local.Length > MaxLocalPartLength)
        {
            return false;
        }

        if (local[0] == '.' || local[^1] == '.' || local.Contains("..", StringComparison.Ordinal))
        {
            return false;
        }

        foreach (var rune in local.EnumerateRunes())
        {
            if (!IsLetterOrDigit(rune) && !IsLocalSymbol(rune))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsValidDomain(string domain)
    {
        var labels = domain.Split('.');
        if (labels.Length < 2)
        {
            return false;
        }

        foreach (var label in labels)
        {
            if (label.Length == 0)
            {
                return false;
            }

            foreach (var rune in label.EnumerateRunes())
            {
                if (!IsLetterOrDigit(rune) && rune.Value != '-')
                {
                    return false;
                }
            }
        }

        var letters = 0;
        foreach (var rune in labels[^1].EnumerateRunes())
        {
            if (!Rune.IsLetter(rune))
            {
                return false;
            }

            letters++;
        }

        return letters >= 2;
    }

    private static bool IsLetterOrDigit(Rune rune) =>
        Rune.IsLetter(rune) || (rune.Value >= '0' && rune.Value <= '9');

    private static bool IsLocalSymbol(Rune rune) =>
        rune.Value is '.' or '_' or '%' or '+' or '-' or '\'';
}
