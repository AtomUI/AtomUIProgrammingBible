---
title: 设计语言
---

同一份订单草稿可以用 Ant Design、Shadcn 或 PrimeNG 呈现。主题切换之后，`Save draft` 继续执行原来的命令，当前草稿和保存计数留在应用中。本章沿用 [9.1 按钮](../controls/buttons-and-commands/button.md) 的保存场景，演示如何登记设计语言、切换主题和恢复读者偏好。

## 24.1 包的组成

| 层 | 桌面保存按钮示例 | 提供什么 |
| --- | --- | --- |
| 控件包 | `AtomUI.Desktop.Controls` | `Button` 的属性、命令入口、模板以及控件令牌契约。 |
| 设计语言包 | `AtomUI.DesignLanguages.AntDesign`、`AtomUI.DesignLanguages.Shadcn`、`AtomUI.DesignLanguages.PrimeNG` | 设计语言标识、全局视觉词汇、默认风格，以及从基础值派生其他视觉值的规则。 |
| 取值包 | `AtomUI.Desktop.Controls.Themes.AntDesign`、`AtomUI.Desktop.Controls.Themes.Shadcn`、`AtomUI.Desktop.Controls.Themes.PrimeNG` | 将语言值映射到桌面和共用控件，例如主按钮填色、圆角和内容间距。 |

在项目里加一组桌面取值包就能带入对应的语言包和控件依赖。使用 DataGrid、ColorPicker 等可选控件时，也要核对它们各自的启用入口和目标语言的取值覆盖。把控件行为、全局视觉规则、控件专用取值分开看，能定位切换后仍使用原外观的控件。 [包注册](../fundamentals/startup-and-registration.md) · [自定义设计语言与取值](../extensions-and-deployment/design-language-and-resource-packs.md)

## 24.2 启用设计语言

本章 Browser 示例统一使用 AtomUI 6.4.0-preview.1 的控件、生成工具和三种桌面取值包，配合 Avalonia 12.2.2 与 Alibaba Sans 6.3.2。选择三种语言共同发布的版本可使生成工具保持一致，并通过锁文件固定依赖。

将以下入口接到 [已有的应用注册](../fundamentals/startup-and-registration.md)。调用 `UseDesktopControls()` 启用控件包，再登记可选的设计语言及每种语言的桌面取值。`WithInitialTheme(...)` 决定首次打开工作台时采用的选择。示例先显式选择 Ant Design 的语言默认主题、固定亮色和默认密度，方便逐项做对照。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.PrimeNG;
using AtomUI.Desktop.Controls.Themes.Shadcn;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using AtomUI.Theme.Languages;

static void ConfigureAtomUI(IAtomUIBuilder builder)
{
    builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
    builder.UseDesktopControls();
    builder.UseAntDesign(language => language.AddDesktopControls());
    builder.UsePrimeNG(language => language.AddDesktopControls());
    builder.UseShadcn(language => language.AddDesktopControls());

    builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>()
        .WithoutTheme()
        .WithAppearance(ThemeAppearance.Light)
        .WithDensity(DesignDensity.Default));
}
```

将 `ConfigureAtomUI` 交给 `AppBuilder.UseAtomUI(...)`。本章单视图入口先调用 `WithFontAlibabaSans()` 注册字体集合。应用如果还显示原生启动屏，字体也要在首帧前可用。 [启动屏字体登记](../controls/desktop-windows/splash.md)

## 24.3 切换主题

打开示例后，保留 **Light** 和 **Default density**，在 Ant Design 下点一次 **Save draft**。切换 **Shadcn** 后，计数仍显示 `Saved: 1`。再点同一个保存按钮，结果为 `Saved: 2`。**PrimeNG** 也使用当前草稿及同一条保存命令。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Theme_DesignLanguages" height="450" source="true" />

![Ant Design 亮色下的订单草稿，保存按钮为蓝色，显示 Saved: 1。](./images/save-ant-design-light.webp)

*Ant Design，固定亮色、默认密度。订单为 ORD-1001，已保存一次。*

![Shadcn 亮色下的同一份订单草稿，保存按钮为深色，仍显示 Saved: 1。](./images/save-shadcn-light.webp)

*切换到 Shadcn 后、第二次保存前。对照主按钮填色和轮廓，订单与计数保持一致。*

在 UI 线程调用 `IThemeManager.ApplyAsync(ThemeSelection)`。从新语言创建选择后再应用；如果要保留用户选定的明暗和密度，按新语言支持的范围带过去。具名主题随所属语言登记。比如在 Ant Design 里用 `WithTheme(AntDesignThemes.DaybreakBlue)` 选择 Daybreak Blue，或用 `WithoutTheme()` 回到语言的隐式主题。通过 `IThemeManager.Themes` 获取当前应用可用的主题、显示名与所属语言。

```csharp
var themes = Avalonia.Application.Current!.GetThemeManager()!;
var selection = ThemeSelection.Of<AntDesignLanguage>()
    .WithTheme(AntDesignThemes.DaybreakBlue)
    .WithAppearance(ThemeAppearance.Light)
    .WithDensity(DesignDensity.Default);

