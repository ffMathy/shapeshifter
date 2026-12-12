// ail-derived-from: OpenQrLink@3144c94dd651107e
using System.Globalization;
using System.Runtime.InteropServices;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the OpenQrLink node: the examples of its spec.</summary>
public sealed class OpenQrLinkTests
{
    /// <summary>
    /// A PNG of a white 1200 × 800 SkiaSharp bitmap with a 300 × 300 QR code (margin 2) of
    /// <paramref name="content"/> drawn at (450, 250), as the spec describes.
    /// </summary>
    private static byte[] QrImage(string content)
    {
        var writer = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new EncodingOptions { Width = 300, Height = 300, Margin = 2 },
        };
        var pixelData = writer.Write(content);

        using var qr = new SKBitmap(new SKImageInfo(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
        Marshal.Copy(pixelData.Pixels, 0, qr.GetPixels(), pixelData.Pixels.Length);

        using var bitmap = new SKBitmap(1200, 800);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(qr, 450, 250);
            canvas.Flush();
        }

        return EncodePng(bitmap);
    }

    /// <summary>A PNG of a white bitmap of the given size.</summary>
    private static byte[] WhiteImage(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            canvas.Flush();
        }

        return EncodePng(bitmap);
    }

    private static byte[] EncodePng(SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    [Fact(DisplayName = "example 1: FindLink(a PNG of such an image with the QR code of \"https://example.com/hello?x=1\") => https://example.com/hello?x=1")]
    public void Example01()
    {
        var link = OpenQrLinkAction.FindLink(QrImage("https://example.com/hello?x=1"));

        Assert.NotNull(link);
        Assert.Equal("https://example.com/hello?x=1", link.AbsoluteUri);
    }

    [Fact(DisplayName = "example 2: FindLink(such an image with the QR code of \"http://example.org\") => http://example.org/")]
    public void Example02()
    {
        var link = OpenQrLinkAction.FindLink(QrImage("http://example.org"));

        Assert.NotNull(link);
        Assert.Equal("http://example.org/", link.AbsoluteUri);
    }

    [Fact(DisplayName = "example 3: FindLink(such an image with the QR code of \"WIFI:S:home;T:WPA;P:secret;;\") => nothing; not a link")]
    public void Example03()
    {
        Assert.Null(OpenQrLinkAction.FindLink(QrImage("WIFI:S:home;T:WPA;P:secret;;")));
    }

    [Fact(DisplayName = "example 4: FindLink(such an image with the QR code of \"see https://example.com\") => nothing; not only a link")]
    public void Example04()
    {
        Assert.Null(OpenQrLinkAction.FindLink(QrImage("see https://example.com")));
    }

    [Fact(DisplayName = "example 5: FindLink(such an image with the QR code of \"ftp://example.com/a\") => nothing; not http or https")]
    public void Example05()
    {
        Assert.Null(OpenQrLinkAction.FindLink(QrImage("ftp://example.com/a")));
    }

    [Fact(DisplayName = "example 6: FindLink(a white PNG of 1200 × 800) => nothing; no QR code")]
    public void Example06()
    {
        Assert.Null(OpenQrLinkAction.FindLink(WhiteImage(1200, 800)));
    }

    [Fact(DisplayName = "example 7: FindLink(a PNG of 5000 × 10) => nothing; longer than MaxSide")]
    public void Example07()
    {
        Assert.Null(OpenQrLinkAction.FindLink(WhiteImage(5000, 10)));
    }

    [Fact(DisplayName = "example 8: FindLink([1, 2, 3]) => nothing")]
    public void Example08()
    {
        Assert.Null(OpenQrLinkAction.FindLink([1, 2, 3]));
    }

    [Fact(DisplayName = "example 9: Shorten(\"https://example.com/a\") => \"https://example.com/a\"")]
    public void Example09()
    {
        Assert.Equal("https://example.com/a", OpenQrLinkAction.Shorten(new Uri("https://example.com/a")));
    }

    [Fact(DisplayName = "example 10: Shorten(\"https://example.com/\" followed by 60 a's) => its first 59 characters, then \"…\"")]
    public void Example10()
    {
        var written = "https://example.com/" + new string('a', 60);

        Assert.Equal(written[..59] + "…", OpenQrLinkAction.Shorten(new Uri(written)));
    }

    [Fact(DisplayName = "example 11: CanExecute(an Image item of such an image with the QR code of \"https://example.com/hello?x=1\") => true;  GetDescription => \"Opens https://example.com/hello?x=1\"")]
    public void Example11()
    {
        var previousUi = CultureInfo.CurrentUICulture;
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Image = QrImage("https://example.com/hello?x=1") });
            var action = new OpenQrLinkAction();

            Assert.True(action.CanExecute(item));
            Assert.Equal("Opens https://example.com/hello?x=1", action.GetDescription(item));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUi;
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact(DisplayName = "example 12: CanExecute(text \"https://example.com\") => false")]
    public void Example12()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "https://example.com" });
        var action = new OpenQrLinkAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 13: ExecuteAsync(that Image item) => opens https://example.com/hello?x=1; nothing is pasted, the clipboard and the history are unchanged")]
    public async Task Example13()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = QrImage("https://example.com/hello?x=1") });
        var action = new OpenQrLinkAction();
        var historyBefore = harness.History.Items.ToArray();
        var writesBefore = harness.Backend.Writes.Count;

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var opened = Assert.Single(harness.Launcher.OpenedUrls);
        Assert.Equal("https://example.com/hello?x=1", opened.AbsoluteUri);
        Assert.Equal(0, harness.Paste.Calls);
        Assert.Equal(writesBefore, harness.Backend.Writes.Count);
        Assert.Equal(historyBefore, harness.History.Items.ToArray());
    }
}
