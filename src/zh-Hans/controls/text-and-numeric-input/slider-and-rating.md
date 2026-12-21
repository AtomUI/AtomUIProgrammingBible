---
title: 滑块与评分
---

## 11.7 滑块与评分

用户要在范围内调整优先级时，用桌面包的 `AtomUI.Desktop.Controls.Slider`。用星级评价时，使用 `Rate`，根据需要开启半星或只读展示。

拖动时，`SliderThumb` 报告位移，`SliderTrack` 将指针位置与取值范围关联。核对拖动过程是否回写时，观察滑块的值和绑定源，避免从把手所在像素反推提交时机。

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

`Marks` 用于显示命名刻度，`TickFrequency` 与 `IsSnapToTickEnabled` 决定步进和吸附方式。`DragValueUpdateMode` 选择写入时机。`Continuous` 随拖动写入，`OnRelease` 只在正常松开时写入，`Manual` 只提供候选。需要预览时监听 `DragPreviewChanged`，结束时检查 `IsCanceled` 再决定是否保存。

评分启用 `IsAllowHalf` 后可以选择半颗星，`ValueChanged` 对应已更新的分值。`Rate.Value` 和 `DefaultValue` 都允许为空。用 `null` 表示未评，`0` 表示用户给出零分。悬停值以星数计算，清除评分仍由 `Rate.IsAllowClear` 控制。 [Slider 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Slider/Slider.cs) · [评分基类](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Rate/AbstractRate.cs)

在示例中拖动或用方向键切换优先级，检查读数沿 20 的刻度变化。点可编辑评分的一颗星的左半边，核对半星值，再点只读参考评分验证其展示值保持 4。

![滑块显示标注刻度和优先级，评分区显示半星输入及只读参考](./images/slider-and-rating-steps.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="SliderAndRate_Value" height="365" source="true" />
