// ail-derived-from: PasteWithoutLocation@1447a8b7f1c69754
using System.Text.RegularExpressions;
using Shapeshifter.Core.Ail;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using SkiaSharp;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Checks derived from the examples of the PasteWithoutLocation node.</summary>
public sealed class PasteWithoutLocationTests
{
    private static string FixturePath =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "photo-with-location.jpg");

    private static byte[] FixtureBytes() => File.ReadAllBytes(FixturePath);

    private static byte[] MakePngWithSkia()
    {
        using var bitmap = new SKBitmap(4, 4);
        bitmap.Erase(SKColors.CornflowerBlue);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static (SKEncodedImageFormat Format, int Width, int Height) Describe(byte[] bytes)
    {
        using var codec = SKCodec.Create(new SKMemoryStream(bytes));
        Assert.NotNull(codec);
        return (codec.EncodedFormat, codec.Info.Width, codec.Info.Height);
    }

    private static string Normalize(string path) =>
        Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    [Fact(DisplayName = "example 1: HasLocation(the fixture's bytes) => true")]
    public void Example01()
    {
        Assert.True(PasteWithoutLocationAction.HasLocation(FixtureBytes()));
    }

    [Fact(DisplayName = "example 2: HasLocation(a PNG made by SkiaSharp) => false")]
    public void Example02()
    {
        Assert.False(PasteWithoutLocationAction.HasLocation(MakePngWithSkia()));
    }

    [Fact(DisplayName = "example 3: HasLocation([1, 2, 3]) => false")]
    public void Example03()
    {
        Assert.False(PasteWithoutLocationAction.HasLocation([1, 2, 3]));
    }

    [Fact(DisplayName = "example 4: Clean(the fixture's bytes) => a JPEG of 40 × 30 for which HasLocation is false")]
    public void Example04()
    {
        var cleaned = PasteWithoutLocationAction.Clean(FixtureBytes());

        var (format, width, height) = Describe(cleaned);
        Assert.Equal(SKEncodedImageFormat.Jpeg, format);
        Assert.Equal(40, width);
        Assert.Equal(30, height);
        Assert.False(PasteWithoutLocationAction.HasLocation(cleaned));
    }

    [Fact(DisplayName = "example 5: CanExecute(an Image item of the fixture's bytes) => true")]
    public void Example05()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = FixtureBytes() });

        Assert.True(new PasteWithoutLocationAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 6: CanExecute(files [a copy of the fixture]) => true")]
    public void Example06()
    {
        var dir = Directory.CreateTempSubdirectory("ail-pwl-");
        try
        {
            var copy = Path.Combine(dir.FullName, "photo.jpg");
            File.Copy(FixturePath, copy);
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [copy] });

            Assert.True(new PasteWithoutLocationAction().CanExecute(item));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact(DisplayName = "example 7: CanExecute(files [a PNG file without metadata]) => false")]
    public void Example07()
    {
        var dir = Directory.CreateTempSubdirectory("ail-pwl-");
        try
        {
            var png = Path.Combine(dir.FullName, "plain.png");
            File.WriteAllBytes(png, MakePngWithSkia());
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [png] });

            Assert.False(new PasteWithoutLocationAction().CanExecute(item));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact(DisplayName = "example 8: CanExecute(text \"hello\") => false")]
    public void Example08()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });

        Assert.False(new PasteWithoutLocationAction().CanExecute(item));
    }

    [Fact(DisplayName = "example 9: ExecuteAsync(an Image item of the fixture's bytes) => pastes { Image: a JPEG without a position }; the history is unchanged")]
    public async Task Example09()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = FixtureBytes() });
        var historyBefore = harness.History.Items.Select(i => i.Id).ToList();

        await new PasteWithoutLocationAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.Equal(1, harness.Paste.Calls);
        var image = written.Image;
        Assert.NotNull(image);
        Assert.Equal(SKEncodedImageFormat.Jpeg, Describe(image).Format);
        Assert.False(PasteWithoutLocationAction.HasLocation(image));
        Assert.Equal(historyBefore, harness.History.Items.Select(i => i.Id).ToList());
    }

    [Fact(DisplayName = "example 10: ExecuteAsync(files [\"…/holiday.jpg\", a copy of the fixture]) => pastes { Files: [\"<temp>/Without location/<8 hex>/holiday.jpg\"] }, a JPEG without a position; the original file is unchanged")]
    public async Task Example10()
    {
        var dir = Directory.CreateTempSubdirectory("ail-pwl-");
        try
        {
            var original = Path.Combine(dir.FullName, "holiday.jpg");
            File.Copy(FixturePath, original);
            var originalBytes = File.ReadAllBytes(original);
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [original] });

            await new PasteWithoutLocationAction().ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

            var written = Assert.Single(harness.Backend.Writes);
            Assert.Equal(1, harness.Paste.Calls);
            var pasted = Assert.Single(written.Files);
            Assert.Equal("holiday.jpg", Path.GetFileName(pasted));
            var randomDir = Path.GetDirectoryName(Path.GetFullPath(pasted));
            Assert.NotNull(randomDir);
            Assert.Matches(new Regex("^[0-9a-fA-F]{8}$"), Path.GetFileName(randomDir));
            var parent = Path.GetDirectoryName(randomDir);
            Assert.NotNull(parent);
            Assert.Equal(
                Normalize(Path.Combine(harness.Paths.TempDirectory, "Without location")),
                Normalize(parent));

            var pastedBytes = File.ReadAllBytes(pasted);
            Assert.Equal(SKEncodedImageFormat.Jpeg, Describe(pastedBytes).Format);
            Assert.False(PasteWithoutLocationAction.HasLocation(pastedBytes));

            Assert.Equal(originalBytes, File.ReadAllBytes(original));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}
