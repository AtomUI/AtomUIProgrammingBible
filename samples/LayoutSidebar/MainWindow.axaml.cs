using Avalonia.Controls;
using Avalonia.Interactivity;
using NativeWindow = AtomUI.Desktop.Controls.Window;

namespace LayoutSidebar;

public sealed partial class MainWindow : NativeWindow
{
    public MainWindow()
    {
        InitializeComponent();
        Sidebar.PropertyChanged += (_, change) =>
        {
            if (change.Property == SplitView.IsPaneOpenProperty || change.Property == SplitView.DisplayModeProperty)
            {
                ModeLabel.Text = $"{Sidebar.DisplayMode} · {(Sidebar.IsPaneOpen ? "已打开" : "已关闭")}";
            }
        };
    }

    private void TogglePane(object? sender, RoutedEventArgs e) => Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;

    private void ToggleMode(object? sender, RoutedEventArgs e) =>
        Sidebar.DisplayMode = Sidebar.DisplayMode == SplitViewDisplayMode.Inline
            ? SplitViewDisplayMode.Overlay
            : SplitViewDisplayMode.Inline;
}
