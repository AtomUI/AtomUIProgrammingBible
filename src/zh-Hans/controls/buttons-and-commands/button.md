---
title: 按钮
---

## 9.1 按钮

同一份草稿有两个保存入口。读者点击 **Save draft** 或 **SimpleButton**，都应看到同一个计数器增加。进入忙碌状态后，两个入口都必须停止执行。下面用 Ant Design 演示如何把 `IsLoading` 和命令的 `CanExecute` 连接到同一份状态。

### 设置颜色与变体

```xml
<atom:Button Content="保存草稿" ButtonType="Primary"
             Command="{Binding Save}" IsLoading="{Binding IsBusy}" />
<atom:Button Content="预览" ButtonType="Default" />
<atom:Button Content="移除草稿" ButtonType="Primary" IsDanger="True" />
```

| 成员 | 何时使用 |
| --- | --- |
| `ButtonType` | 常见预设为 `Default`、`Primary`、`Dashed`、`Text` 和 `Link`。默认值为 `Default`。这里的 `Link` 是外观预设，导航到地址用本章的链接按钮。 |
| `Color`、`Variant` | 需要直接指定配色与绘制方式时成对设置。单独设置时按该版本的预设及回退规则解析有效组合。 |
| `IsDanger` | 在预设取色的路径上表达危险操作。行为确认仍由应用的命令或对话流程负责。 |
| `IsLoading` | 显示加载反馈，默认 `false`。示例用同一个忙碌状态刷新 `CanExecute`，使等待期间的保存命令不可执行。 |

共享层的 `AtomUI.Controls.Commons.SimpleButton` 继承 Avalonia 的 `Button`，本身没有桌面 Button 的颜色、变体和加载属性。需要在共用控件中保留标准按钮输入与命令、并自行提供外观时可以使用。示例通过 `xmlns:common="using:AtomUI.Controls.Commons"` 声明该类型，为它设置一个简短模板，并接入同一保存命令。 [桌面 Button 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Buttons/Button.cs) · [SimpleButton 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Buttons/SimpleButton.cs)

![常用按钮预设与具备自定义模板的 SimpleButton](./images/button-variants.webp)

### 用同一条命令阻止重复保存

在 `MainView.axaml` 中，两个按钮的 `Command` 都绑定到 `Save`。主按钮还绑定了 `IsLoading`，用来告诉读者当前任务正在进行。另一个入口没有加载动画，也要遵守同一个执行条件。下面仅展示命令绑定，完整的 `SimpleButton` 模板见示例源码。

```xml
<atom:Button ButtonType="Primary" Content="Save draft"
             Command="{Binding Save}" IsLoading="{Binding IsBusy}" />
<common:SimpleButton Content="SimpleButton" Command="{Binding Save}" />
```

在 `MainView.axaml.cs` 中，`SaveState` 持有同一个 `SaveCommand` 实例。`IsBusy` 变化时，先通知属性变化，再通过 `CanExecuteChanged` 让两个按钮重新查询命令。下面是命令中的判断和执行逻辑。

```csharp
public bool CanExecute(object? parameter) => !owner.IsBusy;

public void Execute(object? parameter)
{
    if (CanExecute(parameter))
    {
        owner.SetCount(owner.Count + 1);
    }
}
```

1. 点击示例右上角的 **运行**。看到按钮后点击 **Save draft**，计数从 0 变为 1。
2. 点击 **Toggle loading**。主按钮显示加载状态，**SimpleButton** 变淡。尝试点击两个保存入口，再用 Tab 浏览可操作的按钮，计数应保持 1。焦点仍在 **Toggle loading** 时，按 Enter 会切换忙碌状态。
3. 再点一次 **Toggle loading** 解除忙碌，然后点击 **SimpleButton**。计数变为 2，说明两个入口使用同一份状态。
4. 点击 **Reset**。计数归零，保存命令重新可用。

![解除忙碌后通过 SimpleButton 再保存一次，两个入口共用的计数器显示 Saved: 2](./images/button-save-after.webp)

真实的异步保存可以在开始时设置忙碌状态，在 `finally` 中释放。要验证改变设计语言时如何保留原命令和草稿，见[24.3 切换主题](../../theming-and-localization/design-languages.md#243-切换主题)。

### 只调整按钮的内容部件

在 `MainView.axaml` 的视图样式中，用专用 `ButtonContentStyle` 指向声明了类名的按钮内容。示例按钮文字相同，点击 Toggle label style 会给第一个 Review order 添加或移除这个类。对比第一颗按钮文字的颜色和字重、第二颗按钮的文字，以及两颗按钮的外框。

```xml
<Style Selector="atom|Button.emphasized-label">
    <atom:ButtonContentStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Foreground" Value="#7544C6" />
        <Setter Property="FontWeight" Value="Bold" />
    </atom:ButtonContentStyle>
</Style>
```

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Button_SaveCommand" height="400" source="true" />
