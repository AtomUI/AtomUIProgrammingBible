---
title: 远端数据源
---

## 20.7 远端数据源

用 180 条合成订单模拟远端结果。让 `IDataGridSource` 先声明字段和支持的查询，再用 `FetchAsync` 返回当前请求的区间。检查取数日志时同时看范围、查询修订和返回顺序，尤其留意在滚动期间切换筛选的情况。

| 契约 | 含义 |
| --- | --- |
| `Schema` | 声明项类型、字段、支持的排序和过滤能力及最大范围长度。 |
| `DataGridFetchRequest` | 包含查询、可选页窗口、组展开状态、区间以及期望的快照。 |
| `DataGridRangeResult` | 返回起点、按序排列的行或组头、总数及快照标识。 |
| `Invalidated` | 源数据变化时通知表格重新取数，不再沿用旧快照。 |

连续滚动时，表格会预取覆盖视口的一段数据。`Range.StartIndex` 从 0 开始，`Count` 是请求的条目数。范围按有序结果解释，分组时包含组头。启用分页后，结果先受页窗口限定，范围再在该窗口内取数。总数据数与当前可呈现条目数分别报告。

```csharp
public async ValueTask<DataGridRangeResult> FetchAsync(
    DataGridFetchRequest request,
    CancellationToken cancellationToken)
{
    await Task.Delay(160, cancellationToken);
    return await _store.FetchAsync(request, cancellationToken);
}
```

这是示例的普通读取路径，`_store` 用同一范围契约模拟服务端排序、过滤和分页。实际适配器可将请求转发给服务。让服务用稳定顺序和快照响应，源数据改变时通过 `Invalidated` 或快照过期让表格重新建立视口。

### 对照迟到的响应

示例还能故意停住一次旧读请求。在旧请求等待期间提交新查询，新请求仍可完成。随后放行旧响应，当前表格应继续使用新查询。应用可相应核对 `QueryRevision`、`AppliedQuery` 和结果行的身份。

![连续滚动后表格展示较后面的记录，请求与回复行显示对应的范围起点和数量](./images/datagrid-range-fetch.webp)

### 在线操作

1. 保留 **All orders**，滚动到较后面的订单。观察视口外的新范围被请求，回复的起点和数量也更新。
2. 点击 **Ready newest**，核对 Ready 的 90 条结果及首行。开启分页时检查请求带页偏移，再关闭分页回到连续滚动。
3. 点击 **Hold old reply** 后马上点 **Ready newest**。等待新结果，再点击 **Release old reply**。回复行会记录旧响应返回，当前查询和首行仍保持为新结果。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_RangeQuery" height="555" source="true" />
