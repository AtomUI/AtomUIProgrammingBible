---
title: 颜色选择
---

给状态标签选择前景色，给卡片设置背景渐变，或在属性面板中提供固定色板时，先确定应用保存的是一个颜色还是一组渐变停靠点。再决定编辑器是随按钮弹出，还是一直显示在页面内。

| 读者任务 | 对应小节 |
| --- | --- |
| 用弹层选取纯色、调整渐变停靠点，再提交 | [14.1 纯色与渐变](./color-picker.md) |
| 把纯色、渐变编辑器和品牌色板嵌入属性面板 | [14.2 内嵌面板与色板](./color-picker-view.md) |

## 接入可选包

本章使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Ant Design。给项目添加控件包和配套设计语言取值包。

```sh
dotnet add package AtomUI.Desktop.Controls.ColorPicker --version 6.3.4
dotnet add package AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign --version 6.3.4
```

在现有 `UseAtomUI` 配置里注册两个入口。两个调用都会接上各自依赖的桌面控件和取值。

```csharp
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;

// 在 AppBuilder 的现有 UseAtomUI 回调中配置
builder.UseDesktopColorPicker();
builder.UseAntDesign(language => language.AddDesktopColorPicker());
```

AXAML 沿用 `xmlns:atom="https://atomui.net"`。Browser 与桌面宿主可共用这套控件和设计语言注册。 [启动与注册](../../fundamentals/startup-and-registration.md) · [ColorPicker 控件包](https://www.nuget.org/packages/AtomUI.Desktop.Controls.ColorPicker/6.3.4) · [Ant Design 取值包](https://www.nuget.org/packages/AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign/6.3.4)
