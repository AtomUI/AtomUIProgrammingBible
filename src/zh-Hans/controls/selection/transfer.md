---
title: 穿梭选择
---

## 12.8 穿梭选择

给订单分配多个打包工位时，用穿梭选择把全部项分成待分配与已分配两边。平铺的工位清单用 `ListTransfer`，按区域组织的工位用 `TreeTransfer`。

`TransferListView` 用 `TransferListItem` 呈现每行，`TransferTreeView` 用 `TransferTreeViewItem` 呈现各级节点。不可勾选的移除式列表行通过 `TransferRemoveItemButton` 发出移除请求。常规双向模式则先勾选、再用箭头移动。读取 `TransferSelectionChangedEventArgs` 时，快照还包含被过滤或翻页隐藏的勾选键。

用 `ItemKey` 标识工位，代码中从 `AtomUI.Controls` 引入 `EntityKey`。先把所有工位交给控件，再用 `TargetKeys` 给出已经分配的键。示例中，两个控件各有独立的键集合，便于比较相同操作的结果。

```csharp
List.ItemsSource =
[
    new ListItemData { ItemKey = "pack-a", Content = "Pack A" },
    new ListItemData { ItemKey = "pack-b", Content = "Pack B" },
    new ListItemData { ItemKey = "qa", Content = "Quality check" },
];
var targetKeys = new ObservableCollection<EntityKey> { "qa" };
List.TargetKeys = targetKeys;
```

| 成员 | 用途 |
| --- | --- |
| `ItemsSource` | 提供所有可参与分配的记录，每项使用稳定、唯一的 `ItemKey`。 |
| `SelectedKeys` | 记录当前勾选的项目，供下一次移动操作使用。 |
| `TargetKeys` | 记录已经在目标侧的项目，适合作为提交的业务值。 |
| `IsFilterEnabled` 和 `FilterValueSelector` | 两种控件都可开启搜索。两侧独立输入搜索词，取值规则由控件共用。 |

树形的源侧用 `TransferTreeView` 呈现父子关系。AtomUI 6.4.0-preview.1 支持在源树和目标列表中分别搜索。默认匹配树节点的 `Header` 或列表项的 `Content`。需要自定义取值时，给 `FilterValueSelector` 提供能处理对应数据项的委托。

```xml
<atom:TreeTransfer x:Name="Tree" IsFilterEnabled="True"
                   FilterPlaceholderText="Find a station">
    <atom:TreeTransfer.SourceView>
        <atom:TransferTreeView IsDefaultExpandAll="True" />
    </atom:TreeTransfer.SourceView>
</atom:TreeTransfer>
```

`SelectionChanged` 的 `SourceSelectedKeys`、`TargetSelectedKeys` 分别给出两侧本轮操作结束时的只读勾选快照。要修改勾选，请更新控件的 `SelectedKeys`。

自定义视图用 `ITransferView` 实现基础行为。需要分页或移除操作时，再分别实现 `IPagedTransferView.SetPagination`、`IRemovableTransferView.ItemsRemoved`。

移动工位会更新 `TargetKeys`。控件可直接修改已经传入的集合，因此示例监听 `ObservableCollection<EntityKey>.CollectionChanged` 刷新已分配键。 [AbstractTransfer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Transfer/AbstractTransfer.cs) · [TreeTransfer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Transfer/TreeTransfer.cs)

两组初始都已分配 Quality check。分别在列表和树的源侧勾选 Pack A，点击向右按钮，核对目标键中新增 `pack-a`。在源树搜索 `Pack B`，在右侧搜索 `Pack A`，观察两侧各自过滤，目标键仍为 `qa, pack-a`。在目标侧勾选 Pack A 并点击向左按钮，确认移回后仍保留原来的 `qa`。清空搜索词，再检查可见工位。

![移动前两个源侧都包含 Pack A，两个目标侧都只有 Quality check](./images/list-and-tree-transfer-before.webp)

![移动后两个目标侧都有 Pack A，读数保留相同的稳定键](./images/list-and-tree-transfer-after.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Transfer_MoveItems" height="776" source="true" />
