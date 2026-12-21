---
title: 树与浮层
---

## 19.4 树与浮层

让路线树出现在「打开站点」按钮旁，可以在保留当前页面的情况下选择派送目标。用 `TreeViewFlyout` 负责打开、锚定和关闭，用 `FloatableTreeView` 显示层级并报告浮层状态。

### 打开并追踪浮层

从按钮处理程序调用 `flyout.ShowAt(Anchor)`，由 `Placement` 指定期望位置。浮动的树通过 `TreeViewFlyout` 关联浮层，`IsOpen` 随浮层开闭变化，也可监听 `Opened` 与 `Closed`。

AtomUI 6.3.5 起，Browser 覆盖层可以使用默认的 `TreeViewFlyoutPresenter`。它继承 `FloatableTreeView`。示例将路线节点交给浮层的 `ItemsSource`，在 `RouteFlyout` 中调用基类创建呈现器，再设置选择和展开方式。重建呈现器前先解除旧树的订阅。把上一次选中的站点键保存在页面模型里。再次打开时按键找新节点，不要持有已经关闭的行容器。 [默认呈现器源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Flyouts/TreeViewFlyout.cs)

```csharp
protected override Control CreatePresenter()
{
    if (_tree is not null)
    {
        _tree.SelectionChanged -= OnSelectionChanged;
    }

    var tree = (TreeViewFlyoutPresenter)base.CreatePresenter();
    tree.Width = 230;
    tree.IsSelectable = true;
    tree.IsShowLine = true;
    tree.IsDefaultExpandAll = true;
    tree.SelectedItem = _route;
    tree.SelectionChanged += OnSelectionChanged;
    _tree = tree;
    return tree;
}
```

示例只在选中叶节点时更新当前路线，把节点保存在视图状态中。再次创建呈现器时，用该节点恢复树选择。若应用会从网络重取树数据，则应保存稳定键，在新节点中找到对应项后再恢复。

### 关闭并读回路线

页面上的 **Close routes** 调用当前树的 `Close()`。也可以点击浮层外部回到页面。示例独立显示 `Flyout: closed` 与当前路线，便于核对关掉浮层后的状态。

![路线树浮层贴在触发按钮下方，East dock 已选中，页面右侧显示当前路线](./images/floatable-tree-view-open.webp)

### 在线操作

点击 **Open dock routes**，核对浮层从按钮下方打开。选择 **East dock** 后点 **Close routes**，状态变为 **Flyout: closed**，当前路线保留。重开时仍可看到该项处于选中状态，再点击浮层外部核对关闭。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="FloatableTreeView_Open" height="413" source="true" />
