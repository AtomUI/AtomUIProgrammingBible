---
title: 行编辑
---

## 20.5 行编辑

沿用[基础表格](./basic.md)的订单。只开放名称列编辑，订单号继续作为稳定行键。用首行 `ORD-1001` 对照提交、取消和数据源拒绝三条路径。Browser 示例名称为 `Office supplies`，对应订单样本中的「办公耗材」。

### 让数据源接收提交

`IDataGridEditableSource` 在范围读取接口上提供提交、取消、添加和删除。需要本地编辑时，可在 `DataGridLocalSourceDescriptor` 中给字段设置 `setter`。用 `FieldId` 让列对应这个字段，并给用户放入 `DataGridOperationColumn`。

```csharp
var descriptor = DataGridLocalSourceDescriptor.For<OrderRow>(
        row => DataGridRowKey.FromString(row.OrderNumber))
    .Field(OrderRow.NumberField, row => row.OrderNumber)
    .Field(OrderRow.NameField, row => row.Name, setter: WriteName);
```

```xml
<atom:DataGridTextColumn Header="Name" Width="*" IsReadOnly="False"
                         FieldId="{x:Static local:OrderRow.NameField}" Binding="{Binding Name}" />
<atom:DataGridOperationColumn Header="Actions" Width="125" />
```

点击行的编辑按钮打开编辑器。行编辑期间修改的是编辑值，保存后由表格按行键和字段值调用数据源。取消时，数据源未提交的修改被丢弃。示例在 Browser 宿主中启用弹出层，并在 `RowEditEnding` 中拦截焦点移出表格引发的自动提交，让取消确认仍能处理原草稿。直接实现远端编辑时，`CommitAsync` 应依据请求携带的查询、快照和行键写入，成功后返回数据源的提交结果。

![ORD-1001 的名称处于行编辑状态，同一行可见保存和取消动作](./images/datagrid-row-edit.webp)

### 保留提交失败时的输入

行编辑退出时可以观察 `RowEditEnded`，实际写入还需等数据源完成。示例的 **Reject next save** 让名称的 setter 在写值前抛出一次异常。表格通过 `EditCommitFailed` 提供行键、尝试的字段值和异常，应用把失败输入放在表格下方，再用 `EditRowAsync` 重试同一份值。

```csharp
private void ReadFailure(object? sender, DataGridEditCommitFailedEventArgs e)
{
    _failedEdit = e;
    Status.Text = "Save rejected. The stored name is unchanged.";
    if (e.Values.TryGetValue(OrderRow.NameField, out var attemptedName))
    {
        FailedDraft.Text = $"Draft for {e.RowKey}: {attemptedName.GetString()}";
        FailedDraft.IsVisible = true;
    }
    Retry.IsVisible = true;
}
```

重试时传入 `attempt.RowKey` 和 `attempt.Values`。成功后清掉失败草稿。若用户已经换了查询或数据源，应由应用核对草稿仍对应当前业务记录，再决定是否重试。

![拒绝保存后，表格保留已保存名称，下方显示此次草稿和重试入口](./images/datagrid-row-edit-error.webp)

### 在线操作

每项从重新载入示例后的初始行开始。点 **Edit** 后点击名称文字，全选后按退格清空名称，像[表单示例](../forms/fields-and-layout.md)一样确认编辑器仍持有焦点。输入新名称，保存前核对旧文本已被替换。

1. 编辑第一行名称为 `Office supplies (rush)`，保存并核对表格显示新名称。
2. 编辑为 `Cancel this draft`，点击 **Cancel** 并在弹层中确认，表格仍显示 `Office supplies`。
3. 点击 **Reject next save**，将第一行改为 `Office supplies (retry)` 并保存。核对表格仍显示原名称，失败区保留此次草稿。点击 **Retry draft** 后核对名称更新为 `Office supplies (retry)`，状态显示 `Draft saved.`，失败区消失。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_RowEditing" height="455" source="true" />
