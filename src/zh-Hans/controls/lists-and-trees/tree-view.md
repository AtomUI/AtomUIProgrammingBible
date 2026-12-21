---
title: 树视图
---

## 19.3 树视图

仓库路线由分区和站点组成。用 `TreeView` 展示父子关系，由 `TreeViewItem` 承载界面节点。示例从 **Operations** 和 **Returns** 两个根节点开始，仅在展开 Operations 时请求下属站点。

节点加载和容器复用的时机不同。加载完成事件从 `Node` 获取数据节点，已回收的行容器 `Target` 可以为空。访问容器前核对其仍关联当前节点。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#selection)

### 绑定节点并区分选中与展开

用 `ITreeItemNode` 表示数据节点，让 `ItemKey` 标识节点，`Children` 关联子项。需要让界面随节点属性变化而更新时，使用 `BindableTreeItemNode`。用 `TreeDataTemplate.ItemsSource` 绑定子项，由模板显示名称。

```xml
<atom:TreeView x:Name="Routes" Height="250" IsSelectable="True" IsShowLine="True"
               AsyncLoadTimeout="0:2:0" TreeItemLoaded="ReadLoadResult"
               SelectionChanged="ReadSelection">
    <atom:TreeView.ItemTemplate>
        <TreeDataTemplate DataType="atom:ITreeItemNode" ItemsSource="{Binding Children}">
            <TextBlock Text="{Binding Header}" />
        </TreeDataTemplate>
    </atom:TreeView.ItemTemplate>
</atom:TreeView>
```

批量勾选时给 `CheckedItems` 传可增删集合，使用 `SetSubtreeChecked(item, true)` 勾选分支，用 `false` 取消。自己维护汇总集合时才使用 `UncheckSubtreeWithoutUpdatingCheckedItems`，并处理返回的变更项。实现 `ITreeItemNode` 时通过 `SetParentNode` 更新父级，离树时清空旧引用。

展开状态决定哪些子项可见，选择状态记录当前项。读取选择时可从 `SelectedItem` 获取节点；需要记住跨多级的初始位置时，可由各级稳定键构成 `TreeNodePath`，交给 `DefaultExpandedPaths` 或 `DefaultSelectedPaths`。默认模板中的 `TreeViewItemDecoration` 根据 `IsShowLine` 绘制节点连线。

### 延迟加载子项

给 `Routes.DataLoader` 赋实现 `ITreeItemNodeLoader` 的对象，并通过 `ItemsSource` 提供根节点。把待加载的 Operations 标成 `IsLeaf = false`，让它在 `Children` 为空时仍有展开入口。叶节点如 Returns 应标成 `IsLeaf = true`。

示例的 `RouteLoader.cs` 记录传入的节点键与调用次数，用可手动放行的任务模拟慢请求。`WaitAsync(token)` 支持加载超时取消。放行后返回的 `TreeItemLoadResult.Data` 包含两个子项，由树追加到同一节点。

```csharp
public async Task<TreeItemLoadResult> LoadAsync(ITreeItemNode target, CancellationToken token)
{
    onLoad(target, ++_calls);
    await _released.Task.WaitAsync(token);
    return new TreeItemLoadResult
    {
        Data =
        [
            new TreeItemNode { Header = "North dock", ItemKey = "north-dock", IsLeaf = true },
            new TreeItemNode { Header = "East dock", ItemKey = "east-dock", IsLeaf = true }
        ]
    };
}
```

加载时，节点显示等待状态。再次操作同一节点的展开入口，控件会阻止重复启动；若同一节点实例有多个内部加载请求到达协调器，也会复用正在执行的任务。可在 `TreeItemLoaded` 中记录成功或失败。子项已装载后，收起再展开使用已有子项。

![Operations 正在加载，调用计数为 1，子项还未出现](./images/tree-loading-children.webp)

![请求完成后 Operations 只显示一组子项，East dock 处于键盘选中状态](./images/tree-expanded-selection.webp)

### 在线操作

1. 点击 **Operations** 的展开图标。在按 **Release children** 之前再点一次，确认 `operations` 的 **Loader calls** 仍是 1，树下没有子项。
2. 点击 **Release children**，核对 North dock 和 East dock 各出现一次。点击 Operations 的名称聚焦，再按向右方向键进入子项，按向下方向键选中 East dock。下方显示 `east-dock`。
3. 收起并重开 Operations，确认调用次数仍为 1。刷新示例可从空子项重新演练。

输入查询词的自动完成由输入变化触发，状态跟随当前查询，较旧的响应不能替换新结果。树加载从展开动作开始，结果属于该父节点；选择器的本地过滤则在现有候选中筛选，提交值取决于用户选中的项目。 [自动完成](../text-and-numeric-input/auto-complete.md) · [组合框与选择器](../selection/combo-box-and-select.md)

监听 `TreeItemLoaded` 时，从 `TreeViewItemLoadedEventArgs` 同时取得目标节点和加载结果。同一时间展开两条分支时，按事件携带的节点更新状态，不能假定当前选中项就是完成加载的节点。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TreeView_LazySelection" height="465" source="true" />
