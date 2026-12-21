---
title: 树选择
---

## 12.7 树选择

用 `TreeSelect` 在同一个下拉树中展示多个层级。应用给 `ItemsSource` 提供 `ITreeItemNode`，用 `Header` 展示名称，通过 `ItemKey` 标识业务记录。单选读取 `SelectedItem`，多选可读 `SelectedItems`。

6.4.0-preview.1 按节点身份同步树选择，并在批次结束后发布最终表单通知。使用异步树数据的应用应核对换源和选中值的对应关系。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#selection)

```xml
<atom:TreeSelect x:Name="Queues" IsFilterEnabled="True" IsDefaultExpandAll="True"
                 PlaceholderText="Choose a queue" />
```

```csharp
Queues.ItemsSource =
[
    new TreeItemNode
    {
        Header = "Operations", ItemKey = "operations",
        Children =
        [
            new TreeItemNode { Header = "North dock", ItemKey = "north-dock" },
            new TreeItemNode { Header = "East dock", ItemKey = "east-dock" },
        ],
    },
];
```

需要显示连线时设置 `IsShowLine`。`DefaultExpandedPaths` 只决定节点的初始展开，用户收起后不应在每次刷新时重新套用。例子里的小树全部在本地。示例用 `IsDefaultExpandAll` 在首次打开时展开分支，让子节点在第一次搜索前就能参与匹配。过滤时，默认策略保留匹配项的父链，隐藏没有匹配的分支。对于尚未加载的分支，应先取得子节点或在数据源中搜索。可以通过 `FilterStrategy` 调整这些行为。输入或展开节点只改变当前可见范围，实际点击节点之后才读取新的选中项。 [TreeSelect 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/TreeSelect/TreeSelect.cs) · [过滤指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/control-infrastructure/filtering.md)

例子初始选中 Support 下的 Returns。打开下拉，输入 `dock`，检查 Operations 分支和两条匹配项，同时读出原来已选中的队列。再选择 East dock，核对显示的路径及键 `east-dock`。

![搜索 dock 后展开 Operations，两个匹配的仓库出现，原选择仍为 Returns](./images/tree-select-filter.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TreeSelect_Filter" height="474" source="true" />
