---
title: 分页
---

## 10.6 分页

列表数据较多时，用 `AtomUI.Desktop.Controls.Pagination` 展示页码和每页条数，空间紧张时用 `SimplePagination` 提供前后翻页和页码输入。分页器会计算有效页码，当前页内容由应用从查询结果填入。

```xml
<atom:Pagination x:Name="Full" Total="47" PageSize="10"
                 IsShowSizeChanger="True" IsTotalInfoVisible="True"
                 CurrentPageChanged="OnPageChanged" />
<atom:SimplePagination x:Name="Simple" Total="47" PageSize="10" IsReadOnly="False"
                       CurrentPageChanged="OnPageChanged" />
```

| 成员 | 含义 |
| --- | --- |
| `Total` | 当前筛选条件下的记录总数。数据为零时页数为 0，控件保留页码 1 的初始值。 |
| `CurrentPage`、`PageSize` | 页码从 1 计数，默认每页 10。总数或每页条数改变后，控件把页码限制在新的有效范围。 |
| `CurrentPageChanged` | 只报告初始化后的变化。首次显示要主动读取当前条件并加载。事件的 `PageIndex`、`PageSize` 和 `TotalPages` 是此轮有效条件。 |
| `SimplePagination.IsReadOnly` | 默认 `true`，保留前后页按钮。需编辑页码时显式设为 `false`。 |

案例给两个分页器接入同一组 47 条订单，订阅后主动调用 `ShowResults(1, 10)`。`RangeStart` 从 1 开始，`TotalInfoFormat` 控制总数文案。取得本轮有效条件后，用 `(PageIndex - 1) * PageSize` 确定跳过条数，再取一页。例子在回填另一个分页控件时拦住同步引发的重复回调，同一条件只跑一次查询。真实远端应用还需确保旧请求的迟到结果不覆盖新页。 [分页基类源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Pagination/AbstractPagination.cs) · [订单查询](../../order-workbench/order-query.md)

先在每页 10 条时翻到第 5 页，观察 41–47 行。再把每页条数改为 20，确认页码有效且实际返回范围同步更新。用精简分页输入过大的页码后确认，检查显示的最终页码和查询结果。

![标准分页显示每页条数与页码，精简分页同步显示本轮查询页和结果范围](./images/pagination-modes.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Pagination_PageAndSize" height="390" source="true" />
