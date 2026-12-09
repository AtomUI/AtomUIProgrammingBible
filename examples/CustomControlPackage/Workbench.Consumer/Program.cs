using System;
using AtomUI;
using Avalonia;

namespace Workbench.Consumer;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        AppBuilder.Configure<App>()
                  .UseAtomUIPlatformDetect()
                  .WithAtomUIDefaultOptions()
                  .UseAtomUI(App.ConfigureAtomUI)
                  .StartWithClassicDesktopLifetime(args);
    }
}
