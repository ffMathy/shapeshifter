// ail-derived-from: PasteSmallerImage@6124e28672af16d1
using System.Globalization;
using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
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
        using var data = bitmap.Encode(format, 90);
        return data.ToArray();
    }

    private static (SKEncodedImageFormat Format, int Width, int Height) ReadHeader(byte[] bytes)
    {
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        Assert.NotNull(codec);
        return (codec.EncodedFormat, codec.Info.Width, codec.Info.Height);
    }

    /// <summary>NewSize(3840, 2160) gives 1920 × 1080.</summary>
    [Fact(DisplayName = "example 1: NewSize(3840, 2160) => { 1920, 1080 }")]
    public void Example1NewSizeLandscape()
    {
        var size = PasteSmallerImageAction.NewSize(3840, 2160);
        Assert.Equal(1920, size.Width);
        Assert.Equal(1080, size.Height);
    }

    /// <summary>NewSize(1000, 4000) gives 480 × 1920.</summary>
    [Fact(DisplayName = "example 2: NewSize(1000, 4000) => { 480, 1920 }")]
    public void Example2NewSizePortrait()
    {
        var size = PasteSmallerImageAction.NewSize(1000, 4000);
        Assert.Equal(480, size.Width);
        Assert.Equal(1920, size.Height);
    }

    /// <summary>NewSize(2000, 3) gives 1920 × 3.</summary>
    [Fact(DisplayName = "example 3: NewSize(2000, 3) => { 1920, 3 }")]
    public void Example3NewSizeRoundsHalfUp()
    {
        var size = PasteSmallerImageAction.NewSize(2000, 3);
        Assert.Equal(1920, size.Width);
        Assert.Equal(3, size.Height);
    }

    /// <summary>NewSize(5000, 1) gives 1920 × 1; never below 1.</summary>
    [Fact(DisplayName = "example 4: NewSize(5000, 1) => { 1920, 1 }; never below 1")]
    public void Example4NewSizeNeverBelowOne()
    {
        var size = PasteSmallerImageAction.NewSize(5000, 1);
        Assert.Equal(1920, size.Width);
        Assert.Equal(1, size.Height);
    }

    /// <summary>Measure reads a PNG's size from its header.</summary>
    [Fact(DisplayName = "example 5: Measure(a PNG of 2560 × 1440) => { 2560, 1440 }")]
    public void Example5MeasurePng()
    {
        var image = MakeImage(2560, 1440, SKEncodedImageFormat.Png);
        var size = PasteSmallerImageAction.Measure(image);
        Assert.True(size is { Width: 2560, Height: 1440 }, $"Measured {size}");
    }

    /// <summary>Measure gives nothing for bytes SkiaSharp cannot read.</summary>
    [Fact(DisplayName = "example 6: Measure([1, 2, 3]) => nothing")]
    public void Example6MeasureUnreadable()
    {
        var size = PasteSmallerImageAction.Measure(UnreadableBytes);
        Assert.True(size is null, $"Measured {size}");
    }

    /// <summary>A large PNG is offered and described with its new size.</summary>
    [Fact(DisplayName = "example 7: CanExecute(a PNG image of 2560 × 1440) => true;  GetDescription => \"Pastes this image scaled down to 1920 × 1080 pixels.\"")]
    public void Example7CanExecuteLargePngAndDescription()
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

    /// <summary>An image not larger than MaxSide is not offered.</summary>
    [Fact(DisplayName = "example 8: CanExecute(a PNG image of 1920 × 1200) => false; not larger than MaxSide")]
    public void Example8CanExecuteNotLarger()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = MakeImage(1920, 1200, SKEncodedImageFormat.Png) });
        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Image bytes SkiaSharp cannot read are not offered.</summary>
    [Fact(DisplayName = "example 9: CanExecute(image bytes SkiaSharp cannot read) => false")]
    public void Example9CanExecuteUnreadable()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = UnreadableBytes });
        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Text is not offered.</summary>
    [Fact(DisplayName = "example 10: CanExecute(text \"hello\") => false")]
    public void Example10CanExecuteText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        Assert.False(new PasteSmallerImageAction().CanExecute(item));
    }

    /// <summary>Shrinking a PNG gives a PNG of the new size.</summary>
    [Fact(DisplayName = "example 11: Shrink(a PNG of 2560 × 1440) => a PNG of 1920 × 1080")]
    public void Example11ShrinkPng()
    {
        var result = PasteSmallerImageAction.Shrink(MakeImage(2560, 1440, SKEncodedImageFormat.Png));
        var header = ReadHeader(result);
        Assert.Equal(SKEncodedImageFormat.Png, header.Format);
        Assert.Equal(1920, header.Width);
        Assert.Equal(1080, header.Height);
    }

    /// <summary>Shrinking a JPEG gives a JPEG of the new size.</summary>
    [Fact(DisplayName = "example 12: Shrink(a JPEG of 4000 × 3000) => a JPEG of 1920 × 1440")]
    public void Example12ShrinkJpeg()
    {
        var result = PasteSmallerImageAction.Shrink(MakeImage(4000, 3000, SKEncodedImageFormat.Jpeg));
        var header = ReadHeader(result);
        Assert.Equal(SKEncodedImageFormat.Jpeg, header.Format);
        Assert.Equal(1920, header.Width);
        Assert.Equal(1440, header.Height);
    }

    /// <summary>Executing pastes the smaller image and leaves the history unchanged.</summary>
    [Fact(DisplayName = "example 13: ExecuteAsync(a PNG image of 2560 × 1440) => pastes { Image: a PNG of 1920 × 1080 }; the history is unchanged")]
    public async Task Example13ExecutePastesSmallerImage()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = MakeImage(2560, 1440, SKEncodedImageFormat.Png) });
        var historyBefore = harness.History.Items.Count;

        await new PasteSmallerImageAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        var written = harness.Backend.Writes[0].Image;
        Assert.NotNull(written);
        var header = ReadHeader(written);
        Assert.Equal(SKEncodedImageFormat.Png, header.Format);
        Assert.Equal(1920, header.Width);
        Assert.Equal(1080, header.Height);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyBefore, harness.History.Items.Count);
    }
}
