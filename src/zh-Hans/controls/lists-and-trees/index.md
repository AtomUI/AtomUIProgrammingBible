---
title: 列表与树
---

用列表呈现同级选项或记录，用树呈现父子关系。本章围绕仓库复核队列和派送路线，演示怎样读取列表选择、展开行内详情、按需加载子节点，以及在浮层关闭后保留已选路线。

示例使用 AtomUI 6.3.5、Avalonia 12.2.1 和 Ant Design 桌面取值。AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 在带有禁用项的选择列表中，用键盘选中有效队列 | [19.1 选择列表](./list-box.md) |
| 对派送记录分组，展开行内详情并切页 | [19.2 内容列表](./list-view.md) |
| 展开仓库节点，核对异步加载次数并选中子项 | [19.3 树视图](./tree-view.md) |
| 从指定入口打开树浮层，关闭后读回已选路线 | [19.4 树与浮层](./floatable-tree-view.md) |
