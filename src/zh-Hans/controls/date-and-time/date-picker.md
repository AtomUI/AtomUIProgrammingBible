---
title: 日期选择器
---

## 13.1 日期选择器

用 `DatePicker` 选择一个日期，用 `RangeDatePicker` 输入一对起止日期。订单查询需要完整区间时，分别读 `RangeStartSelectedDate` 与 `RangeEndSelectedDate`，等两端都有值后再加入日期条件。

```xml
<atom:DatePicker PickerMode="Date" PickerDisplayDate="2026-12-01"
                 Format="yyyy-MM-dd" IsNeedConfirm="False" />
<atom:RangeDatePicker PickerMode="Date" PickerDisplayDate="2026-12-01"
                      Format="yyyy-MM-dd" IsShowTime="False" IsNeedConfirm="True" />
```

| 成员 | 如何使用 |
| --- | --- |
| `SelectedDateTime` | 单值选择器已提交的可空日期时间。 |
| `RangeStartSelectedDate`、`RangeEndSelectedDate` | 范围的两个独立端点。需要确认时，每次 OK 只确认当前端。 |
| `PickerDisplayDate` | 当前没有已选值时，指定打开后浏览的位置。 |
| `MinDate`、`MaxDate` | 约束可选择日期，包含两端边界。 |
| `PickerMode`、`Format` | 分别设置选择单位与输入显示格式。只需日期筛选时用 Date 单位。 |

### 确认日期后再筛订单

案例复用第 30 章的订单号和日期。三笔订单分别是 12 月 1 日的 ORD-1001、12 月 3 日的 ORD-1002，以及 12 月 8 日的 ORD-1003。 [订单样本](../../order-workbench/order-query.md)

1. 打开范围左端，在 2026 年 12 月选择 3 日。先看弹层里的候选，再看 Confirmed 和 Orders。点一次 OK 确认开始日，仍保留原查询结果。
2. 在结束端选择 8 日，点击 OK。核对区间为 12 月 3 日至 8 日。两端都计入，订单区保留 ORD-1002、ORD-1003。
3. 在重开弹层后试选日期，再按 Esc，可对照未确认候选与原确认值。点击 Clear range 清空两个端点，恢复三笔订单。

![开始日已确认，结束日 12 月 8 日仍是候选，订单区保留三笔订单](./images/range-date-pending.webp)

![开始日和结束日确认后，查询只显示 12 月 3 日与 8 日的两笔订单](./images/range-date-confirmed.webp)

如果使用键盘键入日期，输入须匹配 `Format`。Enter 可以确认有效文本或当前焦点格。查询条件可用 `DateOnly.FromDateTime` 转换为业务日期，再做包含边界的比较。 [日期选择器契约](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/controls/desktop/data-entry/date-picker/overview.md)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="RangeDatePicker_Confirm" height="700" source="true" />
