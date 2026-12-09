using Avalonia.Controls;

namespace ShippingChecklist;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ShippingChecklistViewModel();
    }
}
