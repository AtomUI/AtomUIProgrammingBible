---
title: 日历
---

## 13.4 日历

用 `Calendar` 展示整月计划，用 `LunarCalendar` 在公历日期下面补充农历、传统节日或节气。两者都以公历 `Value` 表示当前日期。`Mode` 决定浏览日期还是月份，`Presentation` 控制正文采用完整布局或紧凑布局。

```xml
<atom:Calendar x:Name="Solar" Presentation="Content" Value="2026-02-17" />
<atom:LunarCalendar x:Name="Lunar" Presentation="Content" Value="2026-02-17"
                    IsTraditionalFestivalVisible="True" IsSolarTermVisible="True"
                    HolidayDisplayMode="Disabled" />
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

`IsTraditionalFestivalVisible` 和 `IsSolarTermVisible` 控制内置节日与节气的呈现。需要显示项目使用的假日、休息日或调休数据时，将 `ILunarCalendarHolidayProvider` 实例交给 `HolidayProvider`。`HolidayDisplayMode` 选 `MarkerOnly` 可保留农历次行，选 `NameAndMarker` 优先显示假日名称。`Disabled` 会跳过提供程序查询。 [Calendar 契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/data-display/calendar/overview.md) · [LunarCalendar 农历设计](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/data-display/calendar/lunar-calendar-design.md)

![两个日历同时显示同一个月份的选中日，左侧日格带 Audit 标记，右侧带农历次级信息](./images/calendar-and-lunar-cells.webp)

### 给跨月盘点标出起止日期

用 `CalendarRangeBar` 给一段日期加上连续标记。将上方 `Solar` 的自闭合标签展开，在里面放入以下集合。`Presentation="Content"` 和 `Mode="Month"` 同时满足时才绘制范围条。起止日都算在内，日格里已有的 Audit 标记和当前选中日仍然独立。

```xml
<atom:Calendar.RangeBars>
    <atom:CalendarRangeBar StartDate="2026-02-26" EndDate="2026-03-03"
                           Label="Stocktake" Background="{atom:SharedTokenResource ColorPrimary}" />
</atom:Calendar.RangeBars>
```

从两个日历均显示 2026 年 2 月的初始状态开始，查看左侧二月的 26–28 日以及下一行的 1–3 日。点 **Show March**，左侧选中 3 月 2 日，蓝色盘点条仍在 3 日结束，右侧保留原日期（初始为 2 月 17 日）。点 **Show February** 恢复 2 月 17 日。也可切到 Year 观察范围条隐藏，再切回 Month。

![三月视图中蓝色盘点条覆盖一日至三日，选中二日，右边的农历日历仍显示二月](./images/calendar-march-stocktake.webp)

按钮通过代码设置 `Solar.Value`。需要同时跟踪代码赋值和界面选日时，像 `MainView.axaml.cs` 一样观察属性变化，在 `ShowState` 里读取 `Solar.Value`。只订阅用户选日事件会错过按钮引起的赋值。

```csharp
Solar.PropertyChanged += (_, change) =>
{
    if (change.Property == AtomUI.Desktop.Controls.Calendar.ValueProperty)
    {
        ShowState();
    }
};
```

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Calendar_Month" height="545" source="true" />
