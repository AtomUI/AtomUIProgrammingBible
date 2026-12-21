---
title: ReactiveUI 窗口
---

## 23.3 ReactiveUI 窗口

让一个窗口先显示 Dock B，再切到另一个队列。切换后向旧队列发一次更新，窗口不应再响应。关闭窗口时，当前队列的订阅也应释放。继承 `AtomUI.Desktop.Controls.ReactiveWindow<TViewModel>` 可以把这段生命周期交给窗口的加载和卸载。标题栏、窗口装饰和显示方式继续沿用 [23.1 窗口与标题栏](./window-and-title-bar.md)。

### 配对窗口与视图模型

桌面应用引用 `ReactiveUI.Avalonia` 12.0.3，并在 `AppBuilder` 配置所在文件导入 `ReactiveUI.Avalonia`。通过 `.UseReactiveUI(_ => { })` 初始化 ReactiveUI，再沿用 [AtomUI 桌面注册](../../fundamentals/startup-and-registration.md)。下面的 AXAML 使用 `x:TypeArguments` 声明泛型参数，C# 基类使用同一模型类型。`x:DataType` 为窗口内容提供绑定类型。

```xml
<atom:ReactiveWindow xmlns="https://github.com/avaloniaui"
                     xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                     xmlns:atom="https://atomui.net"
                     xmlns:local="using:DispatchApp"
                     x:Class="DispatchApp.DispatchReactiveWindow"
                     x:TypeArguments="local:DispatchViewModel"
                     x:DataType="local:DispatchViewModel"
                     Title="Dispatch Workbench"
                     Width="500" Height="260">
    <TextBlock Margin="24" Text="{Binding QueueName}" />
</atom:ReactiveWindow>
```

```csharp
using System;
using System.Reactive.Disposables;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace DispatchApp;

public partial class DispatchReactiveWindow : ReactiveWindow<DispatchViewModel>
{
    public DispatchReactiveWindow() => InitializeComponent();
}

public sealed class DispatchViewModel : ReactiveObject, IActivatableViewModel
{
    public string QueueName { get; }
    public ViewModelActivator Activator { get; } = new();

    public DispatchViewModel(string queueName, Action<string> report)
    {
        QueueName = queueName;
        this.WhenActivated(() =>
        {
            report($"Active: {QueueName}");
            return [Disposable.Create(() => report($"Released: {QueueName}"))];
        });
    }
}
```

创建窗口时先设置 `ViewModel`，例如 `new DispatchReactiveWindow { ViewModel = new DispatchViewModel("Dock B", Console.WriteLine) }`。窗口实现 `IViewFor<TViewModel>`。当 `DataContext` 与 `ViewModel` 仍指向同一个实例时，从任一属性换成新的同类型模型即可同步两者。若给 `DataContext` 指定其他类型的对象，两者会各自保留自己的值。

### 用切换队列检查清理时机

| 在原生窗口执行 | 预期记录 |
| --- | --- |
| 绑定 Dock B 并打开窗口 | `Active: Dock B` |
| 窗口仍打开，将 `ViewModel` 换成 Dock C | `Released: Dock B`，然后 `Active: Dock C` |
| 再次赋同一个 Dock C 模型引用 | 无新的激活记录 |
| 关闭窗口 | `Released: Dock C` |

把应随窗口释放的事件订阅或取消句柄返回给 `WhenActivated`。生命周期以视图的 `Loaded` 和 `Unloaded` 为界，窗口失去系统焦点时，订阅仍可使用。派生窗口若重写 `OnLoaded`、`OnUnloaded` 或 `OnPropertyChanged`，调用基类实现，保留自动激活、释放和属性同步。本节的生命周期在原生桌面窗口验证。
