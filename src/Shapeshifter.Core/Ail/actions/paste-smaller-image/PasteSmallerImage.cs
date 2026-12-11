using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using SkiaSharp;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// The action that pastes a copied image scaled down so its longest side is at most
/// <see cref="MaxSide"/> pixels, for chats, tickets and forms that limit the size.
/// </summary>
public sealed class PasteSmallerImageAction : IClipboardAction
{
    /// <summary>The longest side, in pixels, of the image this action pastes.</summary>
    public const int MaxSide = 1920;

    /// <summary>The unique id of this action.</summary>
    public string Id => "paste-smaller-image";

    /// <summary>The position of this action among the actions an item offers.</summary>
    public int Order => 60;

    /// <summary>The title shown for this action.</summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionPasteSmallerImage;
    }

    /// <summary>The description shown for this action, giving the size the image will be pasted at.</summary>
    /// <param name="item">The item the action would act on.</param>
    /// <returns>The localized description with the new width and height.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var size = Measure(item.Snapshot.Image)
            ?? throw new ArgumentException("The item does not hold an image that can be read.", nameof(item));
        var newSize = NewSize(size.Width, size.Height);
        return Localizer.Format(Strings.ActionPasteSmallerImageDescription, newSize.Width, newSize.Height);
    }

    /// <summary>Whether this action is offered for the item: an image whose longest side is more than <see cref="MaxSide"/>.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item is an image larger than <see cref="MaxSide"/> on its longest side.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Image
            && Measure(item.Snapshot.Image) is { } size
            && Math.Max(size.Width, size.Height) > MaxSide;
    }

    /// <summary>Pastes the item's image scaled down; nothing is added to the history.</summary>
    /// <param name="item">The item whose image is pasted.</param>
    /// <param name="context">The context the action runs in.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes when the image has been pasted.</returns>
    public async Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        var image = item.Snapshot.Image
            ?? throw new ArgumentException("The item does not hold an image.", nameof(item));
        await context.WriteAndPasteAsync(new ClipboardSnapshot { Image = Shrink(image) }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads an image's size from its header only, without decoding the pixels.</summary>
    /// <param name="image">The encoded image, or null.</param>
    /// <returns>The image's width and height, or null when it cannot be read.</returns>
    public static (int Width, int Height)? Measure(byte[]? image)
    {
        if (image is null || image.Length == 0)
        {
            return null;
        }

        using var data = SKData.CreateCopy(image);
        using var codec = SKCodec.Create(data);
        if (codec is null)
        {
            return null;
        }

        var info = codec.Info;
        return (info.Width, info.Height);
    }

    /// <summary>The size an image is scaled to: its longest side becomes <see cref="MaxSide"/>, the other scaled by the same factor.</summary>
    /// <param name="width">The image's width.</param>
    /// <param name="height">The image's height.</param>
    /// <returns>The new width and height, each at least 1.</returns>
    public static (int Width, int Height) NewSize(int width, int height)
    {
        if (width >= height)
        {
            return (MaxSide, Scale(height, width));
        }

        return (Scale(width, height), MaxSide);
    }

    /// <summary>Decodes an image, turns it the right way up, scales it to <see cref="NewSize"/> and encodes it in its own type.</summary>
    /// <param name="image">The encoded image.</param>
    /// <returns>The scaled image: JPEG at quality 85 for a JPEG, PNG for anything else.</returns>
    public static byte[] Shrink(byte[] image)
    {
        ArgumentNullException.ThrowIfNull(image);

        using var data = SKData.CreateCopy(image);
        using var codec = SKCodec.Create(data)
            ?? throw new ArgumentException("The image cannot be read.", nameof(image));
        var format = codec.EncodedFormat == SKEncodedImageFormat.Jpeg ? SKEncodedImageFormat.Jpeg : SKEncodedImageFormat.Png;
        var origin = codec.EncodedOrigin;

        using var source = SKBitmap.Decode(codec)
            ?? throw new ArgumentException("The image cannot be decoded.", nameof(image));
        using var oriented = Orient(source, origin);

        var size = NewSize(oriented.Width, oriented.Height);
        var info = new SKImageInfo(size.Width, size.Height, oriented.ColorType, oriented.AlphaType);
        using var scaled = oriented.Resize(info, new SKSamplingOptions(SKCubicResampler.Mitchell))
            ?? throw new InvalidOperationException("The image cannot be scaled.");

        using var encoded = scaled.Encode(format, format == SKEncodedImageFormat.Jpeg ? 85 : 100);
        return encoded.ToArray();
    }

    private static int Scale(int side, int longest)
    {
        var scaled = ((2L * side * MaxSide) + longest) / (2L * longest);
        return (int)Math.Max(1L, scaled);
    }

    private static SKBitmap Orient(SKBitmap source, SKEncodedOrigin origin)
    {
        float w = source.Width;
        float h = source.Height;
        var swaps = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var width = swaps ? source.Height : source.Width;
        var height = swaps ? source.Width : source.Height;

        var result = new SKBitmap(new SKImageInfo(width, height, source.ColorType, source.AlphaType));
        using var canvas = new SKCanvas(result);
        canvas.Clear(SKColors.Transparent);

        switch (origin)
        {
            case SKEncodedOrigin.TopRight:
                canvas.Translate(w, 0);
                canvas.Scale(-1, 1);
                break;
            case SKEncodedOrigin.BottomRight:
                canvas.Translate(w, h);
                canvas.Scale(-1, -1);
                break;
            case SKEncodedOrigin.BottomLeft:
                canvas.Translate(0, h);
                canvas.Scale(1, -1);
                break;
            case SKEncodedOrigin.LeftTop:
                canvas.RotateDegrees(90);
                canvas.Scale(1, -1);
                break;
            case SKEncodedOrigin.RightTop:
                canvas.Translate(h, 0);
                canvas.RotateDegrees(90);
                break;
            case SKEncodedOrigin.RightBottom:
                canvas.Translate(h, w);
                canvas.RotateDegrees(-90);
                canvas.Scale(1, -1);
                break;
            case SKEncodedOrigin.LeftBottom:
                canvas.Translate(0, w);
                canvas.RotateDegrees(-90);
                break;
            default:
                break;
        }

        canvas.DrawBitmap(source, 0, 0);
        canvas.Flush();
        return result;
    }
}
