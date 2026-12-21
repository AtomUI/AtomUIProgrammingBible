---
title: 查询
---

## 20.3 查询

用 `DataGridQuery` 描述同一次排序、过滤与分组。示例的 **Ready newest** 仅保留 Ready 订单，并按日期降序。**Group by status** 提交一个按状态分组的查询。查询条件通过数据源注册的稳定字段 ID 表达。

```csharp
var readyNewest = new DataGridQuery(
    [new DataGridSort(OrderRow.DateField, DataGridSortDirection.Descending)],
    [new DataGridFilter(OrderRow.StatusField, OrderRow.EqualStatus,
        [DataGridScalar.FromString("Ready")])],
    []);
Orders.Query = readyNewest;
```

表头筛选也可以由代码控制。对支持此条件的字段使用 `Orders.SetFilter(fieldId, values)`，清除时调用 `Orders.ClearFilter(fieldId)`。列的 `FilterValues` 只读。需要自定义匹配时使用 `FilterEvaluator`，处理筛选事件时读取 `DataGridColumnFilterEventArgs`。如果要同时更换排序和分组，像上例一样一次提交完整查询。

表格的 `Query` 是正在请求的查询，`AppliedQuery` 是当前已应用到表格的数据所对应的查询。可监听 `QueryChanged` 记录新的查询意图，再用 `AppliedQuery` 和 `LoadState` 辨认数据是否已换成结果。构造新查询时也可用 `WithSorts`、`WithFilters` 或 `WithGroups` 保留其余条件。

| 设置 | 数据源处理 |
| --- | --- |
| `DataGridSort` | 按字段和方向排列结果，同一查询下应落实稳定顺序。 |
| `DataGridFilter` | 用字段支持的操作符比较 `DataGridScalar`，示例注册 `status-equals`。 |
| `DataGridGroup` | 用字段及方向创建组头和分组行，同一字段只在分组或普通排序中定义一次。 |
| `PageSize` | 控制分页窗口大小。页请求随取数请求传递，排序、过滤和分组保留在 Query 中。 |

样例按 180 条合成订单执行查询。点击 **Ready newest** 后，状态显示 **Ready / newest first**，结果共 90 行，第一笔为 `ORD-1179`。再开启分页，核对请求出现页偏移。切到 **Group by status** 后，检查组头与记录状态相符。

![表格显示已应用的 Ready 条件和最新日期优先的实际结果，下面列出取数请求](./images/datagrid-query-result.webp)

在[远端数据源](./remote-source.md)文末打开共用示例，可对照查询变化、分页与视口取数的实际记录。
