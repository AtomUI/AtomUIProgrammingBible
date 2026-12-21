---
title: 时间选择器
---

## 13.3 时间选择器

为当日提货选一个时刻时，用 `TimePicker`。需要指定可接单的起止时刻时，用 `RangeTimePicker`。单值 `SelectedTime` 为 `TimeOnly?`。区间 `SelectedRange` 为 `TimeRange?`，只有两端都存在才有值。要在用户只填了一端时保留草稿，分别读 `StartTime` 和 `EndTime`。

`TimeViewCell` 是小时、分钟或秒列中的单个候选。选中某个单元格后先看候选时间，再按确认并读绑定值。列滚动到某个位置本身不能作为提交依据。

```xml
<atom:TimePicker ClockIdentifier="HourClock24" MinuteIncrement="15"
                 IsConfirmationRequired="True" />
<atom:RangeTimePicker ClockIdentifier="HourClock12" MinuteIncrement="30"
                      IsConfirmationRequired="True" />
```

| 成员 | 如何使用 |
| --- | --- |
| `ClockIdentifier` | 选择 24 小时制或带 AM、PM 的 12 小时制。改变显示方式时，业务层仍读取同一个时间类型。 |
| `MinuteIncrement`、`SecondIncrement` | 指定面板中分钟与秒的候选步进。例如 15 分钟步进给出 00、15、30、45。 |
| `IsConfirmationRequired` | 显式确认时，列选择先更新候选；OK 或有效的 Enter 才提交。 |

给上面的控件依次加上 `x:Name="Pickup"`、`x:Name="Window"`，在视图构造函数的 `InitializeComponent()` 之后设置初值。

```csharp
Pickup.SelectedTime = new TimeOnly(9, 0);
Window.SelectedRange = new TimeRange(new TimeOnly(13, 0), new TimeOnly(15, 0));
```

打开左边的选择器，将 09:00 改到 09:15 并确认。在右边打开结束端，将 03:00 PM 改到 03:30 PM。把指针移出候选列，输入框显示当前候选，底部仍读出已确认的 15:00。点 OK 后底部更新为 15:30。若弹层转到另一端，保留原来的开始时刻并确认。

把 `TimeOnly` 与业务日期组合，例如 `day.ToDateTime(time)`。只有允许跨夜时才开启 `IsAllowOvernight`，此时早于起点的结束时刻表示次日。对于跨日窗口，在保存时明确结束端属于哪一天，并按业务规则校验。 [时间选择器契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/data-entry/time-picker/overview.md)

![24 小时制单点和 12 小时制时间范围并排展示，并标出各自的分钟步进](./images/time-picker-intervals.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TimePicker_Intervals" height="535" source="true" />
