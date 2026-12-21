---
title: 附录 A　包与注册
---

从[已能启动的桌面工程](../get-started/installation.md)出发，先决定宿主、设计语言和实际用到的可选控件，再看注册代码。下表按 AtomUI 6.4.0-preview.1、Avalonia 12.2.2、Ant Design 和 `net10.0` 编写。配套的 Browser 示例使用 `net11.0-browser` 和 `Avalonia.Browser`，构建时需要 .NET 11 SDK 和 `wasm-tools` 工作负载。

## 按控件查包

| 使用场景 | NuGet 入口 | 控件登记与 Ant Design 取值 | 最小示例 |
| --- | --- | --- | --- |
| 通用控件 | `AtomUI.Controls.Themes.AntDesign` | `UseCommonControls()` 与 `AddCommonControls()` | [4.3 包注册](../fundamentals/startup-and-registration.md) |
| 桌面主控件，含通用控件 | `AtomUI.Desktop.Controls.Themes.AntDesign` | `UseDesktopControls()` 与 `AddDesktopControls()` | [2.3 启用 AtomUI](../get-started/first-application.md) |
| 数据表格 | `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `UseDesktopDataGrid()` 与 `AddDesktopDataGrid()` | [20.1 基础表格](../controls/data-grid/basic.md) |
| 颜色与渐变 | `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `UseDesktopColorPicker()` 与 `AddDesktopColorPicker()` | [14.1 纯色与渐变](../controls/color-selection/color-picker.md) |
| 补充桌面能力 | `AtomUI.Desktop.Controls.Extras` | 在桌面主包基础上调用 `UseDesktopExtras()`。沿用主包取值。 | [4.3 包注册](../fundamentals/startup-and-registration.md) |
| 图标 | `AtomUI.Icons.AntDesign` | 按图标提供器和字形名引用 | [17.3 图标](../controls/text-and-images/icons.md) |
| 英文字体 | `AtomUI.Fonts.AlibabaSans` 6.3.2 | 在 `AppBuilder` 调用 `WithFontAlibabaSans()` | [28.1 字体注册与回退](../theming-and-localization/fonts-and-icons.md) |
| 中文回退字体 | `AtomUI.Fonts.AlibabaPuHuiTi` 6.3.2 | 在 `AppBuilder` 调用 `WithFontAlibabaPuHuiTi()` | [28.1 字体注册与回退](../theming-and-localization/fonts-and-icons.md) |

桌面主包已覆盖通用控件。桌面应用通常从桌面取值包开始，按需添加表格或颜色选择器。只引入运行时控件包时，还要核对所选语言对应的取值包是否在实际还原结果中。

## 在一个应用中注册多个包

若已有入门项目，保留生成器的 `PrivateAssets="all"`，只添加尚未安装的包。编译时检查应用和自定义包都解析到同一版生成器。

在应用项目目录添加实际需要的包。使用中央包管理时，版本号写入 `Directory.Packages.props`，项目文件保留包名。

```sh
dotnet add package AtomUI.Generator --version 6.4.0-preview.1
dotnet add package AtomUI.Desktop.Controls.Themes.AntDesign --version 6.4.0-preview.1
dotnet add package AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign --version 6.4.0-preview.1
dotnet add package AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign --version 6.4.0-preview.1
dotnet add package AtomUI.Fonts.AlibabaSans --version 6.3.2
dotnet list package --include-transitive
```

下面的 `app` 是已经配置宿主的 `AppBuilder`。将这些调用放在启动生命周期之前。已有 `UseAtomUI` 回调时，把配置合并到同一处。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;

app.WithFontAlibabaSans().UseAtomUI(builder =>
{
    builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
    builder.UseDesktopControls();
    builder.UseDesktopDataGrid();
    builder.UseDesktopColorPicker();
    builder.UseAntDesign(language => language
        .AddDesktopControls()
        .AddDesktopDataGrid()
        .AddDesktopColorPicker());
});
```

AXAML 的默认命名空间使用 `https://github.com/avaloniaui`，另声明 `xmlns:atom="https://atomui.net"`。例如 `<atom:Button Content="Save" />`。常用桌面类型、DataGrid 和 ColorPicker 的 C# 命名空间都是 `AtomUI.Desktop.Controls`，程序集由包名区分。通用控件多在 `AtomUI.Controls`，数据结构也可能由 `AtomUI.Controls.Shared` 提供。按具体类型查[控件索引](./control-index.md)。

## 改用其他设计语言

| 设计语言 | 语言包 | 桌面取值包 | 配置入口 |
| --- | --- | --- | --- |
| Ant Design | `AtomUI.DesignLanguages.AntDesign` | `AtomUI.Desktop.Controls.Themes.AntDesign` | `UseAntDesign` |
| PrimeNG | `AtomUI.DesignLanguages.PrimeNG` | `AtomUI.Desktop.Controls.Themes.PrimeNG` | `UsePrimeNG` |
| Shadcn | `AtomUI.DesignLanguages.Shadcn` | `AtomUI.Desktop.Controls.Themes.Shadcn` | `UseShadcn` |

将上例的两个 Ant Design 命名空间、取值包后缀和配置入口一起替换。选用表格或颜色包时，同样改为对应语言的后缀。运行时切换前须为每种目标语言配置实际使用的控件。参见 [24.2 启用设计语言](../theming-and-localization/design-languages.md)。

## 验证入口

先运行一个主按钮，再分别显示带一行数据的表格和颜色选择器。确认点击、选择和语言切换后外观仍正确。启动正常而发布版缺少资源时，按[发布与裁剪](../extensions-and-deployment/deployment-and-trimming.md)核对实际制品。自有控件包需要生成登记时，参照 [33.3 取值与注册](../extensions-and-deployment/custom-control-package.md) 配置 `AtomUI.Generator`。
