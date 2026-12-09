using AtomUI.Desktop.Controls;

namespace Workbench.Consumer;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new DraftViewModel();
    }
}
