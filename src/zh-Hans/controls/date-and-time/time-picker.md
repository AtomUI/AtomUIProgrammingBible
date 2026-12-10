---
title: 时间选择器
---

## 13.3 时间选择器

为当日提货选一个时刻时，用 `TimePicker`。需要指定可接单的起止时刻时，用 `RangeTimePicker`。前者把提交值写到 `SelectedTime`，后者写到 `RangeStartSelectedTime` 与 `RangeEndSelectedTime`，三项都是 `TimeSpan?`。

```xml
<atom:TimePicker ClockIdentifier="HourClock24" MinuteIncrement="15"
                 IsNeedConfirm="True" />
<atom:RangeTimePicker ClockIdentifier="HourClock12" MinuteIncrement="30"
                      IsNeedConfirm="True" />
```

| 成员 | 如何使用 |
| --- | --- |
| `ClockIdentifier` | 选择 24 小时制或带 AM、PM 的 12 小时制。改变显示方式时，业务层仍读取同一个时间类型。 |
| `MinuteIncrement`、`SecondIncrement` | 指定面板中分钟与秒的候选步进。例如 15 分钟步进给出 00、15、30、45。 |
| `IsNeedConfirm` | 显式确认时，列选择先更新候选；OK 或有效的 Enter 才提交。 |

打开左边的选择器，将 09:00 改到 09:15 并确认。在右边打开结束端，将 03:00 PM 改到 03:30 PM。把指针移出候选列，输入框显示当前候选，底部仍读出已确认的 15:00。点 OK 后底部更新为 15:30。保留原来的开始时间，再确认一次完成本次区间编辑。

把 `TimeSpan` 与选定业务日期组装成订单时间。对于跨日窗口，在保存时明确结束端属于哪一天，并按业务规则校验。 [时间选择器契约](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/controls/desktop/data-entry/time-picker/overview.md)

![24 小时制单点和 12 小时制时间范围并排展示，并标出各自的分钟步进](./images/time-picker-intervals.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TimePicker_Intervals" height="535" source="true" />
