using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace FrameworkPrinciples;

public sealed partial class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindow();
                break;
            case ISingleViewApplicationLifetime singleView:
                singleView.MainView = new LabView();
                break;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
