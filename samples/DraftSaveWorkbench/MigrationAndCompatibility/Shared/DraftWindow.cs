using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using Window = AtomUI.Desktop.Controls.Window;

namespace Workbench.Migration;

internal sealed class DraftWindow : Window
{
    public DraftWindow(string number, string savedName, Func<string> readTheme, Action<string> save)
    {
        Title = "订单草稿升级验证";
        Width = 560;
        Height = 300;

        var input = new TextBox { Text = savedName };
        AutomationProperties.SetName(input, "订单名称");
        var button = new Button { Content = "保存", HorizontalAlignment = HorizontalAlignment.Left };
        var status = new TextBlock { Text = $"已保存：{savedName}" };
        var theme = new TextBlock();
        Opened += (_, _) => theme.Text = $"实际主题：{readTheme()}";
        button.Click += (_, _) =>
        {
            var updated = input.Text?.Trim();
            if (string.IsNullOrEmpty(updated))
            {
                status.Text = "请输入订单名称。";
                input.Focus();
                return;
            }

            try
            {
                save(updated);
                status.Text = $"已保存：{updated}";
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                status.Text = "保存失败。请检查草稿文件。";
            }
        };

        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = number, FontSize = 22, FontWeight = FontWeight.SemiBold },
                new TextBlock { Text = "订单名称" },
                input,
                button,
                status,
                theme
            }
        };
    }
}
