using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUIQuickStart;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnVerifyClick(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "已收到 AtomUI 按钮的点击事件。";
    }
}
