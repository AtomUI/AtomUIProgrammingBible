---
title: 本地化
---

同一笔 `ORD-1001` 可以在运行中改变界面语言、日期写法和显示方向。订单时间与金额仍来自原始数据。本章使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。示例英文使用 Alibaba Sans 6.3.2，样本汉字回退到阿里巴巴普惠体。

## 29.1 语言包与回退

用 Catalog 枚举保存稳定的文案键。在 `en-US.xlf` 中写源文，其他语言以相同的 Catalog ID 和资源键提供目标文本。AtomUI 在构建时读取 XLIFF 2.1 并生成资源，使用包提供的语言时也要把相应的 NuGet 语言包或应用译文带入构建。`UseLanguages(...)` 声明可选语言和启动默认项。

语言标识使用 BCP 47，例如 `en-GB`、`en-IN`、`zh-CN`。查文案时，框架按请求标签和适用的脚本或结构父级产生候选，例如 `zh-CN` 可检查 `zh-Hans`。本地化资源同时按应用覆盖、静态语言包和模块内置译文的优先级解析，最终再检查 `en-US`。声明支持的非英语语言需要由精确或有效父级译文覆盖。

在线例在 `Localization/Overrides/en-GB.xlf` 只覆盖发货日期的标签。选 `en-GB` 时，`Ship date` 变为 `Dispatch date`，订单标题和备注继续使用英文源文。`zh-CN` 有完整的应用 Catalog 译文。 [第 34 章 34.3 制作资源包](../extensions-and-deployment/design-language-and-resource-packs.md)

用 `AtomUI.LanguagePack.Template` 6.4.0-preview.1 新建项目时，`dotnet new atomui-language-pack` 默认选择同版本的 `AtomUI.Generator`。需要为旧应用生成翻译包时，显式传入 `--atomUIVersion`。更新模板不会改写既有项目里的包引用。

## 29.2 切换语言

将启动语言和可选标签加入 AtomUI 注册。在 UI 线程调用 `ILanguageManager.ChangeLanguage(...)`，并让 AXAML 的生成式资源随语言更新。示例的主视图链接到自己的 Catalog。

```csharp
using AtomUI;
using AtomUI.Localization;

builder.UseLanguages(LanguageTags.EnUS,
    [LanguageTags.EnUS, LanguageTags.EnGB, LanguageTag.Parse("en-IN"), LanguageTags.ZhCN]);

// 在语言选择事件中取得已初始化的应用服务。
var languages = Avalonia.Application.Current!.GetLanguageManager()!;
languages.ChangeLanguage(LanguageTags.EnGB);
```

```xml
<!-- orders 指向应用的 Catalog C# 命名空间。 -->
<TextBlock Text="{orders:OrderLangResource ShipDate}" />
```

预览中先从 `en-US` 切到 `en-GB`，检查发货日期标签的覆盖与其余文案的回退。点 **Show details** 打开备注，保持浮层打开，再切到 `zh-CN`。核对订单标题和导航，备注中应显示「发货备注」和「请在 B 区核对封签。」。检查后关闭备注。选择目前已生效的语言会得到 `NoOp`；需要直接调用 API 时，可先从 `SupportedLanguages` 取得可选项。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Localization_OrderLayout" height="490" source="true" />

## 29.3 区域格式

在模型中保存订单时间与金额原值。显示时从 `LanguageState.FormattingCulture` 取得对应的区域文化。本例使用同一时间 2026 年 12 月 10 日 14:35，金额为 123456.50 USD。用 `d` 和 `t` 格式化短日期与短时间，用 `N2` 对金额保留两位小数，并单独附上实际币种 USD。

```csharp
var culture = languages.Current.FormattingCulture;
ShipDate.Text = dispatchTime.ToString("d", culture);
ShipTime.Text = dispatchTime.ToString("t", culture);
Amount.Text = $"{totalUsd.ToString("N2", culture)} USD";
```

选 `en-GB` 对照短日期的日期顺序，再选 `en-IN`，看同一个数值的分组由 `123,456.50` 变为 `1,23,456.50`。本例在 `LanguageChanged` 事件中重新格式化这三项，并在视图卸载时解除订阅。区域格式影响显示，时区和币种仍由应用数据明确管理。

## 29.4 双向布局

应用方向可跟随语言，也可固定为从左到右或从右到左。下面用应用的设置切换方向。单视图示例把最终方向应用给订单区域，顶部比较工具和订单号、数值等字段有自己的方向设置。

```csharp
var direction = Avalonia.Application.Current!.GetFlowDirectionSettings();
direction.Mode = FlowDirectionMode.RightToLeft;
OrderPane.FlowDirection = direction.EffectiveDirection;
```

将示例切回 **en-US**，点 **LTR**，再打开 **Show details**。保持订单和语言不变，点 **RTL** 对照三处变化。导航列移动到右侧，返回箭头随方向改变，备注浮层改用锚点的另一侧对齐。数字字段显式保持从左到右，订单号和金额的读取顺序一致。

![同一英语订单的 LTR 布局，订单导航在左，返回箭头朝左，备注浮层与触发按钮的左边缘对齐。](./images/layout-ltr.webp)

*LTR。导航列在左，备注仍依附同一个详情触发按钮。*

![同一英语订单的 RTL 布局，订单导航在右，返回箭头朝右，备注浮层与触发按钮的右边缘对齐。](./images/layout-rtl.webp)

*RTL。布局和方向性箭头随订单视图镜像，日期、时刻、金额和当前语言沿用同一份数据。*

浮层用 `PlacementTarget` 指向实际触发按钮，`Placement="BottomEdgeAlignedLeft"` 随宿主方向换边。测试双向界面时，实际打开浮层检查对齐、屏幕边缘和关闭入口，并检查图标语义。返回箭头有方向含义，订单号、金额和品牌图形应各自保留合适的呈现。 [基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) · [字体与图标](./fonts-and-icons.md)
