using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// Pastes the picture held in a copied image file instead of the file itself.
/// </summary>
public sealed class PasteFileAsImageAction : IClipboardAction
{
    /// <summary>
    /// The largest file, in bytes, that is read as an image (25 MB).
    /// </summary>
    public const int MaxBytes = 26214400;

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "paste-file-as-image";

    /// <summary>
    /// The position of this action among the other actions.
    /// </summary>
    public int Order => 74;

    /// <summary>
    /// Gives the title shown for this action.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteFileAsImage;
    }

    /// <summary>
    /// Gives the description shown for this action.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteFileAsImageDescription;
    }

    /// <summary>
    /// Tells whether the item is a single file whose contents are an image.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item is one file holding an image.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.File
            && ReadImage(item.Snapshot.Files[0]) is not null;
    }

    /// <summary>
    /// Reads the file again and pastes its picture, without adding it to the history.
    /// </summary>
    /// <param name="item">The file item to paste as an image.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the picture has been pasted.</returns>
    /// <exception cref="InvalidOperationException">The file no longer holds an image.</exception>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        var bytes = ReadImage(item.Snapshot.Files[0])
            ?? throw new InvalidOperationException("The file no longer holds an image.");

        await context.WriteAndPasteAsync(new ClipboardSnapshot { Image = bytes }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a local file's bytes when they start as a PNG, JPEG, GIF, BMP, WebP or TIFF image.
    /// </summary>
    /// <param name="path">The path of the file to read.</param>
    /// <returns>The file's bytes, or null when it is not a local image file of at most <see cref="MaxBytes"/> bytes.</returns>
    public static byte[]? ReadImage(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
        {
            return null;
        }

        if (!File.Exists(path))
        {
            return null;
        }

        if (new FileInfo(path).Length > MaxBytes)
        {
            return null;
        }

        var bytes = File.ReadAllBytes(path);
        return IsImage(bytes) ? bytes : null;
    }

    private static bool IsImage(byte[] bytes)
    {
        ReadOnlySpan<byte> span = bytes;
        return span.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
            || span.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            || span.StartsWith((ReadOnlySpan<byte>)[0x47, 0x49, 0x46, 0x38])
            || span.StartsWith((ReadOnlySpan<byte>)[0x42, 0x4D])
            || (span.Length >= 12
                && span.StartsWith((ReadOnlySpan<byte>)[0x52, 0x49, 0x46, 0x46])
                && span.Slice(8, 4).SequenceEqual((ReadOnlySpan<byte>)[0x57, 0x45, 0x42, 0x50]))
            || span.StartsWith((ReadOnlySpan<byte>)[0x49, 0x49, 0x2A, 0x00])
            || span.StartsWith((ReadOnlySpan<byte>)[0x4D, 0x4D, 0x00, 0x2A]);
    }
}
