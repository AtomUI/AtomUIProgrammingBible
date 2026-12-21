---
title: 令牌与局部主题
---

订单工作台左侧的打包区需要紫色，右侧队列继续使用应用品牌色。把可共用的品牌输入交给应用主题，把打包区的改动限制在它自己的子树，然后打开备注，检查浮层内的按钮和输入焦点。本章 Browser 示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2、Ant Design 与 Shadcn 桌面取值，英文使用 Alibaba Sans 6.3.2。 [设计语言](./design-languages.md)

## 25.1 令牌层级

以 Ant Design 的品牌色为例。将 `ColorPrimary` 作为种子交给设计语言后，语言会据此推导主色相关的共享值，例如 `ColorPrimaryHover`。按钮和输入框在各自的主题里读取需要的值，并配合控件专用令牌绘制普通、悬停、按下和聚焦等状态。

| 层级 | 本例中的值 | 何时设置 |
| --- | --- | --- |
| 种子 | `ColorPrimary` | 应用或子树要更换品牌色，且希望相关状态随之推导时。 |
| 共享令牌 | `ColorPrimaryHover`、`ColorBgContainer`、`ColorBgElevated` | 需要某个派生状态、容器或浮层表面在多个控件之间采用相同取值时。 |
| 控件令牌 | 按钮的 `ContentFontSize` | 只有一种控件需要调整内容字号等专用值时。控件取值包提供默认值，主题可以在对应控件的令牌域内覆盖。 |

在 C# 中以 `SharedTokenKey.ColorPrimary` 查找共享主色，控件专用键使用相应的 `*TokenKey` 枚举。在 AXAML 中仍写 `{atom:SharedTokenResource ColorPrimary}`。修改控件包后重新生成键并重编资源引用。

`ColorPrimaryHover` 属于派生值。单独替换它可以针对悬停状态，而改动种子会让设计语言重新推导。配置前先确定目标是一个状态、一种控件，还是整段界面。业务 AXAML 可以通过 `SharedTokenResource` 读取当前作用域的共享值，例如样例色块使用 `{atom:SharedTokenResource ColorPrimary}`。将主按钮设为 `ButtonType="Primary"`，其控件主题会负责把有效令牌用于各交互状态。

## 25.2 品牌色

在登记 Ant Design 及桌面取值后，用 `ThemeSelection.WithSeed(...)` 提交品牌色。下面的选择将工作台的初始主题设为亮色和蓝色品牌。

```csharp
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;

var initial = ThemeSelection.Of<AntDesignLanguage>()
    .WithoutTheme()
    .WithAppearance(ThemeAppearance.Light)
    .WithSeed(nameof(DesignToken.ColorPrimary), "#2458D3");

builder.WithInitialTheme(initial);
```

运行中可以从 UI 线程调用 `IThemeManager.ApplyAsync(initial.WithSeed(nameof(DesignToken.ColorPrimary), "#12805C"))`。收到 `Committed` 或 `NoOp` 后再更新界面上的品牌提示。仍取应用值的控件随根主题更新，有显式覆盖的子树则在新父主题之上重新解析自己的配置。下面的案例可在蓝色和绿色之间往返。 [启动与注册](../fundamentals/startup-and-registration.md)

## 25.3 局部主题

先点 **Toggle global brand**，观察左右按钮一起变化。再点 **Use local purple**，左边改用紫色，右边继续取应用值。切换 **Use local Shadcn** 可以更换左侧的设计语言及按钮外观。点 **Clear override** 恢复左侧对应用品牌的继承。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Theme_ScopedOverride" height="440" source="true" />

用 `ThemeConfigProvider` 包住左侧内容和它的浮层声明。右侧作为同一布局中的相邻元素留在 Provider 外。下面的片段使用 `xmlns:atom="https://atomui.net"`。

```xml
<Grid ColumnDefinitions="*,16,*">
    <atom:ThemeConfigProvider x:Name="PackingTheme">
        <atom:Button ButtonType="Primary" Content="Open packing note" />
    </atom:ThemeConfigProvider>
    <atom:Button Grid.Column="2" ButtonType="Primary" Content="Review queue" />
</Grid>
```

```csharp
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;

// 在现有应用主题上叠加左侧品牌色。
PackingTheme.Config = new ThemeConfigBuilder()
    .WithToken(nameof(DesignToken.ColorPrimary), "#7D3C98")
    .Build();

// 在相同位置改用 Shadcn。应用启动时需登记 Shadcn 桌面取值。
PackingTheme.Config = new ThemeConfigBuilder()
    .WithInherit(false)
    .WithLanguage("Shadcn")
    .WithStyle(ShadcnStyles.Nova)
    .WithAppearance(ThemeAppearance.Light)
    .Build();

// 恢复沿父作用域解析。
PackingTheme.Config = null;
```

默认配置在父作用域的有效配置上叠加本地值，未赋值的轴各自继承。`WithInherit(false)` 从语言默认值重新解析风格、明暗和密度，保留父语言和界面形态作为起点，再应用显式的本地语言及其他设置。示例在换到 Shadcn 时用这条路径取得它自己的默认品牌色。更新时用新建的 `ThemeConfig` 替换属性值。需要反馈提交结果时，监听 Provider 的 `ThemeChanged` 和 `ThemeChangeFailed`。

## 25.4 局部覆盖范围

![订单工作台的左侧打包区使用紫色，打开的备注浮层保留可编辑输入和紫色 Done 按钮，右侧队列按钮保持蓝色。](./images/scoped-theme.webp)

*左侧 Provider 包住打包区和备注浮层的声明，右侧队列继续使用应用品牌色。此时焦点在备注输入框。*

如果刚才清除了覆盖，先点 **Use local purple**。要重现上图，右侧为绿色时再点一次 **Toggle global brand**，确认右侧恢复蓝色、左侧仍为紫色。打开 **Open packing note**。检查浮层中 **Done** 的颜色和输入框焦点，再按 Esc。样例先关闭浮层，再把焦点还给左侧触发按钮。浮层中的控件沿逻辑父级查找主题，所以即使画面显示在覆盖层中，仍能取得打包区的令牌。键盘焦点由打开和关闭逻辑处理，主题负责绘制焦点外观。

| 检查什么 | 判断依据 |
| --- | --- |
| 相邻区域 | 左侧应用或撤销覆盖时，右侧保持应用品牌色。改变应用种子后，再确认左侧有覆盖与解除覆盖时各自的效果。 |
| 浮层内的颜色 | 把浮层声明和触发锚点放在同一局部子树，打开后比较浮层按钮、输入轮廓和右侧参照。自定义表面使用当前资源链上的共享令牌。 |
| 键盘与状态 | 打开后可以直接编辑备注，Esc 关闭后可用键盘从原触发按钮继续操作。颜色改动后也应检查实际使用的悬停、按下和禁用状态。 |

独立桌面窗口或窗口式对话框有自己的资源根，需要按对应 API 核对所有者和有效主题。验证这类窗口时，应实际打开目标呈现模式，再检查它使用的主题、关闭行为和焦点去向。 [基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) · [对话框与消息框](../controls/overlays-and-dialogs/dialog-and-message-box.md)
