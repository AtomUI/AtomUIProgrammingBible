using AtomUI;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Workbench.Extensions.Controls;
using Workbench.Extensions.Resources;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace Workbench.LanguageConsumer.Tests;

public sealed class WorkbenchResourcesTests
{
    [AvaloniaFact]
    public async Task SaveBar_keeps_its_command_across_themes_and_languages()
    {
        var window = new MainWindow();
        try
        {
            window.Show();
            window.UpdateLayout();
            var application = Application.Current!;
            var themes = application.GetThemeManager()!;
            var languages = application.GetLanguageManager()!;
            var localizer = application.GetLocalizer()!;
            var title = window.FindControl<TextBlock>("DraftTitle")!;
            var number = window.FindControl<TextBlock>("OrderNumber")!;
            var icon = window.FindControl<DraftMark>("HeaderIcon")!;
            var bar = window.FindControl<DraftSaveBar>("SaveBar")!;
            var count = window.FindControl<TextBlock>("SaveStatus")!;

            Button Action() => Assert.Single(bar.GetVisualDescendants().OfType<Button>(),
                item => item.Classes.Contains("semantic-action"));
            double Gap() => Assert.IsType<StackPanel>(Action().GetVisualParent()).Spacing;
            Color Primary()
            {
                Assert.True(bar.TryFindResource(SharedTokenKind.ColorPrimary, bar.ActualThemeVariant, out var value));
                return Assert.IsAssignableFrom<ISolidColorBrush>(value).Color;
            }

            Assert.Equal("Order draft", title.Text);
            Assert.Equal("Save", Action().Content);
            Assert.Equal(12d, Gap());
            var basePrimary = Primary();
            Assert.True(icon.Bounds.Width > 0 && icon.Bounds.Height > 0);
            Assert.NotNull(icon.FillBrush);
            Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface(number.FontFamily), out var face));
            Assert.Equal("Inter", string.IsNullOrEmpty(face.TypographicFamilyName)
                ? face.FamilyName
                : face.TypographicFamilyName);
            Assert.NotEqual((ushort)0, face.CharacterToGlyphMap.GetGlyph('O'));

            var harbor = await themes.ApplyAsync(App.HarborDefault);
            Assert.Equal(ThemeTransitionStatus.Committed, harbor.Status);
            Assert.Equal("Harbor", harbor.State!.Language);
            Assert.Equal(20d, Gap());
            Assert.Equal(Color.Parse("#3156C8"), Primary());

            var cedar = await themes.ApplyAsync(App.CedarCompact);
            Assert.Equal(ThemeTransitionStatus.Committed, cedar.Status);
            Assert.Equal("HarborCedar", cedar.State!.ThemeId);
            Assert.Equal(DesignDensity.Compact, cedar.State.Variant.Density);
            Assert.Equal(14d, Gap());
            Assert.Equal(Color.Parse("#0F766E"), Primary());

            languages.ChangeLanguage(LanguageTags.ZhCN);
            Assert.Equal("订单草稿", localizer.Get(WorkbenchLangResourceKind.DraftTitle));
            Assert.Equal("订单草稿", title.Text);
            Assert.Equal("保存", Action().Content);
            Assert.Equal("Count: 0", count.Text);

            window.UpdateLayout();
            var button = Action();
            var center = new Point(button.Bounds.Width / 2, button.Bounds.Height / 2);
            var point = Assert.IsType<Point>(button.TranslatePoint(center, window));
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal("Count: 1", count.Text);

            languages.ChangeLanguage(LanguageTags.EnUS);
            var restored = await themes.ApplyAsync(App.BaseTheme);
            Assert.Equal(ThemeTransitionStatus.Committed, restored.Status);
            Assert.Equal("AntDesign", restored.State!.Language);
            Assert.Equal(12d, Gap());
            Assert.Equal(basePrimary, Primary());
            Assert.Equal("Order draft", title.Text);
            Assert.Equal("Count: 1", count.Text);
        }
        finally
        {
            window.Close();
        }
    }
}
