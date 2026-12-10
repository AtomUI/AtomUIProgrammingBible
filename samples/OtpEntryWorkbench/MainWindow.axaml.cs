using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;

namespace OtpEntryWorkbench;

public sealed partial class MainWindow : Window
{
    public int CompletionCount { get; private set; }

    public MainWindow()
    {
        InitializeComponent();
        Code.PropertyChanged += (_, change) =>
        {
            if (change.Property == OtpLineEdit.TextProperty)
            {
                Entered.Text = $"Entered: {Code.Text?.Length ?? 0} / {Code.Length}";
            }
        };
    }

    private void OnCompleted(object? sender, OtpLineEditCompletedEventArgs e) =>
        Completion.Text = $"Completed events: {++CompletionCount} / {e.Text}";

    private void Reset(object? sender, RoutedEventArgs e)
    {
        Code.Text = string.Empty;
        CompletionCount = 0;
        Completion.Text = "Completed events: 0";
    }
}
