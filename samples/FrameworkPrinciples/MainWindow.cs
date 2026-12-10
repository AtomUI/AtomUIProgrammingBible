namespace FrameworkPrinciples;

public sealed class MainWindow : AtomUI.Desktop.Controls.Window
{
    public MainWindow()
    {
        Title = "框架原理";
        Width = 760;
        Height = 580;
        MinWidth = 660;
        MinHeight = 490;
        Content = new LabView();
    }
}
