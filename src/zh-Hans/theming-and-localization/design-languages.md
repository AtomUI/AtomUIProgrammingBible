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

本章 Browser 示例统一使用 AtomUI 6.4.2 的控件、生成工具和三种桌面取值包，配合 Avalonia 12.2.2 与 Alibaba Sans 6.3.2。选择三种语言共同发布的版本可使生成工具保持一致，并通过锁文件固定依赖。

### 先启用 Ant Design

本章专门演示切换设计语言。普通在线示例只引用并注册 Ant Design。下面的 `UseAtomUI` 回调启用桌面控件、Ant Design 及其取值，使用系统明暗和默认密度。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using AtomUI.Theme.Languages;

static void ConfigureAtomUI(IAtomUIBuilder builder)
{
    builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
    builder.UseDesktopControls();
    builder.UseAntDesign(language => language.AddDesktopControls());
    builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>()
        .WithoutTheme()
        .FollowSystemAppearance()
        .WithDensity(DesignDensity.Default));
}
```

在 [应用入口](../fundamentals/startup-and-registration.md) 调用 `WithFontAlibabaSans()` 注册字体集合，再把 `ConfigureAtomUI` 交给 `UseAtomUI(...)`。

### 首次选择时再准备可选语言

选择器可以先显示语言名。首次点击 **Shadcn** 时，示例才需要对应的设计语言、通用控件取值和桌面控件取值三个程序集。选择 **PrimeNG** 走相同的步骤，两个选择互不触发。

1. 以构建清单中的文件名和摘要取得需要的资源。可用的缓存会被复用，各个示例在自己的实例中装载程序集。
2. 在应用完成初始化且主题管理器空闲时，通过 `Application.Current!.GetAtomUI().LoadPackages(...)` 追加目标语言与取值。注册完成后，`IThemeManager.Languages` 中才会出现该语言。
3. 在 UI 线程应用选择。以实际生效的主题刷新界面。同一实例切回已启用的语言时不再注册。

浏览器工程要避免生成的启动代码直接引用尚未加载的取值包。展开示例源码，对照启动注册、选择处理和浏览器入口。单独设置 `WithInitialTheme` 只会决定初始选择，不能延迟已写进启动回调的注册操作。

## 24.3 切换主题

点击示例右上角的 **运行**，选择 **Light** 和 **Default density**，在 Ant Design 下点一次 **Save draft**。选择 **Shadcn** 后等待主题读数改变，确认仍显示 `Saved: 1`，再次保存得到 `Saved: 2`。再选择 **PrimeNG**，核对订单编号和计数没有变化。首次加载失败时，保留原主题和计数，恢复连接后重新选择。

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

在示例中选择 **PrimeNG** 和 **Dark**，点击 **Save preference**。切回 **Ant Design**，再点击 **Restore preference**。观察设计语言、外观和密度恢复，计数保持当前值。

在手册中停止并重新运行这个示例。初始状态仍为 Ant Design，计数回到 0。点击 **Restore preference**，确认重新启用 PrimeNG 和深色外观，计数仍为 0。点击 **Clear preference** 会删除保存的选择，当前外观保持不变。再点恢复，页面应提示先保存偏好。

手册和官网运行页只在当前页面的同一预览位置保留这份偏好。离开页面或移除预览后，保存的选择随之清除。直接运行独立浏览器工程时，示例会尝试使用浏览器本地存储。无法使用存储时，偏好只在当前实例内有效。

如果 `ThemeSelection` 携带种子回调，调用 `IThemeManager.ResolveSelection(selection)` 解析。静态解析适用于纯值配置。解析用于取得结果，真正切换界面仍需等待 `ApplyAsync`。自定义主题管理器也要实现此方法。

示例只保存语言标识、具名主题标识、明暗策略和密度。恢复时先校验稳定标识，再按需装载缺少的语言，最后应用选择。不可用的旧值不会覆盖当前主题。计数属于本次打开的草稿，不属于主题偏好。

## 24.4 明暗与密度

| 要调整的维度 | 入口 | 如何在示例里观察 |
| --- | --- | --- |
| 设计语言及风格 | `ThemeSelection.Of<TLanguage>()`、`WithStyle(...)` | 切换语言后，按钮仍可保存，外观按该语言和风格变化。Shadcn 的默认风格为 Nova，PrimeNG 的默认风格为 Aura。 |
| 固定明暗 | `WithAppearance(ThemeAppearance.Light)` 或 `Dark` | 保留同一语言和密度，比较卡片背景、文字和按钮颜色。 |
| 跟随系统 | `FollowSystemAppearance()` | 选择 **System**，切换浏览器或系统的明暗偏好，观察同一视图更新。保存这个策略时记录 **System** 选择。 |
| 密度 | `WithDensity(DesignDensity.Default)` 或 `Compact` | 保持语言和明暗固定，比较按钮高度和内部间距。 |

界面生成风格与密度选项时，从 `IThemeManager.Languages` 中读取所选语言的 `Styles` 和 `Densities`。具名主题也可以固定部分轴值，最终生效的明暗、风格和密度从 `CurrentTheme.Variant` 读取。需要在同一页面的特定区域覆盖主题或令牌时，可以在原主题之上应用控件范围内的设置。

先选 **Light**，再选 **System**，然后改变系统明暗。6.4.2 的主题管理器会在运行时切换到跟随模式后接收平台变化。示例只订阅 `ThemeChanged` 来刷新读数，卸载时解除订阅。保存偏好时记录 `FollowSystem`，避免恢复偏好时把跟随系统误存为当时的固定颜色。
