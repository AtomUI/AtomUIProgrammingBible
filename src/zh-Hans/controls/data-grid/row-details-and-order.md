---
title: 行详情与顺序
---

## 20.6 行详情与顺序

先展开首行核对装货说明，收起后再把第三笔订单移到首行。重新展开时按父行键核对，避免把同一位置的新订单当成旧订单。表格是否允许用户调整行顺序由 `IsUserRowReorderingEnabled` 控制。用 `RowDetailsTemplate` 显示详情，设 `RowDetailsVisibilityMode="Collapsed"` 并提供 `DataGridDetailExpanderColumn`，由用户展开指定行。

```xml
<atom:DataGrid x:DataType="local:OrderRow" RowDetailsVisibilityMode="Collapsed"
               IsUserRowReorderingEnabled="True">
    <atom:DataGrid.Columns>
        <atom:DataGridRowReorderColumn />
        <atom:DataGridDetailExpanderColumn />
        <atom:DataGridTextColumn Header="Order" Binding="{Binding OrderNumber}" />
        <atom:DataGridTextColumn Header="Name" Binding="{Binding Name}" />
    </atom:DataGrid.Columns>
    <atom:DataGrid.RowDetailsTemplate>
        <DataTemplate x:DataType="local:OrderRow">
            <TextBlock Text="{Binding Details}" TextWrapping="Wrap" />
        </DataTemplate>
    </atom:DataGrid.RowDetailsTemplate>
</atom:DataGrid>
```

行详情和分组展开分别属于一条记录和一个分组。分组展开由 `GroupExpansion` 表示，组头的开合会改变范围内可见的条目。详情模板仍绑定当前行的数据。

拖动顺序时，用 `DataGridRowReorderColumn` 给用户明确的拖动手柄。示例将 `ObservableCollection<OrderRow>` 交给本地数据源，按固定键移动记录，集合变更后更新屏幕下方的顺序。远端场景由数据源实现重排能力，并用源数据的稳定键确认移动。排序、过滤或分组会改变当前呈现顺序，示例在基础查询下演示手动顺序。

![ORD-1001 处于展开状态，详情紧跟父行，左侧保留拖动与展开入口](./images/datagrid-row-details.webp)

### 在线操作

点击首行展开箭头，核对 Dock B 的装货说明。合上详情，把 `ORD-1003` 的手柄拖到首行上半部。下方的顺序应变为 `ORD-1003, ORD-1001, ORD-1002`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_RowDetails" height="420" source="true" />
