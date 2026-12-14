using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace FlowRoute.Services;

public sealed class ToastService
{
    private static readonly TimeSpan DisplayDuration = TimeSpan.FromSeconds(3);

    public static ToastService Instance { get; } = new();

    private ToastService()
    {
    }

    public void Show(string message) => Show(message, ToastKind.Info);
    public void ShowSuccess(string message) => Show(message, ToastKind.Success);
    public void ShowError(string message) => Show(message, ToastKind.Error);

    public void Show(string message, ToastKind kind)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null) return;
        dispatcher.Invoke(() => ShowInternal(message, kind));
    }

    private static void ShowInternal(string message, ToastKind kind)
    {
        var app = Application.Current;
        if (app is null) return;

        var surfaceColor = (Color)app.FindResource("Color.SurfaceElevated");
        var textColor = (Color)app.FindResource("Color.TextPrimary");
        var accentKey = kind switch
        {
            ToastKind.Success => "Color.Success",
            ToastKind.Error => "Color.Error",
            _ => "Color.Accent"
        };
        var accentColor = (Color)app.FindResource(accentKey);

        var border = new Border
        {
            CornerRadius = new CornerRadius(10),
            Background = new SolidColorBrush(Color.FromArgb(0xF0, surfaceColor.R, surfaceColor.G, surfaceColor.B)),
            BorderBrush = new SolidColorBrush(accentColor),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(16, 10, 16, 10),
            MinWidth = 220,
            MaxWidth = 460,
            Child = new TextBlock
            {
                Text = message,
                Foreground = new SolidColorBrush(textColor),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            }
        };

        var window = new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ShowInTaskbar = false,
            Topmost = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.Manual,
            ResizeMode = ResizeMode.NoResize,
            ShowActivated = false,
            Content = border
        };

        window.Loaded += (_, _) =>
        {
            var screen = SystemParameters.WorkArea;
            window.Left = screen.Right - window.ActualWidth - 24;
            window.Top = screen.Bottom - window.ActualHeight - 24;
        };

        window.Show();

        var timer = new DispatcherTimer { Interval = DisplayDuration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            window.Close();
        };
        timer.Start();
    }

    public enum ToastKind
    {
        Info,
        Success,
        Error
    }
}