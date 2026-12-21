---
title: 纯色与渐变
---

## 14.1 纯色与渐变

用 `ColorPicker` 选择单一颜色，读取 `Color?` 类型的 `Value`。用 `GradientColorPicker` 编辑线性渐变，读取 `LinearGradientBrush?` 类型的 `Value`。渐变的色标由颜色与 `Offset` 组成，画刷还保存渐变的起点和终点。

```xml
<atom:ColorPicker x:Name="Solid" Format="Hex" IsNeedConfirm="True" />
<atom:GradientColorPicker x:Name="Gradient" IsTextVisible="True"
                          IsNeedConfirm="True" />
```

```csharp
Solid.Value = Color.Parse("#1677FF");
Solid.IsTextVisible = true;
Gradient.Value = new LinearGradientBrush
{
    StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
    EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
    GradientStops =
    [
        new GradientStop(Color.Parse("#1677FF"), 0),
        new GradientStop(Color.Parse("#13C2C2"), 0.5),
        new GradientStop(Color.Parse("#722ED1"), 1),
    ],
};
```

### 选择纯色并读取结果

`Format` 决定颜色的输入及显示表示，如 `Hex`、`Rgba` 或 `Hsva`。应用仍从 `Value` 读颜色，可按需要再转换成自己的存储格式。`IsTextVisible` 开启触发按钮上的颜色读数。

本例启用 `IsNeedConfirm`。从蓝色开始，点开纯色选择器，在 Brand colors 中试选第二个色块。面板预览会改变，下方的 Committed solid 仍是上一笔提交。按取消可丢弃这次编辑。重新打开后，在 HEX 输入框键入 `#FA8C16` 并确认，检查纯色条和提交读数。点击 Toggle HEX / RGB 时，按钮可以把同一颜色显示成 `rgba(250, 140, 22, 1.00)`。

![纯色弹层试选琥珀色，底部已提交色条与读数仍为原来的蓝色](./images/solid-color-picker.webp)

### 编辑渐变停靠点

点开右侧渐变，将 50% 的中间停靠点拖到约三分之二处，再从同一色板挑选琥珀色。确认后从 `GradientStops` 读取各点的位置和颜色。示例用百分比显示 `Offset`，下图的中间点停在 66%。点击 Reset colors 会恢复原来的三点渐变。

![渐变的三个停靠点按其位置组成预览，确认后下方列出实际偏移和颜色](./images/gradient-color-picker.webp)

纯色和渐变选择器的 `TextFormatter` 都是实例属性。前者接收 `Color` 和 `ColorFormat`，后者接收 `LinearGradientBrush` 和 `ColorFormat`。格式切换后先核对显示文字，再看实际色值。

两种选择器都可用 `IsNeedConfirm` 控制是否必须确认。开启时，取消或离开弹层丢弃未确认的候选，`ValueChanged` 或 `GradientValueChanged` 只随已提交值改变而触发。透明色仍是有效的颜色，`null` 表示空值。 [确认与取消契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/data-entry/color-picker/confirmation-design.md)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ColorPicker_Gradient" height="616" source="true" />
