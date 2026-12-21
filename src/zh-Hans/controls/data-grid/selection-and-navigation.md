---
title: 选择与导航
---

## 20.4 选择与导航

先把键盘焦点移到下一列，再单独勾选两笔订单。`CurrentRowKey`、`CurrentColumn` 指出当前格，`Selection` 保存参与批量操作的行。切换筛选条件后，先核对这些行键在新的结果中是否还有效，再执行批量命令。

```xml
<atom:DataGrid x:Name="Orders" SelectionMode="Extended"
               SelectTriggerType="SelectIndicator" ClipboardCopyMode="IncludeHeader">
    <atom:DataGrid.Columns>
        <atom:DataGridSelectionColumn />
        <atom:DataGridTextColumn Header="Order" Binding="{Binding OrderNumber}" />
        <atom:DataGridTextColumn Header="Name" Binding="{Binding Name}" />
        <atom:DataGridTextColumn Header="Zone" Binding="{Binding Dock}" />
    </atom:DataGrid.Columns>
</atom:DataGrid>
```

`SelectIndicator` 让用户通过选择列改变行选择，点击数据格则可定位键盘。示例在 `CurrentCellChanged` 和 `SelectionChanged` 后分别读回当前格与显式行键，并给 `DataGridCell:current` 设置局部背景，便于与选中整行对照。若应用支持全选或范围选中，应按完整的 `DataGridSelectionState` 解释选择。

桌面端可用系统复制快捷键复制表格选择。用 `ClipboardCopyMode` 决定是否包含表头，模板列可用 `ClipboardContentBinding` 指定复制值。操作系统剪贴板的交接以 Windows 桌面场景为准。

![首行仍被勾选，键盘当前单元格已移到 Zone，状态行同时显示两者](./images/datagrid-cell-focus.webp)

### 在线操作

勾选首行，然后点击 **Office supplies**。按向右方向键移到 Zone，当前列改变，勾选的行仍是 `ORD-1001`。再按向下方向键，示例的当前格与行选择一起移到 `ORD-1002`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_Selection" height="390" source="true" />
