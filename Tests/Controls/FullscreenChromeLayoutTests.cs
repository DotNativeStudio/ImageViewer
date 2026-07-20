using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;

namespace ImageViewer.Tests.Controls;

public sealed class FullscreenChromeLayoutTests
{
    [AvaloniaFact]
    public void WhenFullscreenChromeVisibilityChangesThenViewerViewportSizeRemainsStable()
    {
        var availableSize = new Size(900, 680);
        var window = new MainWindow
        {
            Width = availableSize.Width,
            Height = availableSize.Height
        };
        var fullscreenButton = window.FindControl<Button>("FullscreenButton")!;
        var topToolbar = window.FindControl<Border>("TopToolbar")!;
        var statusBar = window.FindControl<Border>("StatusBar")!;
        var viewerHost = window.FindControl<Grid>("ViewerHost")!;

        window.Show();
        try
        {
            fullscreenButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            ArrangeWindow(window, availableSize);
            var viewportWithChrome = viewerHost.Bounds.Size;

            topToolbar.IsVisible = false;
            statusBar.IsVisible = false;
            ArrangeWindow(window, availableSize);
            var viewportWithoutChrome = viewerHost.Bounds.Size;

            Assert.Equal(viewportWithChrome, viewportWithoutChrome);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void WhenFullscreenIsExitedThenViewerGridPlacementIsRestored()
    {
        var window = new MainWindow();
        var fullscreenButton = window.FindControl<Button>("FullscreenButton")!;
        var viewerHost = window.FindControl<Grid>("ViewerHost")!;

        window.Show();
        try
        {
            fullscreenButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            fullscreenButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Assert.Equal((1, 1), (Grid.GetRow(viewerHost), Grid.GetRowSpan(viewerHost)));
        }
        finally
        {
            window.Close();
        }
    }

    private static void ArrangeWindow(Window window, Size availableSize)
    {
        window.Measure(availableSize);
        window.Arrange(new Rect(0, 0, availableSize.Width, availableSize.Height));
    }
}
