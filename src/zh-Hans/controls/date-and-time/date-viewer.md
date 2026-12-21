---
title: 内嵌日期面板
---

## 13.2 内嵌日期面板

希望日期网格一直留在排期页面上时，用 `DateViewer` 或 `RangeDateViewer`。它们直接承载日期交互，适合在侧栏选择提货日或在详情页内选择一段日期。需要把面板放进输入框的弹层时，参见 [日期选择器](./date-picker.md)。

```xml
<atom:DateViewer x:Name="Day" DisplayDate="2026-12-01"
                 FirstDayOfWeek="Monday" Presentation="Compact" />
<atom:RangeDateViewer x:Name="Window" DisplayDate="2026-12-01"
                      FirstDayOfWeek="Monday" Presentation="Compact" />
```

```csharp
Day.Value = new DateTime(2026, 12, 3);
Window.Value = new DateTimeRange(new DateTime(2026, 12, 5), new DateTime(2026, 12, 8));
Day.MaxDate = Window.MaxDate = new DateTime(2026, 12, 15);
```

`DisplayDate` 指定当前浏览日期。`Value` 分别是 `DateTime?` 和 `DateTimeRange?`，后者用 `Start`、`End` 表示端点。应用可以监听 `ValueChanged`，读到数据后更新提货摘要。用 `MinDate`、`MaxDate` 约束日期边界，用 `DisabledDate` 阻止额外的业务日期。若业务要求区间内每天都有空位，提交前再校验区间内的业务条件。

左侧初始是 3 日，右侧初始是 5 日至 8 日。左边点 10 日，右边依次选 9 日和 12 日，再尝试选择超出上限的 16 日，分别观察摘要。`FirstDayOfWeek` 控制周列起点，语言管理器的格式文化用于日期标题和周名。 [DateViewer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/DateViewer/DateViewer.cs) · [RangeDateViewer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/DateViewer/RangeDateViewer.cs)

![内嵌的单日与范围面板同时可操作，先后日期和有效边界可见](./images/embedded-date-viewers.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DateViewer_Inline" height="550" source="true" />
