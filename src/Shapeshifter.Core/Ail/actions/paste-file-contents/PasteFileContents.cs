using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that pastes the text inside a copied file instead of the file itself.
/// </summary>
public sealed class PasteFileContentsAction : IClipboardAction
{
    /// <summary>
    /// The largest file, in bytes, whose contents this action reads.
    /// </summary>
    public const int MaxBytes = 1048576;

    private static readonly System.Text.Encoding StrictUtf8 = new System.Text.UTF8Encoding(false, true);
    private static readonly System.Text.Encoding StrictUtf16LittleEndian = new System.Text.UnicodeEncoding(false, false, true);
    private static readonly System.Text.Encoding StrictUtf16BigEndian = new System.Text.UnicodeEncoding(true, false, true);

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "paste-file-contents";

    /// <summary>
    /// Where this action appears among the actions an item offers.
    /// </summary>
    public int Order => 72;

    /// <summary>
    /// Gives the title shown for this action.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteFileContents;
    }

    /// <summary>
    /// Gives the description shown for this action.
    /// </summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteFileContentsDescription;
    }

    /// <summary>
    /// Tells whether the item is one file whose contents can be read as text.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item is one readable text file.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.File && ReadText(item.Snapshot.Files[0]) is not null;
    }

    /// <summary>
    /// Reads the file again and pastes its text, without adding it to the history.
    /// </summary>
    /// <param name="item">The file item whose contents are pasted.</param>
    /// <param name="context">The context used to write and paste.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the text has been pasted.</returns>
    /// <exception cref="System.InvalidOperationException">The file can no longer be read as text.</exception>
    public async System.Threading.Tasks.Task ExecuteAsync(ClipboardItem item, ActionContext context, System.Threading.CancellationToken cancellationToken = default)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        System.ArgumentNullException.ThrowIfNull(context);

        string? text = item.Kind == ClipboardContentKind.File ? ReadText(item.Snapshot.Files[0]) : null;
        if (text is null)
        {
            throw new System.InvalidOperationException();
        }

        await context.WriteAndPasteAsync(new ClipboardSnapshot { Text = text }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a local file of at most <see cref="MaxBytes"/> bytes as UTF-8, or as UTF-16 when it starts with a UTF-16 byte order mark.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>The file's text unchanged, or null when it is not a readable, non-empty text file.</returns>
    public static string? ReadText(string path)
    {
        System.ArgumentNullException.ThrowIfNull(path);

        if (path.StartsWith(@"\\", System.StringComparison.Ordinal) || path.StartsWith("//", System.StringComparison.Ordinal))
        {
            return null;
        }

        byte[] bytes;
        try
        {
            if (!System.IO.File.Exists(path) || new System.IO.FileInfo(path).Length > MaxBytes)
            {
                return null;
            }

            bytes = System.IO.File.ReadAllBytes(path);
        }
        catch (System.IO.IOException)
        {
            return null;
        }
        catch (System.UnauthorizedAccessException)
        {
            return null;
        }

        if (bytes.Length == 0 || bytes.Length > MaxBytes)
        {
            return null;
        }

        string text;
        try
        {
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                text = StrictUtf8.GetString(bytes, 3, bytes.Length - 3);
            }
            else if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                text = StrictUtf16LittleEndian.GetString(bytes, 2, bytes.Length - 2);
            }
            else if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                text = StrictUtf16BigEndian.GetString(bytes, 2, bytes.Length - 2);
            }
            else
            {
                text = StrictUtf8.GetString(bytes);
            }
        }
        catch (System.ArgumentException)
        {
            return null;
        }

        if (text.Length == 0)
        {
            return null;
        }

        foreach (char c in text)
        {
            if (c < '\u0020' && c != '\t' && c != '\n' && c != '\r' && c != '\f')
            {
                return null;
            }
        }

        return text;
    }
}
