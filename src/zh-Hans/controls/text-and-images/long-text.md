---
title: 长文本
---

## 17.2 长文本

单行仓库指令经常超过侧栏的可用宽度。可用滚动标签 `MarqueeLabel` 逐步展示内容，也可让文本保持静止，显示省略号，并用溢出提示 `OverflowTip` 在悬停时展示全文。

下面把同一条指令放入两个 200 DIP 宽的控件。用 `ClipToBounds` 保持滚动区域的边界，`ScrollSpeed="64"` 表示每秒移动 64 DIP。`StartDelay` 控制首次等待，`RepeatSpacing` 设定两次滚动内容之间的间隔。下方的 `TextTrimming` 负责省略显示，`OverflowTip` 根据可用宽度决定是否提供提示。

```xml
<atom:MarqueeLabel x:Name="Marquee" Width="200" ClipToBounds="True"
                   Text="Warehouse 4 - Dock B - Confirm seal before loading"
                   ScrollSpeed="64" StartDelay="0:0:0.3" />
<atom:TextBlock x:Name="Clipped" Width="200" Background="Transparent"
                Text="Warehouse 4 - Dock B - Confirm seal before loading"
                TextTrimming="CharacterEllipsis" TextWrapping="NoWrap"
                atom:OverflowTip.IsEnabled="True" atom:OverflowTip.ShowDelay="250"
                atom:OverflowTip.Placement="Right" />
```

示例只改变两个文本视口的宽度，便于对照同一内容。当宽度足以显示全文时，滚动标签静止，溢出提示关闭。若目标控件无法直接提供文本，可用 `OverflowTip.Text` 给出参与测量和显示的全文。需要静态呈现时，可以关闭 `MarqueeLabel.IsMotionEnabled`，并给用户保留取得完整指令的入口。

![窄宽度下滚动标签只显示指令的一段，下方截断文本的悬停提示显示完整指令](./images/long-text-overflow.webp)

### 在线操作

在 200 DIP 状态下看上方文字移动，再悬停下方截断行。把指针移开，点击 **Widen text**，重新悬停下方文本。400 DIP 状态下两行显示完整指令，悬停时无需提示。点击 **Narrow text** 可重放。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Text_Overflow" height="360" source="true" />
