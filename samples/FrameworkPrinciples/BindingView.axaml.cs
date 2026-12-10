using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FrameworkPrinciples;

public sealed partial class BindingView : UserControl
{
    public BindingState State { get; } = new();

    public BindingView()
    {
        InitializeComponent();
        DataContext = State;
    }

    private void BeginDirect(object? sender, RoutedEventArgs e) => State.Begin(useDraft: false);
    private void BeginDraft(object? sender, RoutedEventArgs e) => State.Begin(useDraft: true);
    private void Cancel(object? sender, RoutedEventArgs e) => State.Cancel();
}
