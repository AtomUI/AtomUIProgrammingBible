---
title: 抽屉
---

订单详情需要留在列表旁边时，可以把 Drawer 限定在右侧详情区。下面的局部宿主示例取自[订单编辑](../../order-workbench/order-editing.md)，使用 AtomUI 6.4.0-preview.1 的桌面控件。打开抽屉后，左侧列表和右侧编辑区应同屏可见。

## 22.5 抽屉

> [!IMPORTANT]
> 此桌面示例以 `<atom:Window>` 为根元素，并在代码隐藏中继承 `AtomUI.Desktop.Controls.Window`。先配对 AXAML 和 C# 的窗口类型，再接入 Drawer。

在窗口内容区安排左侧订单列表和右侧 `DrawerScope`。将查询区的上下留白设置在左列内，右侧宿主贴齐窗口工作区的上下边缘。Drawer 的 `OpenOn` 指向 `DrawerScope`，从宿主右侧打开。示例中宿主宽 380 DIP，抽屉宽 360 DIP，左侧的 20 DIP 留给阴影。`IsMaskVisible="False"` 隐藏遮罩，详情编辑期间仍可使用左侧列表。

下面是完整示例中的局部宿主与 Drawer 设置摘录。两个元素是工作台根布局中的同级元素，`DrawerScope` 位于第 2 列。Drawer 的表单、页脚和事件处理见订单编辑章。

```xml
<Grid x:Name="DrawerScope" Grid.Column="1" />

<atom:Drawer x:Name="OrderDrawer" Title="编辑订单" Placement="Right"
             OpenOn="{Binding #DrawerScope}" DialogSize="360" IsMaskVisible="False"
             Opened="OnOrderDrawerOpened" Closed="OnOrderDrawerClosed">
    <!-- 放置订单编辑表单和固定的底部操作区。 -->
</atom:Drawer>
```

「编辑」把 `IsOpen` 设为 `true`。关闭按钮或取消操作使它回到 `false`，动画结束后触发 `Closed`。应用按订单编号确认原编辑按钮仍有效，再把焦点还给它。如果用视图模型控制开关，`IsOpen` 的默认双向绑定可以把控件的关闭状态写回模型。

![AtomUI Window 中左侧订单列表完整可见，右侧详情区打开订单编辑抽屉](./images/drawer-local-open.webp)

打开一笔订单后，检查抽屉面板与右侧详情区对齐、左侧阴影落在间隙中，并确认列表仍显示当前订单号。关闭抽屉后，焦点应回到同一行的编辑按钮。长表单放在抽屉正文的滚动区，底部按钮位置在[订单编辑](../../order-workbench/order-editing.md)的滚动练习中回验。

### 绑定开关与嵌套推移

Browser 示例继续使用 `ORD-1001`，使用 AtomUI 6.4.0-preview.1 和局部详情宿主。用双向绑定把 `IsOpen` 接到用户可见的开关。将子 Drawer 放入父 Drawer 的内容，子项可继承父项的 `OpenOn`，父项用 `PushDistance` 指定子项打开时的推移幅度。关闭子项后，先检查父项回到原位置，再关闭父项并核对开关写回。

```xml
<atom:Drawer IsOpen="{Binding #EditorToggle.IsChecked, Mode=TwoWay}"
             OpenOn="{Binding #Details}" Placement="Right" DialogSize="290"
             PushDistance="18%" Title="Order details" IsMaskVisible="False">
    <Panel>
        <atom:Button Content="Open nested drawer" Click="ShowNested" />
        <atom:Drawer x:Name="Nested" Title="Route check" Placement="Right" DialogSize="185" />
    </Panel>
</atom:Drawer>
```

### 从底部拖动关闭

当详情区底部的抽屉允许拖动，设置 `Placement="Bottom"` 和 `IsDragToCloseEnabled="True"`。读者从顶部手柄沿向下方向拖动，释放后按拖动距离决定关闭或回弹。关闭时将 `IsOpen` 写回同一开关。示例的滑动和回写以 Browser 局部宿主为准。

![向下拖动时，底部抽屉的手柄与标题一起下移，遮罩仍位于右侧详情范围](./images/drawer-bottom-drag.webp)

### 在线操作

1. 勾选 **Open details**，核对右侧抽屉出现而左侧列表仍可用。点击 **Inspect second order**，左侧的选中键可继续更新。
2. 打开 **Open nested drawer** 比较父抽屉的位置。关闭子抽屉，确认父项回到原位置。关闭详情并核对 **Open details** 清除勾选。
3. 勾选 **Open bottom notes**。向下短拖后释放，核对抽屉回弹。再次向下拖过关闭距离并释放，核对抽屉关闭及开关写回。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Drawer_OpenClose" height="480" source="true" />
