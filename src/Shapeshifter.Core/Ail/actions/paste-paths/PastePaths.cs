using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that pastes the full paths of copied files as text, one per line, without quotes.
/// </summary>
public sealed class PastePathsAction : IClipboardAction
{
    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "paste-paths";

    /// <summary>
    /// Where this action is placed among the other actions.
    /// </summary>
    public int Order => 70;

    /// <summary>
    /// Gets the title shown for this action: singular for one file, plural for several.
    /// </summary>
    /// <param name="item">The item the action would be used on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.File ? Strings.ActionPastePath : Strings.ActionPastePaths;
    }

    /// <summary>
    /// Gets the description shown for this action: singular for one file, plural for several.
    /// </summary>
    /// <param name="item">The item the action would be used on.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.File
            ? Strings.ActionPastePathDescription
            : Strings.ActionPastePathsDescription;
    }

    /// <summary>
    /// Tells whether this action applies to the item: it does for one or several files.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item holds one or several files.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind is ClipboardContentKind.File or ClipboardContentKind.FileCollection;
    }

    /// <summary>
    /// Pastes the item's file paths as text; nothing is added to the history.
    /// </summary>
    /// <param name="item">The item whose file paths are pasted.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the paths have been pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var snapshot = new ClipboardSnapshot { Text = Join(item.Snapshot.Files) };
        await context.WriteAndPasteAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Joins the paths as they were copied, in their order, by the system's line ending, with none after the last.
    /// </summary>
    /// <param name="paths">The paths to join.</param>
    /// <returns>The paths, one per line.</returns>
    public static string Join(IReadOnlyList<string> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        return string.Join(Environment.NewLine, paths);
    }
}
