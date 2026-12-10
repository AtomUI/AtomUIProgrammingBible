---
title: 穿梭选择
---

## 12.8 穿梭选择

给订单分配多个打包工位时，用穿梭选择把全部项分成待分配与已分配两边。平铺的工位清单用 `ListTransfer`，按区域组织的工位用 `TreeTransfer`。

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
| `IsFilterEnabled` 和 `FilterValueSelector` | 为 `ListTransfer` 开启搜索并指定匹配字段。两侧各有搜索词，使用同一个取值规则。 |

树形的源侧由 `TransferTreeView` 保留父子关系，目标侧可以直接核对选中的工位。6.3.4 的 `TreeTransfer` 过滤作用于目标列表，源侧保留完整树，示例用展开分组定位工位。随着移动更新的是归属和目标键，完整源集合仍由应用维护。控件可以在原集合上增删目标键，所以示例监听 `ObservableCollection<EntityKey>.CollectionChanged` 更新读数。 [AbstractTransfer 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Desktop.Controls/Transfer/AbstractTransfer.cs) · [TreeTransfer 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Desktop.Controls/Transfer/TreeTransfer.cs)

两组初始都已分配 Quality check。分别在列表和树的源侧勾选 Pack A，点击向右按钮，核对目标键中新增 `pack-a`。在目标侧勾选 Pack A 并点击向左按钮，确认移回后仍保留原来的 `qa`。

![移动前两个源侧都包含 Pack A，两个目标侧都只有 Quality check](./images/list-and-tree-transfer-before.webp)

![移动后两个目标侧都有 Pack A，读数保留相同的稳定键](./images/list-and-tree-transfer-after.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Transfer_MoveItems" height="730" source="true" />
