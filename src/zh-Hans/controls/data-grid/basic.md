---
title: 基础表格
---

## 20.1 基础表格

先把三笔订单显示在一张只读表格里。第一列显示订单号，用它核对首行 `ORD-1001`，后两列显示名称与日期。给表格添加一笔订单后，第一笔的身份保持不变。

### 注册可选包

本章使用 AtomUI 与 DataGrid 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design。已有 AtomUI 项目可加装 DataGrid 的取值包。 [启动与注册](../../fundamentals/startup-and-registration.md)

```sh
dotnet add package AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign --version 6.4.0-preview.1
```

在 `Program.cs` 的 `UseAtomUI` 回调中登记桌面控件、DataGrid 和两组 Ant Design 取值。

```csharp
builder.UseDesktopControls();
builder.UseDesktopDataGrid();
builder.UseAntDesign(ant => ant.AddDesktopControls().AddDesktopDataGrid());
```

### 定义稳定行键与列字段

数据沿用 [30.1 订单样本](../../order-workbench/order-query.md) 的订单号和日期。Browser 示例使用英文名称，首行仍是 `ORD-1001`，日期为 `2026-12-01`。在代码隐藏中导入 `AtomUI.Desktop.Controls`，用 `DataGridLocalSource.Create` 将集合适配成 `IDataGridSource`。

```csharp
public static readonly DataGridFieldId NumberField = new(nameof(OrderRow.OrderNumber));
public static readonly DataGridFieldId NameField = new(nameof(OrderRow.Name));
public static readonly DataGridFieldId DateField = new(nameof(OrderRow.OrderDate));

private static readonly DataGridLocalSourceDescriptor<OrderRow> Descriptor =
    DataGridLocalSourceDescriptor.For<OrderRow>(row => DataGridRowKey.FromString(row.OrderNumber))
        .Field(NumberField, row => row.OrderNumber)
        .Field(NameField, row => row.Name)
        .Field(DateField, row => row.OrderDate);
```

在视图挂载时创建 `DataGridLocalSource<OrderRow>` 并赋给 `Orders.ItemsSource`。需要观察集合新增和删除时，使用 `ObservableCollection<OrderRow>`。卸载时先解绑数据源，再由创建它的视图释放。

```xml
<atom:DataGrid x:Name="Orders" x:DataType="local:OrderRow" Height="278"
               IsReadOnly="True" IsColumnAutoGenerationEnabled="False">
    <atom:DataGrid.Columns>
        <atom:DataGridTextColumn Header="Order" Width="135"
                                 FieldId="{x:Static local:OrderRow.NumberField}"
                                 Binding="{Binding OrderNumber}" />
        <atom:DataGridTextColumn Header="Name" Width="*"
                                 FieldId="{x:Static local:OrderRow.NameField}" Binding="{Binding Name}" />
        <atom:DataGridTextColumn Header="Date" Width="145"
                                 FieldId="{x:Static local:OrderRow.DateField}"
                                 Binding="{Binding OrderDate, StringFormat='{}{0:yyyy-MM-dd}'}" />
    </atom:DataGrid.Columns>
</atom:DataGrid>
```

`Binding` 决定单元格显示什么，`FieldId` 把列与数据源的查询字段对应起来。业务行键由订单号生成，排序、筛选或翻页后仍用同一键定位记录。

![表格首列显示三个稳定订单号，第一行是 ORD-1001，右侧为名称与日期](./images/datagrid-first-rows.webp)

### 在线操作

核对三行初始订单和第一列。点击 **Add order** 后，表格新增 `ORD-1004`，原三笔订单和首行顺序保持不变。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_Basics" height="430" source="true" />
