using Avalonia;

namespace ShippingChecklist;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args) =>
        AppBuilder.Configure<App>()
                  .UsePlatformDetect()
                  .StartWithClassicDesktopLifetime(args);
}
