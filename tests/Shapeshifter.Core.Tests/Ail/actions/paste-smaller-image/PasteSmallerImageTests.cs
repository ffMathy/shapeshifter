// ail-derived-from: PasteSmallerImage@7a257332b344f611
using System.Globalization;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using SkiaSharp;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteSmallerImage node's examples.</summary>
public sealed class PasteSmallerImageTests
{
    private static readonly byte[] UnreadableBytes = [1, 2, 3];

    private static byte[] MakeImage(int width, int height, SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.CornflowerBlue);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 90);
        return data.ToArray();
    }

    private static (SKEncodedImageFormat Format, int Width, int Height) ReadImage(byte[]? bytes)
    {
        Assert.NotNull(bytes);
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        Assert.NotNull(codec);
        return (codec.EncodedFormat, codec.Info.Width, codec.Info.Height);
    }

    /// <summary>Example 1.</summary>
    [Fact(DisplayName = "example 1: NewSize(3840, 2160) => { 1920, 1080 }")]
    public void Example01NewSizeLandscape()
    {
        var size = PasteSmallerImageAction.NewSize(3840, 2160);
        Assert.Equal(1920, size.Width);
        Assert.Equal(1080, size.Height);
    }

    /// <summary>Example 2.</summary>
    [Fact(DisplayName = "example 2: NewSize(1000, 4000) => { 480, 1920 }")]
    public void Example02NewSizePortrait()
    {
        var size = PasteSmallerImageAction.NewSize(1000, 4000);
        Assert.Equal(480, size.Width);
        Assert.Equal(1920, size.Height);
    }

    /// <summary>Example 3.</summary>
    [Fact(DisplayName = "example 3: NewSize(2000, 3) => { 1920, 3 }")]
    public void Example03NewSizeThin()
    {
        var size = PasteSmallerImageAction.NewSize(2000, 3);
        Assert.Equal(1920, size.Width);
        Assert.Equal(3, size.Height);
    }

    /// <summary>Example 4.</summary>
    [Fact(DisplayName = "example 4: NewSize(5000, 1) => { 1920, 1 }; never below 1")]
    public void Example04NewSizeNeverBelowOne()
    {
        var size = PasteSmallerImageAction.NewSize(5000, 1);
        Assert.Equal(1920, size.Width);
        Assert.Equal(1, size.Height);
    }

    /// <summary>Example 5.</summary>
    [Fact(DisplayName = "example 5: Measure(a PNG of 2560 × 1440) => { 2560, 1440 }")]
    public void Example05MeasurePng()
    {
        var png = MakeImage(2560, 1440, SKEncodedImageFormat.Png);

        var size = PasteSmallerImageAction.Measure(png);

        Assert.NotNull(size);
        Assert.Equal(2560, size?.Width);
        Assert.Equal(1440, size?.Height);
    }

    /// <summary>Example 6.</summary>
    [Fact(DisplayName = "example 6: Measure([1, 2, 3]) => nothing")]
    public void Example06MeasureUnreadable()
    {
        var size = PasteSmallerImageAction.Measure(UnreadableBytes);

        Assert.Null(size);
    }

    /// <summary>Example 7.</summary>
    [Fact(DisplayName = "example 7: CanExecute(a PNG image of 2560 × 1440) => true;  GetDescription => \"Pastes this image scaled down to 1920 × 1080 pixels.\"")]
    public void Example07CanExecuteLargePngAndDescription()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Image = MakeImage(2560, 1440, SKEncodedImageFormat.Png) });
            var action = new PasteSmallerImageAction();

            Assert.True(action.CanExecute(item));
            Assert.Equal("Pastes this image scaled down to 1920 × 1080 pixels.", action.GetDescription(item));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    /// <summary>Example 8.</summary>
    [Fact(DisplayName = "example 8: CanExecute(a PNG image of 1920 × 1200) => false; not larger than MaxSide")]
    public void Example08CanExecuteNotLargerThanMaxSide()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = MakeImage(1920, 1200, SKEncodedImageFormat.Png) });

        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Example 9.</summary>
    [Fact(DisplayName = "example 9: CanExecute(image bytes SkiaSharp cannot read) => false")]
    public void Example09CanExecuteUnreadableImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = UnreadableBytes });

        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Example 10.</summary>
    [Fact(DisplayName = "example 10: CanExecute(text \"hello\") => false")]
    public void Example10CanExecuteText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });

        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Example 11.</summary>
    [Fact(DisplayName = "example 11: Shrink(a PNG of 2560 × 1440) => a PNG of 1920 × 1080")]
    public void Example11ShrinkPng()
    {
        var result = PasteSmallerImageAction.Shrink(MakeImage(2560, 1440, SKEncodedImageFormat.Png));

        var (format, width, height) = ReadImage(result);
        Assert.Equal(SKEncodedImageFormat.Png, format);
        Assert.Equal(1920, width);
        Assert.Equal(1080, height);
    }

    /// <summary>Example 12.</summary>
    [Fact(DisplayName = "example 12: Shrink(a JPEG of 4000 × 3000) => a JPEG of 1920 × 1440")]
    public void Example12ShrinkJpeg()
    {
        var result = PasteSmallerImageAction.Shrink(MakeImage(4000, 3000, SKEncodedImageFormat.Jpeg));

        var (format, width, height) = ReadImage(result);
        Assert.Equal(SKEncodedImageFormat.Jpeg, format);
        Assert.Equal(1920, width);
        Assert.Equal(1440, height);
    }

    /// <summary>Example 13.</summary>
    [Fact(DisplayName = "example 13: ExecuteAsync(a PNG image of 2560 × 1440) => pastes { Image: a PNG of 1920 × 1080 }; the history is unchanged")]
    public async Task Example13ExecuteAsyncPastesSmallerPng()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = MakeImage(2560, 1440, SKEncodedImageFormat.Png) });
        var historyCountBefore = harness.History.Items.Count;

        await new PasteSmallerImageAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        var (format, width, height) = ReadImage(written.Image);
        Assert.Equal(SKEncodedImageFormat.Png, format);
        Assert.Equal(1920, width);
        Assert.Equal(1080, height);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
