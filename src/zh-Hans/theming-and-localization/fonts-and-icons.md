---
title: 字体与图标
---

一条订单备注可以同时出现英文状态、中文说明和订单号，旁边还可能有只有图形的搜索按钮。本章用同一份备注核对字符实际使用的字体、两行文字的间距，以及搜索按钮的可访问名称。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 与 Ant Design 桌面取值。

## 28.1 字体注册与回退

字体包独立发布。本章的控件包使用 6.4.0-preview.1，字体包保持 6.3.2。只核对英文订单号会漏掉中文回退问题，切换到包含中文的备注再检查一次。

先注册字体集合，再决定控件使用的字族。AtomUI 字体包提供完整字族标识，例如 `fonts:AlibabaSans#Alibaba Sans`。其中 `fonts:AlibabaSans` 是集合键，井号后是字体元数据中的字族名。在代码里使用字体包提供的常量。

| 要设置什么 | 应用入口 |
| --- | --- |
| 让字体集合可被 Avalonia 找到 | 在 `AppBuilder` 调用 `WithFontAlibabaSans()` 和所需回退字体包的扩展方法。 |
| 默认排版使用的字族 | 用 `WithDefaultFontFamily(...)` 设置 AtomUI 主题默认字族。Avalonia 的默认字族可通过 `FontManagerOptions.DefaultFamilyName` 一并配置。 |
| 主字族缺少某个字形时使用的字族 | 用 `FontManagerOptions.FontFallbacks` 设置回退项。已知要覆盖的字符范围时可指定 `UnicodeRange`。 |

本例引用 `AtomUI.Fonts.AlibabaSans` 和 `AtomUI.Fonts.AlibabaPuHuiTi` 6.3.2。英文使用 Alibaba Sans，样本中的汉字回退到 Alibaba PuHuiTi 3.0。下例把回退范围限定为样本使用的基本汉字区段，将这些设置接入已有启动配置。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using Avalonia.Media;

appBuilder
    .WithFontAlibabaSans()
    .WithFontAlibabaPuHuiTi()
    .With(new FontManagerOptions
    {
        DefaultFamilyName = AlibabaSansFontConstants.FontFamily,
        FontFallbacks =
        [
            new FontFallback
            {
                FontFamily = new FontFamily(AlibabaPuHuiTiFontConstants.FontFamily),
                UnicodeRange = UnicodeRange.Parse("U+4E00-9FFF")
            }
        ]
    });

// 在 UseAtomUI 的配置回调中设定主题默认字族。
builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
```

页面或单个控件也可显式设置 `FontFamily`。排查缺字时，先核对目标宿主是否已登记所需字体集合，再检查实际 `FontFamily` 与回退范围。下面的案例从 `TextLayout` 的已整形文本运行段读取 `GlyphTypeface.FamilyName`，可看到拉丁字母和汉字各自使用的字族。桌面应用的原生启动屏需要在首帧前登记其字体。 [启动屏字体登记](../controls/desktop-windows/splash.md) · [第 34 章 34.3 制作资源包](../extensions-and-deployment/design-language-and-resource-packs.md)

## 28.2 字号与行高

字号决定字形的缩放比例，行高决定每一行使用的垂直空间。固定相同的字体和两行文本，先只切换行高，再单独改变字号，比较字形大小与两行基线间距。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Theme_FontsAndIcons" height="414" source="true" />

初始字号和行高分别是 20 DIP 和 32 DIP。点击 **Toggle line height**，字号仍为 20 DIP，行高变为 40 DIP。点击 **Toggle font size**，将字号切换为 24 DIP，保留当前行高。用同一份样本文字验证较大的字形、中文回退和两条基线。

```xml
<TextBlock FontSize="20" LineHeight="32" TextWrapping="Wrap"
           Text="Dispatch · 订单已就绪&#10;Dock B · 核对封签 · ORD-1001" />
```

Avalonia 的 `TextBlock.LineHeight` 接收 DIP 数值。AtomUI 的 `RelativeLineHeight` 是比值。应用若用相对行高令牌给文本设置绝对行高，需要将有效字号乘以比值，并在字号或比值变化时更新。

![订单排版示例用 20 DIP 字号和 32 DIP 行高显示中英混排，下方列出实际字体，并对照 16 与 24 DIP 搜索图标和图标按钮。](./images/font-and-icon-fallback.webp)

*同一案例视口。两行文字分别使用 Alibaba Sans 和阿里巴巴普惠体中的相应字形。底部展示两种图形尺寸，以及可通过键盘操作的搜索按钮。*

## 28.3 图标设置

`AtomUI.Icons.AntDesign` 提供 Ant Design 矢量图标。AXAML 声明 `xmlns:icons="https://atomui.net/icons/antdesign"` 后，可用 `AntDesignIconProvider` 按名取得图标，再交给 `IconPresenter` 或 `IconButton`。案例用相同的 `SearchOutlined` 对照 16 与 24 DIP。

```xml
<atom:IconPresenter Width="16" Height="16"
                    Icon="{icons:AntDesignIconProvider SearchOutlined}"
                    IconBrush="{atom:SharedTokenResource ColorPrimary}" />

<atom:IconButton Width="42" Height="36" IconWidth="20" IconHeight="20"
                 Icon="{icons:AntDesignIconProvider SearchOutlined}"
                 AutomationProperties.Name="Search orders"
                 ToolTip.Tip="Search orders" />
```

`IconPresenter.Width` 与 `Height` 为图形提供布局空间。`IconButton` 可单独设置按钮的大小和内部图标尺寸，适合让较小的图形拥有充足的点击区域。图标按钮的 `AutomationProperties.Name` 用动作命名。鼠标悬停可查看提示，键盘用户可以 Tab 聚焦并用空格执行同一个动作。示例的搜索次数会更新，自动化节点的名称为 `Search orders`。 [图标呈现的三种入口](../controls/text-and-images/icons.md) · [图标按钮](../controls/buttons-and-commands/icon-buttons.md)
