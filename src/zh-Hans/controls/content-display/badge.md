---
title: 徽标
---

## 18.5 徽标

用 `CountBadge` 标记队列数量，用 `DotBadge` 显示设备状态，用 `RibbonBadge` 在单据角落标出处理优先级。将被标记的控件放入徽标内部，徽标就能随目标一起布局。

```xml
<atom:CountBadge Count="3" OverflowCount="9" Offset="0,2">
    <TextBlock Text="Review queue" />
</atom:CountBadge>
<atom:DotBadge Status="Success" Offset="0,2">
    <TextBlock Text="Scanner online" />
</atom:DotBadge>
<atom:RibbonBadge Text="Priority">
    <atom:Card Header="Dispatch ORD-1001">
        <TextBlock Text="Handle at Dock B" />
    </atom:Card>
</atom:RibbonBadge>
```

| 控件 | 配置与显示 |
| --- | --- |
| `CountBadge` | `Count` 超过 `OverflowCount` 后显示上限加号。零值默认隐去，需要显示时设 `IsZeroVisible="True"`。 |
| `DotBadge` | 用 `Status` 选择预设状态色，`IsBadgeVisible` 控制是否请求显示，`IsEffectiveBadgeVisible` 反映实际可见性。圆点默认有描边，可用 `IsBordered="False"` 去掉。 |
| `RibbonBadge` | 将简短文字写入 `Text`，缎带贴在目标角落。内容宽度变化后检查缎带是否遮挡标题。 |

计数和圆点有锚定目标时，可以用 `Offset` 调整相对位置。若徽标伸出目标边缘，为它留出可见空间。重要状态同时用可读文字表示，方便用户区分仅凭颜色难以判断的情况。

![计数徽标显示 9+，状态点位于扫描器标记旁，Priority 缎带锚定派送卡片](./images/badge-count-dot-ribbon.webp)

### 在线操作

点击 **Cycle count**，原始队列数量从 3 到 12 再到 0，徽标依次显示 3、9+ 和隐藏。点击 **Toggle dot** 观察圆点消失与恢复。点击 **Resize card**，确认缎带仍锚定在相同卡片上。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Badge_Targets" height="430" source="true" />
