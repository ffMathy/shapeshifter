using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System.Security.Cryptography;
using MetadataExtractor.Formats.Exif;
using SkiaSharp;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// Pastes a photo without the place it was taken and its other metadata, so that sending it on does not reveal where it was taken.
/// </summary>
public sealed class PasteWithoutLocationAction : IClipboardAction
{
    private const long MaxFileBytes = 25L * 1024 * 1024;

    /// <summary>The action's unique id.</summary>
    public string Id => "paste-without-location";

    /// <summary>The action's position among the actions.</summary>
    public int Order => 62;

    /// <summary>Gets the action's title.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteWithoutLocation;
    }

    /// <summary>Gets the action's description.</summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteWithoutLocationDescription;
    }

    /// <summary>Tells whether the item is a JPEG, PNG or WebP image, or a file of one, that holds a position.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can remove a position from the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var image = ReadImage(item);
        return image is not null && HasLocation(image);
    }

    /// <summary>Pastes the item's image, or a new copy of its file, without its metadata; nothing is added to the history.</summary>
    /// <param name="item">The item to paste.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the action.</param>
    /// <returns>A task that completes when the paste was simulated.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        var image = ReadImage(item) ?? throw new InvalidOperationException("The item holds no JPEG, PNG or WebP image.");
        var cleaned = Clean(image);

        if (item.Kind == ClipboardContentKind.Image)
        {
            await context.WriteAndPasteAsync(new ClipboardSnapshot { Image = cleaned }, cancellationToken).ConfigureAwait(false);
            return;
        }

        var folder = Path.Combine(
            context.Paths.TempDirectory,
            "Without location",
            Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(4)));
        System.IO.Directory.CreateDirectory(folder);
        var target = Path.Combine(folder, Path.GetFileName(item.Snapshot.Files[0]));
        await File.WriteAllBytesAsync(target, cleaned, cancellationToken).ConfigureAwait(false);
        await context.WriteAndPasteAsync(new ClipboardSnapshot { Files = [target] }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Tells whether the image holds a GPS position.</summary>
    /// <param name="image">The image's bytes.</param>
    /// <returns>True when a GPS directory gives a position; false otherwise, or when the image cannot be read.</returns>
    public static bool HasLocation(byte[] image)
    {
        ArgumentNullException.ThrowIfNull(image);
        try
        {
            using var stream = new MemoryStream(image, writable: false);
            var directories = global::MetadataExtractor.ImageMetadataReader.ReadMetadata(stream);
            foreach (var directory in directories)
            {
                if (directory is GpsDirectory gps && gps.GetGeoLocation() is not null)
                {
                    return true;
                }
            }

            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>Encodes the image again in its own type, turned the way its EXIF orientation says, without any metadata.</summary>
    /// <param name="image">The bytes of a JPEG, PNG or WebP image.</param>
    /// <returns>The bytes of the image without metadata.</returns>
    public static byte[] Clean(byte[] image)
    {
        ArgumentNullException.ThrowIfNull(image);

        using var data = SKData.CreateCopy(image);
        using var codec = SKCodec.Create(data) ?? throw new InvalidDataException("The bytes are not an image SkiaSharp can decode.");

        var (format, quality) = codec.EncodedFormat switch
        {
            SKEncodedImageFormat.Jpeg => (SKEncodedImageFormat.Jpeg, 95),
            SKEncodedImageFormat.Png => (SKEncodedImageFormat.Png, 100),
            SKEncodedImageFormat.Webp => (SKEncodedImageFormat.Webp, 95),
            _ => throw new InvalidDataException("The image is not a JPEG, PNG or WebP."),
        };

        using var decoded = SKBitmap.Decode(codec) ?? throw new InvalidDataException("The image could not be decoded.");
        using var oriented = Orient(decoded, codec.EncodedOrigin);
        using var encoded = (oriented ?? decoded).Encode(format, quality);
        return encoded.ToArray();
    }

    private static SKBitmap? Orient(SKBitmap source, SKEncodedOrigin origin)
    {
        if (origin == SKEncodedOrigin.TopLeft)
        {
            return null;
        }

        var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var width = swap ? source.Height : source.Width;
        var height = swap ? source.Width : source.Height;
        var result = new SKBitmap(new SKImageInfo(width, height, source.ColorType, source.AlphaType, source.ColorSpace));

        using (var canvas = new SKCanvas(result))
        {
            switch (origin)
            {
                case SKEncodedOrigin.TopRight:
                    canvas.Translate(width, 0);
                    canvas.Scale(-1, 1);
                    break;
                case SKEncodedOrigin.BottomRight:
                    canvas.Translate(width, height);
                    canvas.RotateDegrees(180);
                    break;
                case SKEncodedOrigin.BottomLeft:
                    canvas.Translate(0, height);
                    canvas.Scale(1, -1);
                    break;
                case SKEncodedOrigin.LeftTop:
                    canvas.RotateDegrees(90);
                    canvas.Scale(1, -1);
                    break;
                case SKEncodedOrigin.RightTop:
                    canvas.Translate(width, 0);
                    canvas.RotateDegrees(90);
                    break;
                case SKEncodedOrigin.RightBottom:
                    canvas.Translate(width, height);
                    canvas.RotateDegrees(-90);
                    canvas.Scale(1, -1);
                    break;
                case SKEncodedOrigin.LeftBottom:
                    canvas.Translate(0, height);
                    canvas.RotateDegrees(-90);
                    break;
            }

            canvas.DrawBitmap(source, 0, 0);
        }

        return result;
    }

    private static byte[]? ReadImage(ClipboardItem item)
    {
        byte[]? bytes = null;

        if (item.Kind == ClipboardContentKind.Image)
        {
            bytes = item.Snapshot.Image;
        }
        else if (item.Kind == ClipboardContentKind.File && item.Snapshot.Files.Count == 1)
        {
            var path = item.Snapshot.Files[0];
            if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal))
            {
                return null;
            }

            try
            {
                var info = new FileInfo(path);
                if (!info.Exists || info.Length > MaxFileBytes)
                {
                    return null;
                }

                bytes = File.ReadAllBytes(path);
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        return bytes is not null && IsSupportedImage(bytes) ? bytes : null;
    }

    private static bool IsSupportedImage(byte[] bytes)
    {
        var span = bytes.AsSpan();

        if (span.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return true;
        }

        if (span.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return true;
        }

        return span.Length >= 12
            && span[..4].SequenceEqual("RIFF"u8)
            && span[8..12].SequenceEqual("WEBP"u8);
    }
}
