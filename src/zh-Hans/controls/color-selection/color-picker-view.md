---
title: 内嵌面板与色板
---

## 14.2 内嵌面板与色板

属性区常驻的颜色编辑器可以直接使用 `ColorPickerView` 和 `GradientColorPickerView`。纯色 View 的 `Value` 是 `Color`，渐变 View 的 `Value` 是 `LinearGradientBrush?`。两者使用与弹层版本同一套可选包和 Ant Design 注册。只读展示渐变时显式指定 `Mode=OneWay`，以免面板编辑写回源对象。`SpectrumAxes` 选择色谱坐标轴，`IsClearButtonEnabled` 控制清除按钮。 [接入可选包](./index.md)

```xml
<atom:ColorPickerView x:Name="SolidEditor" Format="Hex"
                      IsPaletteGroupEnabled="True" />
<atom:GradientColorPickerView x:Name="GradientEditor" Format="Hex"
                              IsPaletteGroupEnabled="True" />
```

把一组常用颜色交给 `PaletteGroup`。每个 `ColorPickerPalette` 给出分组名称、初始展开状态和颜色顺序。编辑渐变时，点色板会改变当前停靠点的颜色。

```csharp
Color[] brandColors =
[
    Color.Parse("#1677FF"), Color.Parse("#FA8C16"),
    Color.Parse("#13C2C2"), Color.Parse("#722ED1"),
];
SolidEditor.PaletteGroup = [new ColorPickerPalette("Brand colors", true, brandColors)];
GradientEditor.PaletteGroup = [new ColorPickerPalette("Brand colors", true, brandColors)];
```

宿主可以监听 `ColorPickerView.ValueChanged` 和 `GradientColorPickerView.GradientValueChanged` 更新草稿。示例把提交时机放在属性区自己的 Apply badge colors 按钮上。保存渐变时，复制画刷的端点、透明度、扩散模式和每个停靠点的值，使下一轮编辑中的对象变化与已应用预览独立。

在左边用第二个色块试选琥珀色。右边先点渐变条上的中间停靠点，再从色板挑色。核对 Draft 与 Applied 的读数，点 Apply badge colors 后检查两条已应用的色条。重新点击色板，从下一次草稿观察已应用预览仍保留前一次提交值。

![属性面板同时显示纯色、渐变编辑器和品牌色板，下方显示已应用的两条预览](./images/embedded-color-editors.webp)

[ColorPickerView 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls.ColorPicker/ColorView/ColorPickerView.cs) · [GradientColorPickerView 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls.ColorPicker/ColorView/GradientColorPickerView.cs)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ColorPicker_Inline" height="594" source="true" />
