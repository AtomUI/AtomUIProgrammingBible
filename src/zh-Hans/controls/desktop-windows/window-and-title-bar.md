---
title: 窗口与标题栏
---

## 23.1 窗口与标题栏

给 `AtomUI.Desktop.Controls.Window` 设置 `Title`，把「刷新队列」放进 `LeftAddOn` 或 `RightAddOn`。窗口的默认主题会连接 `WindowTitleBar`。先用鼠标拖动空白处，再点击刷新，检查拖动区没有遮住按钮。

需要绘制窗口、标题栏或内容上层时，分别使用 `WindowFrameLayerTemplate`、`TitleBarFrameLayerTemplate`、`ContentFrameLayerTemplate`。三个属性都接收 `IDataTemplate`，数据分别放在对应的层属性上。模板完成布局后再核对输入边界。

![macOS 上的 Dispatch Workbench 样例窗口。左侧是原生红黄绿系统按钮，中间是窗口标题，右侧是刷新队列按钮。](./images/window-title-bar.webp)

*macOS 桌面样例。右侧按钮刷新队列，标题栏空白处可用来移动窗口。*

### 放置标题栏操作

以下片段放在完成 AtomUI [启动与注册](../../fundamentals/startup-and-registration.md)的桌面应用中。右侧操作使用 `WindowTitleBarButton`，提供工具提示和可访问名称。需要保留选中状态的应用操作，如“显示筛选区”，可使用 `WindowTitleBarToggleButton`，将 `IsChecked` 绑定到自己的状态。标题、标志和两侧插槽分别有模板入口。

```xml
<atom:Window xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:atom="https://atomui.net"
             xmlns:icons="https://atomui.net/icons/antdesign"
             x:Class="DispatchApp.DispatchWindow"
             Title="Dispatch Workbench"
             TitleAlignment="Center"
             Width="660" Height="340"
             WindowStartupLocation="CenterScreen">
    <atom:Window.RightAddOn>
        <atom:WindowTitleBarButton Click="RefreshQueue"
                                   AutomationProperties.Name="Refresh queue"
                                   ToolTip.Tip="Refresh queue"
                                   Icon="{icons:AntDesignIconProvider ReloadOutlined}" />
    </atom:Window.RightAddOn>

    <TextBlock x:Name="QueueStatus" Margin="28,24"
               Text="2 orders in the queue." />
</atom:Window>
```

```csharp
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;

namespace DispatchApp;

public partial class DispatchWindow : Window
{
    public DispatchWindow() => InitializeComponent();

    private void RefreshQueue(object? sender, RoutedEventArgs e)
    {
        QueueStatus.Text = "Queue refreshed.";
    }
}
```

### 保留可拖动区域

`IsMoveEnabled` 默认为 `true`。从标题栏的非交互空白处按住左键，移动超过阈值后，窗口将拖动交给平台。点击右侧刷新按钮应只执行刷新。给插槽加入搜索框、菜单或一组工具按钮后，留出足够的空白，并在窗口缩窄后再检查一次。全屏期间标题栏不发起窗口拖动。

`IsTitleVisible` 控制标题文本。将 `IsTitleBarVisible` 设为 `false` 则涉及整条默认标题栏，默认的拖动入口也会随之移除。需要改变装饰策略时，再结合继承自 Avalonia 的 `ExtendClientAreaToDecorationsHint` 和 `WindowDecorations` 检查目标桌面后端。更换窗口模板时，标题栏和窗口之间的连接也需要一起保留。

### 确定系统命令由谁执行

| 操作 | 配置及验证 |
| --- | --- |
| 最小化、最大化与还原 | 显隐分别使用 `IsMinimizeCaptionButtonVisible`、`IsMaximizeCaptionButtonVisible`。同时核对 `CanMinimize`、`CanMaximize` 和 `CanResize` 对应的能力。窗口处于普通状态时双击标题栏空白处，验证是否按当前平台与能力设置切换状态。 |
| 全屏 | 支持的宿主可请求显示 `IsFullScreenCaptionButtonVisible`，或从应用操作调用 `ToggleFullScreen()`。退出时还原进入全屏前的窗口状态。从普通状态试验该操作。 |
| 置顶 | 使用 `IsPinCaptionButtonVisible` 请求显示置顶按钮。平台支持时，按钮切换 `Topmost`。 |
| 关闭 | 使用 `IsCloseCaptionButtonVisible` 控制默认关闭按钮的显示。在窗口的 `Closing` 处理程序中统一检查未保存的订单，覆盖系统按钮、快捷键及应用自己发起的关闭。 |

macOS 使用 AppKit 原生窗口按钮时，可通过 `MacStandardWindowButtons.OffsetX` 和 `MacStandardWindowButtons.Spacing` 调整它们的偏移与间距。验证 Windows 和 Linux 时，应观察实际桌面后端采用的装饰、按钮放置和状态能力。Browser 页面可承载工作台内容，窗口移动、系统按钮和全屏切换按桌面宿主验证。 [控件树与宿主](../../fundamentals/control-tree-and-hosts.md)
