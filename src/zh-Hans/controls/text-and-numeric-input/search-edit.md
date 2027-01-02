---
title: 搜索框
---

## 11.2 搜索框

用桌面包的 `AtomUI.Desktop.Controls.SearchEdit` 把关键词编辑和提交放在同一处。控件发出 `SearchRequested`，应用读取事件中的 `Query`、`Trigger`，再请求数据。

```xml
<atom:SearchEdit SearchButtonStyle="Primary" SearchButtonContent="Search"
                 IsClearButtonEnabled="True" SearchRequested="RunSearch" />
```

| 状态或成员 | 如何处理 |
| --- | --- |
| 编辑关键词 | 等待确认时，文本可变化，应用按自己的策略决定是否启动查询。 |
| `SearchRequested` | 搜索按钮触发时 `Trigger` 为 Button。默认允许 Enter，键盘触发时为 EnterKey。 |
| `IsOperating` | 为 `true` 时显示正在执行，并阻止控件重复发出搜索事件。远端调用完成后应在正确请求的生命周期中解除。 |
| 清空 | 控件更新输入文本。示例检测到空文本后清除结果区，并保持原请求计数。 |

这节单独使用三条英文搜索样本，其中 `ORD-1001` 的商品是 `Packing tape`。它们与第 30 章工作台的数据分开。输入 `tape` 后先按 Enter，确认返回 `ORD-1001`，计数显示 `Requests: 1 / EnterKey`。再点击 **Search**，结果不变，计数更新为 `Requests: 2 / Button`。随后点击清除按钮，检查没有第三次请求，结果区显示 No active results。对于真实网络请求，应用还需避免旧结果覆盖已清空或较新的状态。 [SearchEdit 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Input/SearchEdit.cs) · [搜索事件参数](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/SearchRequestedEventArgs.cs)

![搜索框已清空，结果区没有活动数据，请求计数仍保留](./images/search-edit-cleared.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="SearchEdit_Requests" height="300" source="true" />
