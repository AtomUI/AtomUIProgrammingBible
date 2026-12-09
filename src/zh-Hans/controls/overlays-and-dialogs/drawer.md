---
title: 抽屉
---

订单详情需要留在列表旁边时，可以把 Drawer 限定在右侧详情区。下面的局部宿主示例取自[订单编辑](../../order-workbench/order-editing.md)，使用 AtomUI 6.3.3 的桌面控件。打开抽屉后，左侧列表和右侧编辑区应同屏可见。

## 22.5 抽屉

> [!IMPORTANT]
> 此桌面示例以 `<atom:Window>` 为根元素，并在代码隐藏中继承 `AtomUI.Desktop.Controls.Window`。先配对 AXAML 和 C# 的窗口类型，再接入 Drawer。

在窗口内容区安排左侧订单列表和右侧 `DrawerScope`。将查询区的上下留白设置在左列内，右侧宿主贴齐窗口工作区的上下边缘。Drawer 的 `OpenOn` 指向 `DrawerScope`，从宿主右侧打开。示例中宿主宽 380 DIP，抽屉宽 360 DIP，左侧的 20 DIP 留给阴影。`IsShowMask="False"` 隐藏遮罩，详情编辑期间仍可使用左侧列表。

下面是完整示例中的局部宿主与 Drawer 设置摘录。两个元素是工作台根布局中的同级元素，`DrawerScope` 位于第 2 列。Drawer 的表单、页脚和事件处理见订单编辑章。

```xml
<Grid x:Name="DrawerScope" Grid.Column="1" />

<atom:Drawer x:Name="OrderDrawer" Title="编辑订单" Placement="Right"
             OpenOn="{Binding #DrawerScope}" DialogSize="360" IsShowMask="False"
             Opened="OnOrderDrawerOpened" Closed="OnOrderDrawerClosed">
    <!-- 放置订单编辑表单和固定的底部操作区。 -->
</atom:Drawer>
```

「编辑」把 `IsOpen` 设为 `true`。关闭按钮或取消操作使它回到 `false`，动画结束后触发 `Closed`。应用按订单编号确认原编辑按钮仍有效，再把焦点还给它。如果用视图模型控制开关，`IsOpen` 的默认双向绑定可以把控件的关闭状态写回模型。

![AtomUI Window 中左侧订单列表完整可见，右侧详情区打开订单编辑抽屉](./images/drawer-local-open.webp)

打开一笔订单后，检查抽屉面板与右侧详情区对齐、左侧阴影落在间隙中，并确认列表仍显示当前订单号。关闭抽屉后，焦点应回到同一行的编辑按钮。长表单放在抽屉正文的滚动区，底部按钮位置在[订单编辑](../../order-workbench/order-editing.md)的滚动练习中回验。
