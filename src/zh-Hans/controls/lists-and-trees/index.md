---
title: 列表与树
---

仓库队列按平面列表选择，派送路线按父子节点展开。给每条记录分配稳定的键，随后试一次跨页选择、一次行回收和一次异步展开。重新看到同一条记录时，应能从业务数据恢复选择和详情。

示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 在带有禁用项的选择列表中，用键盘选中有效队列 | [19.1 选择列表](./list-box.md) |
| 对派送记录分组，展开行内详情并切页 | [19.2 内容列表](./list-view.md) |
| 展开仓库节点，核对异步加载次数并选中子项 | [19.3 树视图](./tree-view.md) |
| 从指定入口打开树浮层，关闭后读回已选路线 | [19.4 树与浮层](./floatable-tree-view.md) |
