// ail-derived-from: PasteWithoutLocation@4d717fbc4ceeebe1
using System;
using System.IO;
using System.Threading.Tasks;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using SkiaSharp;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the PasteWithoutLocation node.</summary>
public sealed class PasteWithoutLocationTests
{
    private static string FixturePath =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "photo-with-location.jpg");

    private static byte[] FixtureBytes() => File.ReadAllBytes(FixturePath);

    private static byte[] MakeSkiaPng()
    {
        using var bitmap = new SKBitmap(10, 10);
        bitmap.Erase(SKColors.CornflowerBlue);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static bool IsJpeg(byte[] bytes) =>
        bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;

    private static bool IsEightHexDigits(string name)
    {
        if (name.Length != 8)
        {
            return false;
        }

        foreach (var c in name)
        {
            if (!Uri.IsHexDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    [Fact(DisplayName = "example 1: HasLocation(the fixture's bytes) => true")]
    public void Example01HasLocationOfFixtureIsTrue()
    {
        var bytes = FixtureBytes();

        Assert.True(PasteWithoutLocationAction.HasLocation(bytes));
    }

    [Fact(DisplayName = "example 2: HasLocation(a PNG made by SkiaSharp) => false")]
    public void Example02HasLocationOfSkiaPngIsFalse()
    {
        var png = MakeSkiaPng();

        Assert.False(PasteWithoutLocationAction.HasLocation(png));
    }

    [Fact(DisplayName = "example 3: HasLocation([1, 2, 3]) => false")]
    public void Example03HasLocationOfGarbageIsFalse()
    {
        byte[] bytes = [1, 2, 3];

        Assert.False(PasteWithoutLocationAction.HasLocation(bytes));
    }

    [Fact(DisplayName = "example 4: Clean(the fixture's bytes) => a JPEG of 40 × 30 for which HasLocation is false")]
    public void Example04CleanFixtureGivesJpegWithoutLocation()
    {
        var bytes = FixtureBytes();

        var cleaned = PasteWithoutLocationAction.Clean(bytes);

        Assert.True(IsJpeg(cleaned));
        using var bitmap = SKBitmap.Decode(cleaned);
        Assert.NotNull(bitmap);
        Assert.Equal(40, bitmap.Width);
        Assert.Equal(30, bitmap.Height);
        Assert.False(PasteWithoutLocationAction.HasLocation(cleaned));
    }

    [Fact(DisplayName = "example 5: CanExecute(an Image item of the fixture's bytes) => true")]
    public void Example05CanExecuteImageItemOfFixture()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = FixtureBytes() });
        var action = new PasteWithoutLocationAction();

        Assert.True(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 6: CanExecute(files [a copy of the fixture]) => true")]
    public void Example06CanExecuteFileCopyOfFixture()
    {
        var dir = Directory.CreateTempSubdirectory("pwl-test-");
        try
        {
            var path = Path.Combine(dir.FullName, "photo.jpg");
            File.Copy(FixturePath, path);
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
            var action = new PasteWithoutLocationAction();

            Assert.True(action.CanExecute(item));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact(DisplayName = "example 7: CanExecute(files [a PNG file without metadata]) => false")]
    public void Example07CannotExecutePngFileWithoutMetadata()
    {
        var dir = Directory.CreateTempSubdirectory("pwl-test-");
        try
        {
            var path = Path.Combine(dir.FullName, "plain.png");
            File.WriteAllBytes(path, MakeSkiaPng());
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [path] });
            var action = new PasteWithoutLocationAction();

            Assert.False(action.CanExecute(item));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact(DisplayName = "example 8: CanExecute(text \"hello\") => false")]
    public void Example08CannotExecuteText()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "hello" });
        var action = new PasteWithoutLocationAction();

        Assert.False(action.CanExecute(item));
    }

    [Fact(DisplayName = "example 9: ExecuteAsync(an Image item of the fixture's bytes) => pastes { Image: a JPEG without a position }; the history is unchanged")]
    public async Task Example09ExecuteImageItemPastesCleanJpeg()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = FixtureBytes() });
        var action = new PasteWithoutLocationAction();
        var countBefore = harness.History.Items.Count;
        var newestBefore = harness.History.Items[0].Id;

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        var written = Assert.Single(harness.Backend.Writes);
        Assert.NotNull(written.Image);
        Assert.True(IsJpeg(written.Image));
        Assert.False(PasteWithoutLocationAction.HasLocation(written.Image));
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(countBefore, harness.History.Items.Count);
        Assert.Equal(newestBefore, harness.History.Items[0].Id);
    }

    [Fact(DisplayName = "example 10: ExecuteAsync(files [\"…/holiday.jpg\", a copy of the fixture]) => pastes { Files: [\"<temp>/Without location/<8 hex>/holiday.jpg\"] }, a JPEG without a position; the original file is unchanged")]
    public async Task Example10ExecuteFileItemPastesCleanCopy()
    {
        var dir = Directory.CreateTempSubdirectory("pwl-test-");
        try
        {
            var original = Path.Combine(dir.FullName, "holiday.jpg");
            File.Copy(FixturePath, original);
            var originalBytes = File.ReadAllBytes(original);
            using var harness = new ActionTestHarness();
            var item = harness.AddToHistory(new ClipboardSnapshot { Files = [original] });
            var action = new PasteWithoutLocationAction();
            var countBefore = harness.History.Items.Count;

            await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

            var written = Assert.Single(harness.Backend.Writes);
            var pasted = Assert.Single(written.Files);
            Assert.Equal("holiday.jpg", Path.GetFileName(pasted));
            var randomDir = Path.GetDirectoryName(Path.GetFullPath(pasted));
            Assert.NotNull(randomDir);
            Assert.True(IsEightHexDigits(Path.GetFileName(randomDir)));
            var withoutLocationDir = Path.GetDirectoryName(randomDir);
            Assert.NotNull(withoutLocationDir);
            Assert.Equal("Without location", Path.GetFileName(withoutLocationDir));
            var tempRoot = Path.GetDirectoryName(withoutLocationDir);
            Assert.NotNull(tempRoot);
            Assert.Equal(
                Path.TrimEndingDirectorySeparator(Path.GetFullPath(harness.Context.Paths.TempDirectory)),
                Path.TrimEndingDirectorySeparator(tempRoot));

            Assert.True(File.Exists(pasted));
            var pastedBytes = File.ReadAllBytes(pasted);
            Assert.True(IsJpeg(pastedBytes));
            Assert.False(PasteWithoutLocationAction.HasLocation(pastedBytes));

            Assert.Equal(originalBytes, File.ReadAllBytes(original));
            Assert.Equal(1, harness.Paste.Calls);
            Assert.Equal(countBefore, harness.History.Items.Count);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}
