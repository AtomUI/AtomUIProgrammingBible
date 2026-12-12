---
title: 时间线
---

## 18.8 时间线

用 `Timeline` 将接单、验封和装货排成事件序列。控件按项目顺序展示，应用可在绑定前按业务发生时间整理数据。每个 `TimelineItem` 用 `Label` 表示时间，用 `Content` 描述发生的事，用 `IndicatorColor` 或 `IndicatorIcon` 强调状态。

```xml
<atom:Timeline Mode="Start">
    <atom:TimelineItem Label="09:10" Content="Order received" IndicatorColor="#16835e" />
    <atom:TimelineItem Label="09:24" Content="Seal verified" IndicatorColor="#16835e" />
    <atom:TimelineItem Label="09:40" Content="Awaiting loading" IndicatorColor="#2878d0"
                       IndicatorIcon="{antdicons:AntDesignIconProvider ClockCircleOutlined}" />
</atom:Timeline>
```

`Mode` 决定内容位于轴线的哪一侧。垂直时间线的 `Start` 模式把内容放到节点右侧，`End` 放到左侧，`Alternate` 交替放置。也可以用 `Orientation="Horizontal"` 横排事件。更新节点状态时同时改内容和颜色，便于用户直接读出业务变化。

![三条派送事件按时间排列，最后一个节点显示等待装货](./images/timeline-event-states.webp)

### 在线操作

从顶部读到接单、验封和等待装货。点击 **Mark loaded**，最后一个节点改为 **Parcel loaded**，颜色随状态变化。点击 **Change alignment**，三条事件在时间轴两侧交替排列。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Timeline_Events" height="400" source="true" />
