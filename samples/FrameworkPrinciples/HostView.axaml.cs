using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FrameworkPrinciples;

public sealed partial class HostView : UserControl
{
    public HostView() => InitializeComponent();

    private void OpenLocal(object? sender, RoutedEventArgs e)
    {
        Details.OpenOn = DrawerScope;
        Details.IsOpen = true;
    }

    private void OpenWindow(object? sender, RoutedEventArgs e)
    {
        Details.OpenOn = TopLevel.GetTopLevel(this);
        Details.IsOpen = true;
    }
}
