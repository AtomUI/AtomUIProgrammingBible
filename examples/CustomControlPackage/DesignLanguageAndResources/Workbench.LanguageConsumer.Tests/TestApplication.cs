using AtomUI;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Workbench.Extensions.Resources;
using Workbench.LanguageConsumer.Tests;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]
[assembly: AvaloniaTestFramework]
[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Workbench.LanguageConsumer.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
                  .UseSkia()
                  .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                  .WithWorkbenchFont()
                  .UseAtomUI(App.ConfigureAtomUI);
}
