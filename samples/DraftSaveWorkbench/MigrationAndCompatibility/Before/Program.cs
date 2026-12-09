using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Algorithms;
using AtomUI.Theme.Configuration;
using Avalonia;

namespace Workbench.Migration;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("用法：Workbench.Migration.Before <版本 1 的草稿文件>");
            return 2;
        }

        try
        {
            var path = Path.GetFullPath(args[0]);
            var draft = DraftStore.ReadLegacy(path);
            var algorithms = draft.Algorithms.Select(Enum.Parse<ThemeAlgorithm>).ToArray();
            var theme = new ThemeConfigBuilder().WithAlgorithms(algorithms).Build();
            return AppBuilder.Configure(() =>
            {
                var app = new App();
                app.CreateWindow = () => new DraftWindow(
                    draft.OrderNumber, draft.DraftName,
                    () =>
                    {
                        var actual = app.GetThemeManager()!.CurrentTheme!;
                        var density = actual.Algorithms.Contains(ThemeAlgorithm.Compact) ? "Compact" : "Default";
                        return $"{actual.Appearance} / {density}";
                    },
                    name => DraftStore.SaveLegacy(path, draft with { DraftName = name }));
                return app;
            })
            .UseAtomUIPlatformDetect()
            .WithAtomUIDefaultOptions()
            .UseAtomUI(builder =>
            {
                builder.UseDesktopControls();
                builder.WithInitialTheme(IThemeManager.DEFAULT_THEME_ID, theme);
            })
            .StartWithClassicDesktopLifetime([]);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
