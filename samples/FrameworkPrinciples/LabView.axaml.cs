using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FrameworkPrinciples;

public sealed partial class LabView : UserControl
{
    private readonly BindingView _binding = new();
    private readonly LayoutView _layout = new();
    private readonly HostView _hosts = new();

    public LabView()
    {
        InitializeComponent();
        PageHost.Content = _binding;
    }

    private void ShowBinding(object? sender, RoutedEventArgs e) => PageHost.Content = _binding;
    private void ShowLayout(object? sender, RoutedEventArgs e) => PageHost.Content = _layout;
    private void ShowHosts(object? sender, RoutedEventArgs e) => PageHost.Content = _hosts;
}
