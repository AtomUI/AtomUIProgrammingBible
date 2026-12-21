---
title: 菜单与树浮层
---

## 22.3 菜单与树浮层

在派送页为订单提供两个入口。命令菜单让用户选择「审核清单」或「打印装箱单」，路线树让用户从 Operations 展开到具体装货口。两种浮层分别锚定到各自的按钮。

### 在菜单中执行动作

`MenuFlyout.Items` 接收 `MenuItem`，可将菜单项接到 `Command` 或 `Click`。调用 `ShowAt` 时传入该菜单自己的锚点。

```csharp
_menu = new AtomUI.Desktop.Controls.MenuFlyout
{
    Placement = PlacementMode.BottomEdgeAlignedLeft,
    PopupHostMode = PopupHostMode.Overlay
};
_menu.Items.Add(CreateAction("Review manifest"));
_menu.Items.Add(CreateAction("Print packing slip"));
```

菜单呈现器负责展示菜单项与导航。应用在选中动作后记录执行项，读者可通过鼠标或键盘选择。

### 在树中写回叶子节点

`TreeViewFlyout` 用 `ItemsSource` 提供层级数据，`Items` 也可直接保存节点。根据选择变化读取 `ITreeItemNode.ItemKey`，示例只从叶子节点写回路线键。再次打开可恢复同一项。

Browser 示例沿用 `TreeViewFlyout` 的默认呈现器。这里保留折叠的 Operations，让用户先展开分支，再选择装货口。页面下方分别显示上次执行的命令和当前路线。 [树与浮层](../lists-and-trees/floatable-tree-view.md)

![打印装箱单命令已执行，路线树锚定在 Choose route 下方，选中的 East dock 对应 east](./images/menu-and-tree-flyout.webp)

切换锚点后重新打开菜单，确认点击只执行一次。树浮层保存节点标识，菜单浮层保存命令参数，关闭之后都应解除对旧锚点的依赖。移除列表行时，先关闭这行打开的浮层。

### 在线操作

点击 **Choose action**，用方向键定位并执行 **Print packing slip**，观察动作结果。点击 **Choose route**，展开 **Operations**，选中 **East dock**，核对写回的 `east`，再点 **Close route tree**，检查命令和路线都保留。

`MenuFlyoutPresenter` 负责菜单项，`TreeViewFlyoutPresenter` 则基于 `FloatableTreeView` 承载树节点。自 6.3.5 起，Browser 可直接使用默认树呈现器。展开父节点后点叶节点，核对选择结果与关闭后的焦点。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Flyout_MenuAndTree" height="454" source="true" />
