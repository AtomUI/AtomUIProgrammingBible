---
title: 提及输入
---

## 11.4 提及输入

在一段已有的审核备注中插入人员，用桌面包的 `AtomUI.Desktop.Controls.Mentions`。控件从光标附近识别触发字符和前缀，在候选确认后替换那一段文本，应用仍持有完整备注值。

```xml
<atom:Mentions x:Name="Note" PreferredLines="3" Value="Follow up with  today" />
```

```csharp
Note.TriggerPrefix = ["@"];
Note.OptionsSource =
[
    new MentionOption { Header = "Amy Chen", Value = "amy" },
    new MentionOption { Header = "Alex Reed", Value = "alex" },
];
```

`TriggerPrefix` 用于指定触发字符。候选显示 `Header`，写入时优先使用 `Value`。从已知人员集合选择时设 `OptionsSource`，按触发位置查询时，在 `Populating` 的事件参数上调用 `SetOptions`，传入 `IReadOnlyList<IMentionOption>` 或返回它的任务。`OptionsLoaded` 报告加载结果，`Populated` 的 `Options` 才是过滤后用于显示的列表。应用读取 `Mentions.Value` 可取得整个文本，而人员 ID 可由候选的值或业务映射提供。 [Mentions 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Mentions/Mentions.cs) · [MentionOption 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Mentions/MentionOption.cs)

在案例中把光标移到 with 和 today 之间的空位，输入 `@a`，观察 Amy Chen 和 Alex Reed。用方向键和 Enter 选择，检查前后的 Follow up with 和 today 保留，插入的是人员值。退出候选后仍可继续编辑其他部分。

![从备注中间输入触发符和前缀，候选出现在编辑位置附近](./images/mentions-suggestion.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Mentions_Trigger" height="360" source="true" />
