---
title: 按钮
---

## 9.1 按钮

用户在订单草稿上点两次保存时，应用应当能判断第二次是否允许执行。用 `AtomUI.Desktop.Controls.Button` 呈现主操作，把忙碌状态同时交给 `IsLoading` 和命令的 `CanExecute`。示例在切换 Ant Design 和 Shadcn 时共用这一条命令和一个计数器。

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

### 切换设计语言并执行同一命令

在示例的 Browser 启动配置中登记两种语言各自的桌面取值。操作时，拿到应用的主题管理器并等待选择提交。

```csharp
builder.UseDesktopControls();
builder.UseAntDesign(language => language.AddDesktopControls());
builder.UseShadcn(language => language.AddDesktopControls());
```

```csharp
var selection = ThemeSelection.Of<ShadcnLanguage>().WithAppearance(ThemeAppearance.Light);
var result = await Application.Current!.GetThemeManager()!.ApplyAsync(selection);
```

1. 在 Ant Design 亮色下点击 Save draft，读数应为 Saved: 1。切换 Shadcn 并等待状态文字显示新主题，先观察计数保持 1。
2. 点击同一个 Save draft，读数变为 2。对比切换前后的主按钮填色。此例的 Ant Design 主按钮为蓝色，Shadcn 主按钮为深色。
3. 点击 Toggle loading，再尝试激活保存。等待期间保留计数。退出加载后命令重新可用，点 Reset 恢复到 0。

保存状态对象通过 `INotifyPropertyChanged` 更新读数，忙碌状态变化时由命令发出 `CanExecuteChanged`。真实异步保存可把忙碌状态设在等待边界，并在 `finally` 中释放。

![在同一个保存命令切换到 Shadcn 亮色后，再点击一次得到 Saved: 2](./images/button-save-after.webp)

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
