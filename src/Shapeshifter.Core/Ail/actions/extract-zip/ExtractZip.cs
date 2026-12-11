using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that unpacks a copied .zip file into Shapeshifter's temporary folder
/// and pastes the files inside it, without adding them to the history.
/// </summary>
public sealed class ExtractZipAction : IClipboardAction
{
    /// <summary>
    /// The largest total size, in bytes, that an archive's entries may unpack to (2 GB).
    /// </summary>
    public const long MaxUnpackedBytes = 2_147_483_648;

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "extract-zip";

    /// <summary>
    /// The position of this action among the actions.
    /// </summary>
    public int Order => 76;

    /// <summary>
    /// Gets the title shown for this action.
    /// </summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionExtractZip;
    }

    /// <summary>
    /// Gets the description shown for this action.
    /// </summary>
    /// <param name="item">The item the action would apply to.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionExtractZipDescription;
    }

    /// <summary>
    /// Tells whether the item is a single .zip file this action can unpack.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item is one file that is a .zip archive.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.File && IsZip(item.Snapshot.Files[0]);
    }

    /// <summary>
    /// Unpacks the item's archive into the temporary folder and pastes its top-level entries.
    /// </summary>
    /// <param name="item">The item holding the archive.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the files have been pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        var files = Extract(item.Snapshot.Files[0], context.Paths.TempDirectory);
        if (files.Count == 0)
        {
            return;
        }

        var snapshot = new ClipboardSnapshot { Files = [.. files] };
        await context.WriteAndPasteAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Tells whether a path names an existing, local .zip archive.
    /// </summary>
    /// <param name="path">The path to check.</param>
    /// <returns>True when the path is not a network path, names an existing file ending in .zip, and the file starts with a zip signature.</returns>
    public static bool IsZip(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
        {
            return false;
        }

        if (!path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
        {
            return false;
        }

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var header = new byte[4];
            if (stream.ReadAtLeast(header, 4, throwOnEndOfStream: false) < 4)
            {
                return false;
            }

            return header[0] == 0x50
                && header[1] == 0x4B
                && ((header[2] == 0x03 && header[3] == 0x04) || (header[2] == 0x05 && header[3] == 0x06));
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>
    /// Unpacks an archive into a new folder inside the temporary folder.
    /// </summary>
    /// <param name="zip">The path of the archive.</param>
    /// <param name="temp">The temporary folder to unpack into.</param>
    /// <returns>The full paths of the entries directly in the new folder, ordered by name ignoring case.</returns>
    /// <exception cref="InvalidDataException">The archive cannot be read, holds an entry that would end up outside the folder, or unpacks to more than <see cref="MaxUnpackedBytes"/>.</exception>
    public static IReadOnlyList<string> Extract(string zip, string temp)
    {
        ArgumentNullException.ThrowIfNull(zip);
        ArgumentNullException.ThrowIfNull(temp);

        var name = Path.GetFileName(zip);
        if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^4];
        }

        var hex = RandomNumberGenerator.GetHexString(8, lowercase: true);
        var destination = Path.GetFullPath(Path.Combine(temp, "Extracted files", hex, name));
        var destinationPrefix = destination.EndsWith(Path.DirectorySeparatorChar)
            ? destination
            : destination + Path.DirectorySeparatorChar;

        using var archive = OpenArchive(zip);

        long total = 0;
        foreach (var entry in archive.Entries)
        {
            var target = Path.GetFullPath(Path.Combine(destination, entry.FullName));
            if (!target.StartsWith(destinationPrefix, StringComparison.Ordinal)
                && !string.Equals(target, destination, StringComparison.Ordinal))
            {
                throw new InvalidDataException($"The archive entry '{entry.FullName}' would be written outside the folder.");
            }

            total += entry.Length;
            if (total > MaxUnpackedBytes)
            {
                throw new InvalidDataException("The archive unpacks to more than the allowed size.");
            }
        }

        Directory.CreateDirectory(destination);
        archive.ExtractToDirectory(destination);

        var entries = new List<string>(Directory.EnumerateFileSystemEntries(destination));
        entries.Sort(StringComparer.OrdinalIgnoreCase);
        return entries;
    }

    /// <summary>
    /// Opens an archive for reading, reporting any failure to read it as invalid data.
    /// </summary>
    /// <param name="zip">The path of the archive.</param>
    /// <returns>The opened archive.</returns>
    /// <exception cref="InvalidDataException">The archive cannot be read.</exception>
    private static ZipArchive OpenArchive(string zip)
    {
        try
        {
            return ZipFile.OpenRead(zip);
        }
        catch (IOException exception)
        {
            throw new InvalidDataException("The archive cannot be read.", exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new InvalidDataException("The archive cannot be read.", exception);
        }
    }
}
