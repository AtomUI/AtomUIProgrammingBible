using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;

namespace AiAssistedDevelopment;

public sealed partial class MainWindow : Window
{
    private readonly CheckBox[] _checks;

    public MainWindow()
    {
        InitializeComponent();

        _checks = [ContactCheck, QuantityCheck, WaybillCheck];
        foreach (var check in _checks)
        {
            check.IsCheckedChanged += (_, _) => UpdateChecklist();
        }

        ChecklistProgress.Maximum = _checks.Length;
        UpdateChecklist();
    }

    private void OnNextClick(object? sender, RoutedEventArgs e)
    {
        var next = Array.Find(_checks, check => check.IsChecked != true);
        if (next is not null)
        {
            next.IsChecked = true;
        }
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        foreach (var check in _checks)
        {
            check.IsChecked = false;
        }
    }

    private void UpdateChecklist()
    {
        var completed = _checks.Count(check => check.IsChecked == true);
        ChecklistProgress.Value = completed;
        ChecklistStatus.Text = $"已核对 {completed} / {_checks.Length} 项";
        NextButton.IsEnabled = completed < _checks.Length;
        ResetButton.IsEnabled = completed > 0;
    }
}
