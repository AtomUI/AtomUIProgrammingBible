---
title: 内容列表
---

## 19.2 内容列表

用 `ListView` 同时展示分组、行内详情和分页。示例从六条派送记录开始，按作业阶段分为 Packing 与 Dispatch，每页显示三条记录。用户可以点击标题或订单键所在的行内容选中记录，也可以通过行内复选框展开详情。

自定义集合视图时，`IListCollectionView` 同时继承 `IPagedListCollectionView` 和 `IEditableListCollectionView`。前者按业务记录分页，后者把视图中的编辑位置映射回源记录。分组后从第二页修改一行，回到第一页再按业务键确认修改落在正确的记录上。

在 AtomUI 6.4.0-preview.1 中，`ListView.PageIndex` 是从 0 开始的只读索引，无当前页时为 `-1`。示例显示的第 2 页对应索引 1。要跳到这一页，可操作分页器，也可调用集合视图的 `MoveToPage(1)`。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#lists)

### 配置分组和分页

为数据项指定 `ListItemData.Group` 与稳定的 `ItemKey`。打开 `IsGroupEnabled` 后，列表按 `Group` 生成组头。业务数据有自己的分组计算时，可提供 `GroupPropertySelector`。再设置 `IsGroupExpansionEnabled="True"`，用户即可点击组头展开或收起该组。

```xml
<atom:ListView x:Name="Shipments" Height="350" IsGroupEnabled="True"
               IsGroupExpansionEnabled="True" SelectionAccess="Full"
               SelectionMode="Single" PageSize="3" PaginationVisibility="Bottom">
    <atom:ListView.BottomPagination>
        <atom:Pagination x:Name="Pages" />
    </atom:ListView.BottomPagination>
</atom:ListView>
```

分页单位是数据记录。组头由当前页的记录生成，切页后可以继续显示上一页已出现的组名。应用可读取 `Pagination.CurrentPage`，页码从 1 开始。需要跳页时用分页器的 `CurrentPage`。

### 展开一行的详情

`ListViewItem` 是实际承载行内容的容器。`ItemTemplate` 可以把标题、订单键、展开入口及说明放在同一行模板中。示例将展开状态双向绑定到记录上的 `IsDetailsOpen`，再用该复选框的状态控制说明是否可见。这样数据仍承载展开状态，切页回到同一条记录时可以读回。

```xml
<DataTemplate x:DataType="local:ShipmentRow">
    <StackPanel Spacing="4">
        <TextBlock Text="{Binding Content}" />
        <atom:CheckBox x:Name="Details" Content="Details"
                       IsChecked="{Binding IsDetailsOpen, Mode=TwoWay}" />
        <TextBlock Text="{Binding Detail}" TextWrapping="Wrap"
                   IsVisible="{Binding #Details.IsChecked}" />
    </StackPanel>
</DataTemplate>
```

`SelectionAccess` 设为 `Full` 时允许用户和程序修改选择。`ProgrammaticOnly` 保留选择，只有绑定或代码可以改值。`None` 清空并暂停选择，连自动选择兜底也会暂停。若要取消指定源项，调用 `Deselect(sourceIndex)`。

选择条目的业务身份时，使用 `SelectedItem` 上的 `ItemKey`。如果代码通过 `SelectedIndex` 选择记录，索引对应源数据，组头和当页行位置各有自己的含义。用 `TryGetSourceIndex` 和 `TryGetViewIndex` 换算，返回失败时不要拿索引访问记录。派生列表在 `OnItemPrepared` 设置行状态，在 `OnItemClearing` 拆除事件和旧引用。

![第一页显示 Packing 与 Dispatch 组，办公耗材记录展开，底部保留分页器和已选订单键](./images/list-view-group-and-details.webp)

### 在线操作

1. 点击 **Office supplies** 选中 `ORD-1001`，再勾选右侧 **Details**，检查说明从该行展开。
2. 收起 **Packing** 后检查页码仍为 1，再打开组头并核对详情仍显示。
3. 点底部分页器的第 2 页，检查新的三条 Dispatch 记录。此时下方仍显示已选的 `ORD-1001`。选中 **Tape dispensers** 后，选择更新为 `ORD-1004`；回到第 1 页，原详情仍展开，已选键仍是 `ORD-1004`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ListView_Groups" height="505" source="true" />
