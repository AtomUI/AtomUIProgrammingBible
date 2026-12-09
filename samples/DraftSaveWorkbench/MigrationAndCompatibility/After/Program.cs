using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;

namespace Workbench.Migration;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args is ["--migrate", var oldFile, var newFile])
            {
                DraftStore.Migrate(Path.GetFullPath(oldFile), Path.GetFullPath(newFile));
                Console.WriteLine("已生成版本 2 草稿。");
                return 0;
            }

            if (args.Length != 1)
            {
                Console.Error.WriteLine("用法：Workbench.Migration.After <版本 2 的草稿文件> 或 --migrate <旧文件> <新文件>");
                return 2;
            }

            var path = Path.GetFullPath(args[0]);
            var draft = DraftStore.ReadCurrent(path);
            var appearance = draft.Theme.Appearance == "Dark" ? ThemeAppearance.Dark : ThemeAppearance.Light;
            var density = draft.Theme.Density == "Compact" ? DesignDensity.Compact : DesignDensity.Default;
            var theme = ThemeSelection.Of<AntDesignLanguage>()
                .WithAppearance(appearance)
                .WithDensity(density);
            return AppBuilder.Configure(() =>
            {
                var app = new App();
                app.CreateWindow = () => new DraftWindow(
                    draft.OrderNumber, draft.DraftName,
                    () =>
                    {
                        var actual = app.GetThemeManager()!.CurrentTheme!;
                        return $"{actual.Appearance} / {actual.Variant.Density}";
                    },
                    name => DraftStore.SaveCurrent(path, draft with { DraftName = name }));
                return app;
            })
            .UseAtomUIPlatformDetect()
            .WithAtomUIDefaultOptions()
            .UseAtomUI(builder =>
            {
                builder.UseDesktopControls();
                builder.UseAntDesign(language => language.AddDesktopControls());
                builder.WithInitialTheme(theme);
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
