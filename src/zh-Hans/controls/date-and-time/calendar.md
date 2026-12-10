---
title: 日历
---

## 13.4 日历

用 `Calendar` 展示整月计划，用 `LunarCalendar` 在公历日期下面补充农历、传统节日或节气。两者都以公历 `Value` 表示当前日期。`Mode` 决定浏览日期还是月份，`Fullscreen` 控制正文采用完整布局或紧凑布局。

```xml
<atom:Calendar x:Name="Solar" Value="2026-02-17" />
<atom:LunarCalendar x:Name="Lunar" Value="2026-02-17"
                    ShowTraditionalFestivals="True" ShowSolarTerms="True"
                    ShowHolidays="False" />
```

想给一个日格添上业务标记时，用 `CellTemplate` 并读取 `CalendarCellContext.Value`。示例保留日期数字，在 2 月 17 日的格子中附加 Audit。需要接管整块单元格的内容时，用 `FullCellTemplate`。

```csharp
var auditDay = new DateTime(2026, 2, 17);
Solar.CellTemplate = new FuncDataTemplate<CalendarCellContext>((cell, _) =>
    cell?.Value.Date == auditDay
        ? new Avalonia.Controls.TextBlock { Text = "Audit", FontSize = 11 }
        : null);
```

案例把两个控件放在同一公历月份，初始日期都为 2 月 17 日。左侧的 Audit 是应用添加的内容，右侧可用 `SelectedLunarDateInfo` 读取对应农历月日。试选另一天，再用年月入口切换月份，观察公历读数和农历投影如何更新。

`ShowTraditionalFestivals` 和 `ShowSolarTerms` 控制内置节日与节气的呈现。需要显示项目使用的假日、休息日或调休数据时，由应用实现 `HolidayProvider` 并开启 `ShowHolidays`。 [Calendar 契约](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/controls/desktop/data-display/calendar/overview.md) · [LunarCalendar 农历设计](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/controls/desktop/data-display/calendar/lunar-calendar-design.md)

![两个日历同时显示同一个月份的选中日，左侧日格带 Audit 标记，右侧带农历次级信息](./images/calendar-and-lunar-cells.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Calendar_Month" height="545" source="true" />
