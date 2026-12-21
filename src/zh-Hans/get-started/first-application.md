---
title: 第一个应用
---

本章把安装验证窗口改成一张发货核对单。以示例订单 `ORD-1001`「办公耗材」为例，勾选一项，进度就增加一项。发现遗漏时可取消单项，点击「重新核对」可以清空整张核对单。做完后，你将有一个能在桌面运行的 AtomUI 应用，能用同一组状态更新文字、进度条和按钮。

要先看完成效果，可以在手册仓库根目录执行 `dotnet run --project samples/AtomUIQuickStart -c Release`。自己动手时，保留安装验证工程，按 2.4 和 2.5 同时替换窗口的两份文件。[完整工程与核对步骤](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/AtomUIQuickStart)

## 2.1 开发环境

本章示例使用 `.NET 10 SDK`、目标框架 `net10.0`、Avalonia `12.2.2` 和 AtomUI `6.4.0-preview.1` 的 Ant Design 取值包。从空目录开始时，先按安装指南装好模板和依赖。已有验证项目的读者可直接打开 `AtomUIQuickStart.csproj`。 [安装 Avalonia 和 AtomUI](./installation.md)

## 2.2 创建项目

沿用安装指南中的 `AtomUIQuickStart`。从 `AtomUIQuickStart.csproj` 所在目录，在终端执行 `dotnet run`。在改写界面前，确认能打开「AtomUI 安装验证」窗口，点击蓝色按钮后能看到反馈文字。随后关闭窗口，保留项目作为本章的起点。

## 2.3 启用 AtomUI

检查 `Program.cs` 中的 `UseAtomUI` 回调。`UseDesktopControls()` 启用桌面控件，`UseAntDesign()` 选择设计语言，`DaybreakBlue` 决定本例的主题。包引用和注册已在安装指南中完成，发货核对单直接复用这组配置。

此处可用项目目录下的 `dotnet list package --include-transitive` 核对实际依赖。`AtomUI.Desktop.Controls.Themes.AntDesign` 是本例引用的取值包，它会带入 `AtomUI.Desktop.Controls`。两个包和直接引用的 `AtomUI.Generator` 都应解析到 `6.4.0-preview.1`。

## 2.4 主窗口布局

在窗口顶部显示订单号和名称。收件信息、货品数量、运单三个核对项各用一个复选框（`CheckBox`）。下方的进度条（`ProgressBar`）显示已核对比例，同一行的文字给出确切项数。订单信息和进度文字使用 Avalonia 的 `TextBlock`。

> [!IMPORTANT]
> 本节的 `MainWindow.axaml` 引用了下一节定义的 `OnResetClick`。替换下方布局后，要一并替换 `MainWindow.axaml.cs` 再运行。

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:atom="https://atomui.net"
        x:Class="AtomUIQuickStart.MainWindow"
        Title="发货核对单"
        Width="640"
        Height="400">
    <ScrollViewer>
        <StackPanel Margin="28" Spacing="18">
            <StackPanel Spacing="4">
                <TextBlock FontSize="24" FontWeight="SemiBold" Text="发货核对单" />
                <TextBlock Text="ORD-1001 · 办公耗材" />
            </StackPanel>

            <StackPanel Spacing="12">
                <atom:CheckBox x:Name="ContactCheck" Content="核对收件信息" />
                <atom:CheckBox x:Name="QuantityCheck" Content="清点货品数量" />
                <atom:CheckBox x:Name="WaybillCheck" Content="确认运单与订单相符" />
            </StackPanel>

            <atom:ProgressBar x:Name="ChecklistProgress" IsProgressInfoVisible="False" />

            <Grid ColumnDefinitions="*,Auto">
                <TextBlock x:Name="ChecklistStatus" VerticalAlignment="Center" />
                <atom:Button Grid.Column="1"
                             x:Name="ResetButton"
                             Content="重新核对"
                             IsEnabled="False"
                             Click="OnResetClick" />
            </Grid>
        </StackPanel>
    </ScrollViewer>
</Window>
```

## 2.5 处理点击

用 `IsCheckedChanged` 统一处理勾选和取消勾选。每次状态变化后，从全部复选框中数出已勾选项，再用同一个结果更新进度条、文字和重置按钮。改变核对项时，进度的最大值使用 `_checks.Length`，与核对项列表同步。

将 `MainWindow.axaml.cs` 替换为下方完整内容。

```csharp
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;

namespace AtomUIQuickStart;

public partial class MainWindow : Window
{
    private readonly CheckBox[] _checks;

    public MainWindow()
    {
        InitializeComponent();

        _checks = [ContactCheck, QuantityCheck, WaybillCheck];
        foreach (var check in _checks)
        {
            check.IsCheckedChanged += (_, _) => UpdateChecklist();
        }

        ChecklistProgress.Maximum = _checks.Length;
        UpdateChecklist();
    }

    private void UpdateChecklist()
    {
        var completed = _checks.Count(check => check.IsChecked == true);
        ChecklistProgress.Value = completed;
        ChecklistStatus.Text = $"已核对 {completed} / {_checks.Length} 项";
        ResetButton.IsEnabled = completed > 0;
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        foreach (var check in _checks)
        {
            check.IsChecked = false;
        }
    }
}
```

保存两个文件，在项目目录中再次执行 `dotnet run`。可先勾选最后一项，确认进度显示 `1 / 3`。接着勾选「核对收件信息」，再取消最后一项，确认进度回到 `1 / 3`，第一项仍然选中。

![发货核对单窗口中，收件信息与货品数量已核对，运单待确认，进度为 2 / 3](./images/first-app-progress.webp)

*macOS 桌面运行画面。首两项已核对，进度条填充三分之二。*

## 2.6 重置进度

「重新核对」只清空勾选。清除 `IsChecked` 会触发同一个状态变化处理，进度因此回到 `0 / 3`，按钮也随之禁用。分别从部分完成和全部完成时重置，检查每个控件的状态。

| 操作 | 预期结果 |
| --- | --- |
| 打开窗口 | 三项都未勾选，显示 `0 / 3`，「重新核对」不可用。 |
| 任选两项勾选 | 显示 `2 / 3`，进度条填充三分之二，「重新核对」可用。 |
| 取消其中一项 | 显示 `1 / 3`，另一项保持勾选。 |
| 把三项全部勾选 | 显示 `3 / 3`，进度条填满。 |
| 从部分完成或全部完成时点击「重新核对」 | 清空三项，进度回到 `0 / 3`，按钮禁用。 |

> [!NOTE]
> 核对状态只保存在当前窗口中。关闭应用再打开时，会从空清单开始。

需要将控件用到自己的应用时，可以从[接入已有项目](./existing-application.md)继续。
