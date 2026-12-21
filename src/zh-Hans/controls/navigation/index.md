---
title: 导航
---

在工作台里选「发货」会改变页面，点「保存」只执行一条命令，翻页则要用原条件重查。先确定应用需要保存的是节点键、选中页签、步骤序号还是查询页码。下表按这些不同的状态选择入口。

本章示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。应用启用 `UseDesktopControls()`，示例 AXAML 使用 `xmlns:atom="https://atomui.net"`。Browser 例在单视图内运行。从 6.3.3 或更早版本升级时，可在 10.2 查旧 `NavMenu` 的迁移对应关系。 [启动与注册](../../fundamentals/startup-and-registration.md) · [6.4.0-preview.1 导航迁移](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#layout)

| 读者任务 | 对应小节 |
| --- | --- |
| 展开子菜单，或针对当前订单执行命令 | [10.1 菜单](./menu.md) |
| 展开导航树并切换目的页 | [10.2 导航菜单](./nav-menu.md) |
| 展示当前位置并回到某一父级 | [10.3 面包屑](./breadcrumb.md) |
| 展示流程进度、完成和异常状态 | [10.4 步骤条](./steps.md) |
| 切换内容页、操作标签和查找溢出项 | [10.5 标签页与标签栏](./tabs.md) |
| 根据页码与页大小查询同一批记录 | [10.6 分页](./pagination.md) |
