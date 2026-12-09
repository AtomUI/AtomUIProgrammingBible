using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Workbench.Extensions.Controls;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace Workbench.Consumer.Tests;

public sealed class DraftSaveBarTests
{
    [AvaloniaFact]
    public void One_pointer_click_saves_once()
    {
        var window = new MainWindow();
        try
        {
            window.Show();
            window.UpdateLayout();

            var draft = Assert.IsType<DraftViewModel>(window.DataContext);
            var bar = Assert.IsType<DraftSaveBar>(window.FindControl<DraftSaveBar>("SaveBar"));
            var status = Assert.IsType<TextBlock>(window.FindControl<TextBlock>("SaveStatus"));
            var caption = Assert.Single(bar.GetVisualDescendants().OfType<TextBlock>(),
                text => text.Text == "ORD-1001 · 办公耗材");
            var button = Assert.Single(bar.GetVisualDescendants().OfType<Button>(),
                control => control.Classes.Contains("semantic-action"));

            Assert.Equal("保存", button.Content);
            Assert.Equal(112d, button.MinWidth);
            var row = Assert.IsType<StackPanel>(caption.GetVisualParent());
            Assert.Equal(12d, row.Spacing);

            var requests = 0;
            bar.SaveRequested += (_, _) => requests++;
            Assert.Equal(0, draft.SaveCount);
            Assert.Equal("保存次数：0", status.Text);

            Assert.True(button.Bounds.Width > 0 && button.Bounds.Height > 0);
            var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window);
            var point = Assert.IsType<Point>(center);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);

            Assert.Equal(1, draft.SaveCount);
            Assert.Equal(1, requests);
            Assert.Equal("保存次数：1", status.Text);
        }
        finally
        {
            window.Close();
        }
    }
}
