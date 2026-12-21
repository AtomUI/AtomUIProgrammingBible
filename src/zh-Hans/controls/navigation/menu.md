---
title: 菜单
---

## 10.1 菜单

用 `AtomUI.Desktop.Controls.Menu` 提供订单区的常驻命令入口，用 `ContextMenu` 提供针对 `ORD-1001` 的操作。顶层项和子菜单由 `MenuItem` 组合，命令项可以绑定 `ICommand`，也可以在 `Click` 中调用应用操作。示例让两条路径写入同一个执行计数，菜单打开时计数保持原值。

### 常驻菜单与右键菜单

在视图中放入菜单，再给负责展示该订单的控件设置 `ContextMenu`。下面是在线示例的关键片段。`RunMenuAction` 读取当前菜单项，`RunContextAction` 在执行后把焦点送回订单按钮。

```xml
<atom:Menu PopupHostMode="Overlay">
    <atom:MenuItem Header="Orders">
        <atom:MenuItem Header="Review">
            <atom:MenuItem Header="Open draft" Click="RunMenuAction" />
        </atom:MenuItem>
        <atom:MenuItemGroup Header="History">
            <atom:MenuItem Header="Recent orders" Click="RunMenuAction" />
        </atom:MenuItemGroup>
    </atom:MenuItem>
</atom:Menu>

<atom:Button Content="ORD-1001 / right-click for actions">
    <atom:Button.ContextMenu>
        <atom:ContextMenu PopupHostMode="Overlay">
            <atom:MenuItem Header="Inspect ORD-1001" Click="RunContextAction" />
        </atom:ContextMenu>
    </atom:Button.ContextMenu>
</atom:Button>
```

菜单超过可用高度时用 `MaxVisibleRows` 限制可见行数。动态调整菜单项的归属时使用 `MoveTo`。需要在退出动效结束后释放锚点时，等待 `CloseCompleted`。

`MenuItemGroup` 用于给一组命令添加标签，`MenuSeparator` 用于在同一菜单中分隔项目。业务操作要识别订单时，可将订单键传给 `CommandParameter`，把菜单命令作用于该订单。在键盘路径中，从顶层入口展开至子项，按 Enter 执行可用的叶子项，按 Esc 可以退出弹层。应用回填或关闭菜单后需用实际焦点确认仍可继续操作当前区域。 [Menu 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Menu/Menu.cs) · [ContextMenu 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Menu/ContextMenu.cs)

### 用同一计数核对两条路径

打开 Orders，进入 Review 并执行 Open draft，观察执行次数为 1。再右键点 `ORD-1001`，执行 Inspect ORD-1001，核对目标和次数。两条路径共享计数，菜单项携带的操作语义不同。

![菜单栏的 Review 子菜单与 ORD-1001 的右键菜单，两处都保留各自的触发位置](./images/menu-and-context-menu.webp)

Browser 示例配置窗口内的覆盖层，`PopupHostMode` 设为 `true`。独立桌面 Popup 的位置和焦点依赖平台宿主。需要原生窗口时，使用桌面窗口做同一组动作，核对屏幕边缘、实际焦点与关闭后的归还情况。 [控件树与宿主](../../fundamentals/control-tree-and-hosts.md)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Menu_CommandPaths" height="320" source="true" />
