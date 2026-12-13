using Avalonia.Controls;
using Shapeshifter.Core.Localization;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Shapeshifter.Desktop.Services;
using Shapeshifter.Desktop.ViewModels;

namespace Shapeshifter.Desktop.Views;

public partial class SettingsWindow : Window
{
    private IDisposable? copiedTimer;

    public SettingsWindow()
    {
        InitializeComponent();
        if (Localizer.IsRightToLeft)
        {
            FlowDirection = Avalonia.Media.FlowDirection.RightToLeft;
        }

        NativeMaterial.PrepareBackdrop(this);
        FitToScreen();
        Opened += (_, _) => KeepOnScreen();
    }

    /// <summary>Room left for the title bar and borders, which the window's own height does not count.</summary>
    private const double FrameAllowance = 48;

    /// <summary>
    /// Caps the height at the screen's free area (without its panels and docks), so on a low screen the content
    /// scrolls instead of the bottom row of buttons falling off the screen.
    /// </summary>
    private void FitToScreen()
    {
        if ((Screens.ScreenFromWindow(this) ?? Screens.Primary) is { } screen)
        {
            MaxHeight = Math.Max(200, (screen.WorkingArea.Height / screen.Scaling) - FrameAllowance);
        }
    }

    /// <summary>Moves the window up when centring it on the whole screen put its bottom under a panel.</summary>
    private void KeepOnScreen()
    {
        FitToScreen();
        if ((Screens.ScreenFromWindow(this) ?? Screens.Primary) is not { } screen)
        {
            return;
        }

        var area = screen.WorkingArea;
        var height = (int)Math.Ceiling(((FrameSize?.Height ?? (Bounds.Height + FrameAllowance))) * screen.Scaling);
        var bottom = Position.Y + height;
        if (bottom > area.Bottom)
        {
            Position = new Avalonia.PixelPoint(Position.X, Math.Max(area.Y, area.Bottom - height));
        }
    }

    /// <summary>Copies the version, operating system and architecture, ready to paste into a bug report.</summary>
    private async void OnCopyVersion(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel viewModel || Clipboard is not { } clipboard)
        {
            return;
        }

        try
        {
            await clipboard.SetTextAsync(viewModel.EnvironmentDescription).ConfigureAwait(true);
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            Serilog.Log.Warning(exception, "Could not copy the version");
            return;
        }

        CopyVersionLink.Content = Strings.SettingsCopied;
        copiedTimer?.Dispose();
        copiedTimer = DispatcherTimer.RunOnce(() => CopyVersionLink.Content = Strings.SettingsCopyVersion, TimeSpan.FromSeconds(2));
    }
}
