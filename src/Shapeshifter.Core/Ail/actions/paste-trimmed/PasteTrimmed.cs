using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that pastes a text item without the white space at its start and end,
/// so a trailing line break or leading spaces do not break a form field, a password box or a command line.
/// </summary>
public sealed class PasteTrimmedAction : IClipboardAction
{
    /// <summary>The unique id of this action.</summary>
    public string Id => "paste-trimmed";

    /// <summary>The position of this action in the list of offered actions.</summary>
    public int Order => 24;

    /// <summary>Gets the title shown for this action.</summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteTrimmed;
    }

    /// <summary>Gets the description shown for this action.</summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteTrimmedDescription;
    }

    /// <summary>
    /// Tells whether this action is offered for the item: a text item that holds something other than
    /// white space and starts or ends with white space.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns><see langword="true"/> when trimming would change the item's text.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Kind != ClipboardContentKind.Text)
        {
            return false;
        }

        var text = item.Snapshot.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[^1]);
    }

    /// <summary>
    /// Pastes a new snapshot holding only the item's text trimmed at its start and end; nothing is added to the history.
    /// </summary>
    /// <param name="item">The item whose text is pasted trimmed.</param>
    /// <param name="context">The context used to write the clipboard and paste.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the text has been pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var trimmed = (item.Snapshot.Text ?? string.Empty).Trim();
        await context.WriteAndPasteAsync(new ClipboardSnapshot { Text = trimmed }, cancellationToken).ConfigureAwait(false);
    }
}
