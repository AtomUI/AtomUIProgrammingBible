---
title: 列与表头
---

## 20.2 列与表头

用订单号定位行，把名称、金额和核对标记放在 Purchase 组，把状态和目的地放在 Dispatch 组。横向滚动查看右侧字段时，把订单号留在首列。

| 列类型 | 适用内容 |
| --- | --- |
| `DataGridTextColumn` | 订单号、名称、地点等文本值。 |
| `DataGridNumericColumn` | 金额等数字。显示格式可在 `Binding.StringFormat` 设置，`FormatString` 控制数字编辑器的格式。 |
| `DataGridCheckBoxColumn` | 布尔字段，例如是否完成核对。 |
| `DataGridTemplateColumn` | 用 `CellTemplate` 显示由应用定义的内容，例如状态标签。 |
| `DataGridOperationColumn` | 放置行编辑操作。 [行编辑](./row-editing.md) |

`Width` 可使用固定 DIP、`Auto`、`SizeToHeader`、`SizeToCells` 或星号比例。固定宽度便于量大时保持列位置，比例宽度用于分配剩余空间。启用 `IsUserColumnResizingEnabled` 后，可拖动允许改宽的表头边界。

### 分组并冻结首列

同时需要普通列与组头时，用 `ColumnGroups` 构造列结构。`DataGridColumnGroupItem` 下面可以放列或子组。表格按叶列计算 `LeftFrozenColumnCount`。以下节选展示订单号和采购组，Dispatch 组在示例中接在后面。

```xml
<atom:DataGrid LeftFrozenColumnCount="1" HorizontalScrollBarVisibility="Visible">
    <atom:DataGrid.ColumnGroups>
        <atom:DataGridTextColumn Header="Order" Width="120" Binding="{Binding OrderNumber}"
                                 FieldId="{x:Static local:OrderRow.NumberField}" />
        <atom:DataGridColumnGroupItem Header="Purchase">
            <atom:DataGridTextColumn Header="Name" Width="208" Binding="{Binding Name}"
                                     FieldId="{x:Static local:OrderRow.NameField}" />
            <atom:DataGridNumericColumn Header="Amount" Width="130" FormatString="0.00"
                                        FieldId="{x:Static local:OrderRow.AmountField}"
                                        Binding="{Binding Amount, StringFormat='{}{0:0.00}'}" />
        </atom:DataGridColumnGroupItem>
    </atom:DataGrid.ColumnGroups>
</atom:DataGrid>
```

在表格上设置 `LeftFrozenColumnCount` 或 `RightFrozenColumnCount`，从各列的 `FrozenPosition` 读取实际冻结位置。`IsUserColumnSortingEnabled` 控制整张表是否允许用户排序，`IsUserSortingEnabled` 控制单列。拖动列宽和调整顺序分别看 `IsUserColumnResizingEnabled` 与 `IsUserColumnReorderingEnabled`。

单元格内容和查询字段分别由 `Binding`、`CellTemplate` 与 `FieldId` 决定。对齐类型与字段后，数字列仍按数值排序，即使页面用固定的两位小数显示。数据为 `null` 时，示例保留空白单元格。

![Purchase 组覆盖名称、金额与核对列，左侧订单号列独立](./images/datagrid-grouped-headers.webp)

![拖动水平滚动条后仍能看到订单号，右侧显示 Dispatch 组的状态和目的地](./images/datagrid-frozen-columns.webp)

### 在线操作

核对首行金额 `128.50`、第二行金额 `75.00` 和第三行空白金额。将底部滚动条拉到右侧，检查首列订单号仍在原位，状态标签和目的地列进入视口。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_Columns" height="430" source="true" />
