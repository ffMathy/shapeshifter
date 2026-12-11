using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that opens the web link held by a QR code in a copied image,
/// so the user does not need a phone to follow it.
/// </summary>
public sealed class OpenQrLinkAction : IClipboardAction
{
    /// <summary>The longest side, in pixels, of an image that is searched for a QR code.</summary>
    public const int MaxSide = 4096;

    private const int MaxShownLength = 60;

    private readonly System.Collections.Concurrent.ConcurrentDictionary<object, System.Uri?> links = new();

    /// <summary>The action's stable identifier.</summary>
    public string Id => "open-qr-link";

    /// <summary>The position of the action among the others.</summary>
    public int Order => 205;

    /// <summary>Gives the action's title for the item.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionOpenQrLink;
    }

    /// <summary>Gives the action's description for the item, showing the link it opens.</summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized description naming the link.</returns>
    public string GetDescription(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        var link = LinkOf(item);
        return link is null
            ? string.Empty
            : Localizer.Format(Strings.ActionOpenQrLinkDescription, Shorten(link));
    }

    /// <summary>Tells whether the item is an image whose QR code holds a web link.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the action can open a link for the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Image && LinkOf(item) is not null;
    }

    /// <summary>Opens the item's QR code link in the system's default app; pastes nothing.</summary>
    /// <param name="item">The item whose link is opened.</param>
    /// <param name="context">The context giving the launcher.</param>
    /// <param name="cancellationToken">Not used; opening returns at once.</param>
    /// <returns>A completed task.</returns>
    public System.Threading.Tasks.Task ExecuteAsync(
        ClipboardItem item,
        ActionContext context,
        System.Threading.CancellationToken cancellationToken = default)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        System.ArgumentNullException.ThrowIfNull(context);
        var link = LinkOf(item);
        if (link is not null)
        {
            context.Launcher.OpenUrl(link);
        }

        return System.Threading.Tasks.Task.CompletedTask;
    }

    /// <summary>Searches an image for one QR code holding only an absolute http or https link.</summary>
    /// <param name="image">The encoded image, or null.</param>
    /// <returns>The link, or null when there is none.</returns>
    public static System.Uri? FindLink(byte[]? image)
    {
        if (image is null)
        {
            return null;
        }

        using var data = SKData.CreateCopy(image);
        using var codec = SKCodec.Create(data);
        if (codec is null)
        {
            return null;
        }

        var width = codec.Info.Width;
        var height = codec.Info.Height;
        if (width > MaxSide || height > MaxSide)
        {
            return null;
        }

        using var bitmap = SKBitmap.Decode(codec, codec.Info.WithColorType(SKColorType.Bgra8888));
        if (bitmap is null)
        {
            return null;
        }

        var source = new RGBLuminanceSource(
            bitmap.Bytes,
            bitmap.Width,
            bitmap.Height,
            RGBLuminanceSource.BitmapFormat.BGRA32);
        var binaryBitmap = new BinaryBitmap(new HybridBinarizer(source));
        var hints = new System.Collections.Generic.Dictionary<DecodeHintType, object>
        {
            [DecodeHintType.TRY_HARDER] = true,
        };
        var result = new QRCodeReader().decode(binaryBitmap, hints);
        if (result?.Text is null)
        {
            return null;
        }

        var text = result.Text.Trim();
        foreach (var c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                return null;
            }
        }

        if (!System.Uri.TryCreate(text, System.UriKind.Absolute, out var link))
        {
            return null;
        }

        return link.Scheme == System.Uri.UriSchemeHttp || link.Scheme == System.Uri.UriSchemeHttps
            ? link
            : null;
    }

    /// <summary>Gives the link as written, cut to 59 characters and an ellipsis when longer than 60.</summary>
    /// <param name="link">The link to show.</param>
    /// <returns>The link's text, fitting in 60 characters.</returns>
    public static string Shorten(System.Uri link)
    {
        System.ArgumentNullException.ThrowIfNull(link);
        var text = link.OriginalString;
        return text.Length > MaxShownLength
            ? string.Concat(text.AsSpan(0, MaxShownLength - 1), "…")
            : text;
    }

    private System.Uri? LinkOf(ClipboardItem item) =>
        links.GetOrAdd(item.Id, _ => FindLink(item.Snapshot.Image));
}
