---
title: 导航
---

订单工作台里，「打开草稿」「前往配送页」「返回父级」「进入下一步」和「查询下一页」是不同的动作。选控件时先决定由谁持有当前位置，以及激活一个条目后是执行命令、更新选中项，还是请求应用改变状态。

本章示例使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Ant Design 桌面取值。应用启用 `UseDesktopControls()`，示例 AXAML 使用 `xmlns:atom="https://atomui.net"`。Browser 例在单视图内运行。使用 6.3.3 的项目可在 10.2 查旧 `NavMenu` 的迁移对应关系。 [启动与注册](../../fundamentals/startup-and-registration.md) · [6.3.4 导航迁移](https://github.com/AtomUI/AtomUI/blob/v6.3.4/docs/releases/6.3.4-api-changes.zh-CN.md#导航)

| 读者任务 | 对应小节 |
| --- | --- |
| 展开子菜单，或针对当前订单执行命令 | [10.1 菜单](./menu.md) |
| 展开导航树并切换目的页 | [10.2 导航菜单](./nav-menu.md) |
| 展示当前位置并回到某一父级 | [10.3 面包屑](./breadcrumb.md) |
| 展示流程进度、完成和异常状态 | [10.4 步骤条](./steps.md) |
| 切换内容页、操作标签和查找溢出项 | [10.5 标签页与标签栏](./tabs.md) |
| 根据页码与页大小查询同一批记录 | [10.6 分页](./pagination.md) |
