---
title: 滑块与评分
---

## 11.7 滑块与评分

用户要在范围内调整优先级时，用桌面包的 `AtomUI.Desktop.Controls.Slider`。用星级评价时，使用 `Rate`，根据需要开启半星或只读展示。

```xml
<atom:Slider x:Name="Priority" Minimum="0" Maximum="100" Value="40"
             TickFrequency="20" IsSnapToTickEnabled="True" />

<atom:Rate Count="5" Value="2.5" IsAllowHalf="True" />
<atom:Rate Count="5" Value="4" IsReadOnly="True" />
```

```csharp
Priority.Marks = [new SliderMark("0", 0), new SliderMark("20", 20),
                  new SliderMark("40", 40), new SliderMark("60", 60),
                  new SliderMark("80", 80), new SliderMark("100", 100)];
```

`Marks` 用于显示命名刻度，`TickFrequency` 与 `IsSnapToTickEnabled` 决定步进和吸附方式。查询或保存时读取 `Value`。评分启用 `IsAllowHalf` 后可以选择半颗星，`ValueChanged` 对应已更新的分值。Hover 反馈可用于预览分值，读数应区分预览与已选中状态。 [Slider 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Desktop.Controls/Slider/Slider.cs) · [评分基类](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Controls/Rate/AbstractRate.cs)

在示例中拖动或用方向键切换优先级，检查读数沿 20 的刻度变化。点可编辑评分的一颗星的左半边，核对半星值，再点只读参考评分验证其展示值保持 4。

![滑块显示标注刻度和优先级，评分区显示半星输入及只读参考](./images/slider-and-rating-steps.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="SliderAndRate_Value" height="365" source="true" />
