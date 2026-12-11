using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// Works out whether a copied text names an existing file or folder on this computer, and where.
/// </summary>
public static class FilePath
{
    private const int MaxLength = 1024;
    private const string FileScheme = "file://";

    /// <summary>
    /// Gives the full path of the existing local file or folder the text names, or null when it names none.
    /// </summary>
    /// <param name="text">The copied text, or null.</param>
    /// <returns>The full path as the system writes it, or null.</returns>
    public static string? Resolve(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var candidate = text.Trim();
        if (candidate.Length >= 2
            && (candidate[0] == '"' || candidate[0] == '\'')
            && candidate[^1] == candidate[0])
        {
            candidate = candidate[1..^1];
        }

        if (candidate.Length > MaxLength || candidate.Contains('\n') || candidate.Contains('\r'))
        {
            return null;
        }

        var path = ToLocalPath(candidate);
        if (path is null || !IsAbsoluteLocalPath(path))
        {
            return null;
        }

        if (!File.Exists(path) && !Directory.Exists(path))
        {
            return null;
        }

        return Path.GetFullPath(path);
    }

    private static string? ToLocalPath(string candidate)
    {
        if (candidate.StartsWith(FileScheme, StringComparison.OrdinalIgnoreCase))
        {
            var rest = candidate[FileScheme.Length..];
            if (!rest.StartsWith('/'))
            {
                return null;
            }

            var decoded = Uri.UnescapeDataString(rest);
            if (OperatingSystem.IsWindows()
                && decoded.Length >= 3
                && decoded[0] == '/'
                && char.IsAsciiLetter(decoded[1])
                && decoded[2] == ':')
            {
                decoded = decoded[1..];
            }

            return decoded;
        }

        if (candidate == "~")
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        if (candidate.StartsWith("~/", StringComparison.Ordinal) || candidate.StartsWith("~\\", StringComparison.Ordinal))
        {
            return Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), candidate[2..]);
        }

        return candidate;
    }

    private static bool IsAbsoluteLocalPath(string path)
    {
        if (path.StartsWith("\\\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
        {
            return false;
        }

        if (OperatingSystem.IsWindows())
        {
            return path.Length >= 3
                && char.IsAsciiLetter(path[0])
                && path[1] == ':'
                && (path[2] == '\\' || path[2] == '/');
        }

        return path.StartsWith('/');
    }
}

/// <summary>
/// Puts the file or folder a copied path names on the clipboard, and in the history, ready to paste in a file manager or an e-mail.
/// </summary>
public sealed class CopyFileAtPathAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "copy-file-at-path";

    /// <summary>Where the action is listed among the others.</summary>
    public int Order => 110;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionCopyFileAtPath;
    }

    /// <summary>Gives the action's description.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionCopyFileAtPathDescription;
    }

    /// <summary>Tells whether the item is text naming an existing local file or folder.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can be done on the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && FilePath.Resolve(item.Snapshot.Text) is not null;
    }

    /// <summary>Puts the file or folder the item names on the clipboard and adds it to the history; nothing is pasted.</summary>
    /// <param name="item">The item naming the path.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the action.</param>
    /// <returns>A task that completes when the file is on the clipboard.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var path = FilePath.Resolve(item.Snapshot.Text);
        if (path is null)
        {
            return Task.CompletedTask;
        }

        return context.CopyNewContentAsync(new ClipboardSnapshot { Files = [path] }, cancellationToken);
    }
}

/// <summary>
/// Opens the folder a copied path is in, in the system's file manager, with the file or folder selected.
/// </summary>
public sealed class ShowPathInFileManagerAction : IClipboardAction
{
    /// <summary>The action's unique id.</summary>
    public string Id => "show-path-in-file-manager";

    /// <summary>Where the action is listed among the others.</summary>
    public int Order => 230;

    /// <summary>Gives the action's title.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionShowInFileManager;
    }

    /// <summary>Gives the action's description.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionShowPathInFileManagerDescription;
    }

    /// <summary>Tells whether the item is text naming an existing local file or folder.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can be done on the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && FilePath.Resolve(item.Snapshot.Text) is not null;
    }

    /// <summary>Reveals the file or folder the item names in the file manager; the clipboard and the history are unchanged.</summary>
    /// <param name="item">The item naming the path.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the action.</param>
    /// <returns>A completed task.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var path = FilePath.Resolve(item.Snapshot.Text);
        if (path is not null)
        {
            context.Launcher.RevealInFileManager(path);
        }

        return Task.CompletedTask;
    }
}