var result = await themes.ApplyAsync(selection);
if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
{
    var activeTheme = themes.CurrentTheme;
    var activeSelection = themes.CurrentSelection;
    // 根据实际主题更新界面，根据当前选择保存偏好。
}
```

`Committed` 表示新主题已提交，`NoOp` 表示所求主题已经生效。后发请求可能使较早请求成为 `Superseded`，切换也可能在提交前失败。界面状态以 `CurrentTheme` 为准。不可用的语言、主题或轴值会使选择解析失败，应用可保留原主题并提示用户。

### 恢复用户偏好

在示例中选 **Daybreak Blue** 和 **Dark**，点击 **Save preference**。切换到另一个主题后点击 **Restore preference**，观察原主题、明暗和密度被恢复。浏览器允许该示例使用本地存储时，重新加载也会恢复上一次保存的偏好。存储受限时，可在当前页面保存和恢复。计数属于本次打开页面中的草稿。

如果 `ThemeSelection` 携带种子回调，调用 `IThemeManager.ResolveSelection(selection)` 解析。静态解析适用于纯值配置。解析用于取得结果，真正切换界面仍需等待 `ApplyAsync`。自定义主题管理器也要实现此方法。

应用可保存 `CurrentSelection` 中用户选择的语言标识、具名主题标识、风格、明暗策略和密度。恢复时使用稳定标识校验选项，避免用本地化显示名做键。启动时将有效偏好传给 `WithInitialTheme(...)`；应用已在运行时，可用相同选择调用 `ApplyAsync(...)`。遇到旧版本留下的不可用值时，回到应用有把握启用的默认选择。

## 24.4 明暗与密度

| 要调整的维度 | 入口 | 如何在示例里观察 |
| --- | --- | --- |
| 设计语言及风格 | `ThemeSelection.Of<TLanguage>()`、`WithStyle(...)` | 切换语言后，按钮仍可保存，外观按该语言和风格变化。Shadcn 的默认风格为 Nova，PrimeNG 的默认风格为 Aura。 |
| 固定明暗 | `WithAppearance(ThemeAppearance.Light)` 或 `Dark` | 保留同一语言和密度，比较卡片背景、文字和按钮颜色。 |
| 跟随系统 | `FollowSystemAppearance()` | 选择 **System**，切换浏览器或系统的明暗偏好，观察同一视图更新。保存这个策略时记录 **System** 选择。 |
| 密度 | `WithDensity(DesignDensity.Default)` 或 `Compact` | 保持语言和明暗固定，比较按钮高度和内部间距。 |

界面生成风格与密度选项时，从 `IThemeManager.Languages` 中读取所选语言的 `Styles` 和 `Densities`。具名主题也可以固定部分轴值，最终生效的明暗、风格和密度从 `CurrentTheme.Variant` 读取。需要在同一页面的特定区域覆盖主题或令牌时，可以在原主题之上应用控件范围内的设置。

先选 **Light**，再选 **System**，然后改变系统明暗。6.4.0-preview.1 的主题管理器会在运行时切换到跟随模式后接收平台变化。示例只订阅 `ThemeChanged` 来刷新读数，卸载时解除订阅。保存偏好时记录 `FollowSystem`，否则下次启动会固定到上次看到的颜色。
