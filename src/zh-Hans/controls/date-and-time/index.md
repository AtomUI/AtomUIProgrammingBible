---
title: 日期与时间
---

日期筛选允许只填开始日，提货时段却要求开始和结束都已确认。前者用可含部分端点的 `DateTimeRange`，后者用完整的 `TimeRange`。若只想浏览排期，可以把日期面板直接放进页面，不必为它增加输入框。

本章使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值，AXAML 使用 `xmlns:atom="https://atomui.net"`。日期与时间示例使用固定数据，方便比较操作前后的值。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 选择单日或确认起止日期后筛选订单 | [13.1 日期选择器](./date-picker.md) |
| 让日期网格始终显示在页面中 | [13.2 内嵌日期面板](./date-viewer.md) |
| 按时分秒或固定步进选时刻与时间窗口 | [13.3 时间选择器](./time-picker.md) |
| 浏览月份，在日格中展示业务内容和农历 | [13.4 日历](./calendar.md) |

查询字段只描述业务日期时，可在应用中把控件返回的日期转换为 `DateOnly`。仅描述营业时间时，保留 `TimeSpan`。需要提交带时区的预约时，在应用层合并日期、时段与时区，再转换为业务需要的类型。
