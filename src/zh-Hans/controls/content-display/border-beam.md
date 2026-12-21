---
title: 边框动效
---

## 18.9 边框动效

用 `BorderBeam` 提醒读者这张订单仍在审核。亮段停止或隐藏时，卡片内的「审核中」文字仍应保留。边框厚度与圆角使用继承属性。若编辑器在原集合中增删色标，用 `ColorStops.CollectionChanged` 观察变化，离开编辑器时解除订阅。

```xml
<atom:BorderBeam Duration="0:0:3" BeamSize="120">
    <atom:BorderBeam.ColorStops>
        <atom:BorderBeamColorStop Color="#1754eb" Percent="0" />
        <atom:BorderBeamColorStop Color="#08a293" Percent="100" />
    </atom:BorderBeam.ColorStops>
    <atom:Card Header="Order ORD-1001">
        <TextBlock Text="Packing review in progress" />
    </atom:Card>
</atom:BorderBeam>
```

`Card` 给动效提供边框几何。包装普通内容时，可以在 `BorderBeam` 上指定 `BorderThickness` 和 `CornerRadius`。若设置 `Outset` 把动效向外移，容器应留出绘制空间。静态边框可以用 `DashedBorder`，示例也用其派生控件 `PixelAlignedBorder` 与动效对照。

| 设置 | 表现 |
| --- | --- |
| `Duration` 为正值 | 亮段沿边框循环，一圈走完的时间由该值指定。 |
| `Duration` 为零 | 亮段停在边框上的固定位置。 |
| `IsMotionEnabled` 为 `False` | 边框动效隐藏，卡片内容继续显示。 |

`BeamSize` 指定亮段沿路径的长度，`Count` 指定同时出现的亮段数，`ColorStops` 指定渐变颜色及 0–100 的停点位置。

![移动亮段只出现在审核卡片的边缘，下方静态虚线边框用于对照](./images/border-beam-active.webp)

### 在线操作

观察亮段绕卡片边缘移动。点击 **Hold beam still**，保持亮段可见并停止移动。点击 **Resume beam** 重放。点击 **Hide beam** 后检查卡片正文和状态仍然可读。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="BorderBeam_States" height="405" source="true" />
