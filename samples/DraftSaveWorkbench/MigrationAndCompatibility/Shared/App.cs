using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace Workbench.Migration;

public sealed partial class App : Application
{
    internal Func<DraftWindow>? CreateWindow { get; set; }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = CreateWindow!();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
