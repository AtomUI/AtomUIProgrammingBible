using AtomUI;
using Avalonia;
using Workbench.Extensions.Resources;

namespace Workbench.LanguageConsumer;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args) =>
        AppBuilder.Configure<App>()
                  .UseAtomUIPlatformDetect()
                  .WithAtomUIDefaultOptions()
                  .WithWorkbenchFont()
                  .UseAtomUI(App.ConfigureAtomUI)
                  .StartWithClassicDesktopLifetime(args);
}
