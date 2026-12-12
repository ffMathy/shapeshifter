using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

using System.Collections.Concurrent;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that uploads a copied file to Catbox and pastes a public link to it,
/// so a file too large for an e-mail or a chat can be shared by a link.
/// </summary>
public sealed class UploadFileAction : IClipboardAction
{
    /// <summary>The content type every file is uploaded with, so Catbox serves each type itself.</summary>
    public const string MediaType = "application/octet-stream";

    private readonly ConcurrentDictionary<object, string> _links = new();

    /// <summary>The action's unique id.</summary>
    public string Id => "upload-file";

    /// <summary>Where the action appears among the actions of an item.</summary>
    public int Order => 78;

    /// <summary>Gets the title shown for this action, the same as for the other uploads.</summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionUploadText;
    }

    /// <summary>Gets the description shown for this action, naming the service the file is uploaded to.</summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Localizer.Format(Strings.ActionUploadFileDescription, Catbox.Name);
    }

    /// <summary>
    /// Tells whether the item is one local, existing file of 1 byte to Catbox.MaxBytes, which can be uploaded.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns><see langword="true"/> when the item's file can be uploaded.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Kind != ClipboardContentKind.File)
        {
            return false;
        }

        var files = item.Snapshot.Files;
        if (files.Count != 1)
        {
            return false;
        }

        var path = files[0];
        if (string.IsNullOrEmpty(path)
            || path.StartsWith(@"\\", StringComparison.Ordinal)
            || path.StartsWith("//", StringComparison.Ordinal))
        {
            return false;
        }

        if (!File.Exists(path))
        {
            return false;
        }

        var length = new FileInfo(path).Length;
        return length >= 1 && length <= Catbox.MaxBytes;
    }

    /// <summary>
    /// Uploads the item's file to Catbox once, then pastes the link and adds it to the history as its newest item.
    /// </summary>
    /// <param name="item">The item holding the file to upload.</param>
    /// <param name="context">The services the action uses.</param>
    /// <param name="cancellationToken">Cancels the upload and the paste.</param>
    /// <returns>A task that completes when the link has been pasted and added to the history.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        object key = item.Id;
        if (!_links.TryGetValue(key, out var link))
        {
            var path = item.Snapshot.Files[0];
            var data = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
            link = await Catbox.UploadAsync(context.Http, data, Path.GetFileName(path), MediaType, cancellationToken).ConfigureAwait(false);
            _links[key] = link;
            context.Logger.Information("Uploaded a file to {Service}", Catbox.Name);
        }

        var snapshot = new ClipboardSnapshot { Text = link };
        await context.WriteAndPasteAsync(snapshot, cancellationToken).ConfigureAwait(false);
        context.History.Add(snapshot);
    }
}
