using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;

namespace AtomUIQuickStart;

public partial class MainWindow : Window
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

    private void UpdateChecklist()
    {
        var completed = _checks.Count(check => check.IsChecked == true);
        ChecklistProgress.Value = completed;
        ChecklistStatus.Text = $"已核对 {completed} / {_checks.Length} 项";
        ResetButton.IsEnabled = completed > 0;
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        foreach (var check in _checks)
        {
            check.IsChecked = false;
        }
    }
}
