---
title: 导航菜单
---

## 10.2 导航菜单

AtomUI 6.4.0-preview.1 中，原地展开的侧栏用 `AtomUI.Desktop.Controls.SideNav`，横向顶部的级联导航用 `TopNav`。两者用 `NavNode` 表达有稳定键的节点，用 `NavGroup` 给一组节点添加标题。添加和重排子节点时修改 `Entries`。持久化选择用 `AtomUI.Controls.EntityKey`，未选择用 `EntityKey?` 的 `null` 表示。空字符串本身是合法键。实现节点接口时，`SetParentNode` 还要处理节点离树后传入的 `null`。

### 侧栏展开与页面选择

在桌面主题已注册的视图中声明以下侧栏。示例的完整工程还包含一个顶部导航，分别给两个控件创建节点对象。

```xml
<atom:SideNav x:Name="Side" NodeSelected="OnSideSelected">
    <atom:NavGroup Header="Workspace">
        <atom:NavNode Header="Outbound orders" ItemKey="outbound">
            <atom:NavNode Header="Drafts" ItemKey="drafts" />
            <atom:NavNode Header="Packing" ItemKey="packing" />
        </atom:NavNode>
        <atom:NavDivider />
        <atom:NavNode Header="Catalog" ItemKey="catalog" />
    </atom:NavGroup>
</atom:SideNav>
```

`NavDivider` 是一条分隔线。上例把它放在 `Workspace` 的两个入口之间，展开 `Outbound orders` 时，分隔线会跟着移到最后一项下面。用代码组织同一组数据时，在添加 `Catalog` 前调用 `workspace.Entries.Add(new NavDivider())`。分隔项实现 `INavEntry`，没有 `INavNode` 的选中键。处理 `NodeSelected` 时从 `NavNodeSelectedEventArgs.Node` 读取节点，避免把分隔项计入页面编号。

| 状态 | 操作入口 |
| --- | --- |
| 展开的父级 | 初次加载用 `DefaultExpandedPaths`。运行期可用 `SetNodeExpanded(node, true)`，并用 `IsNodeExpanded(node)` 读取。 |
| 当前页面 | 从树内的同一节点实例给 `SelectedItem` 赋值，或在 `NodeSelected` 中从 `e.Node` 读取用户选择并路由。 |
| 侧栏折叠 | `IsCollapsed` 控制图标栏形态。右侧内容区给侧栏留多少宽度由外层布局控制。 |
| 顶部导航 | `TopNav` 中带子项的节点打开菜单，叶子节点负责选择目的页。 |

选择叶子项不会自动展开祖先。应用需要同时公开目标位置时，先展开路径，再设置选中项。修改导航结构时保留同一目的页的键，避免用文案或当前索引作为持久标识。每个导航树用自己的节点实例，两个控件可以读同一份描述数据并分别构造节点。 [SideNav 文档](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/navigation/side-nav/overview.md) · [TopNav 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/TopNav/TopNav.cs)

在示例里先收起已展开的 **Outbound orders**，再点 **Catalog**。点击其上方的分隔线，`Sidebar: Catalog` 应保持不变。点 **Select Packing**，核对父级已展开，读数变成 `Sidebar: Packing`。顶部 Reports 下另有 Daily dispatch 和 Inventory summary，操作顶部后可单独读取 Top 的状态。

![侧栏中 Outbound orders 展开并选中 Packing，右侧显示对应目的页](./images/nav-menu-expanded.webp)

### 从 6.3.3 升级

旧项目的 `NavMenu Mode="Inline"` 对应 `SideNav`，`Mode="Horizontal"` 对应 `TopNav`。`NavMenuNode`、`NavMenuGroup` 和 `NavMenuDivider` 分别对应 `NavNode`、`NavGroup` 和 `NavDivider`，`DefaultOpenPaths` 对应侧栏的 `DefaultExpandedPaths`，`NavMenuNodeSelected` 改为 `NodeSelected`。旧 `Vertical` 弹层模式需要按业务选择折叠侧栏或命令菜单。涉及控件样式的项目还要检查原类型选择器和 Semantic PART。 [6.3.4 迁移说明](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/releases/6.3.4-api-changes.zh-CN.md#导航)

折叠侧栏或打开顶栏的子菜单时，`NavFlyoutPresenter` 承载弹层中的导航项。跟踪用户激活时可从 `NavItemClickEventArgs` 读取目标节点。业务路由若已经由选中事件驱动，避免在点击回调中重复打开页面。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="NavMenu_Path" height="400" source="true" />
