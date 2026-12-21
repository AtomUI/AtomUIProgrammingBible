---
title: 浮层与对话框
---

把订单备注放在按钮旁，把编辑表单限制在右侧，把删除确认交给模态对话框。三个场景分别需要锚点、局部容器和明确的关闭结果。先确定宿主，再配置位置、遮罩与焦点归还。

本章使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

## 按任务选择浮层

| 读者现在要做什么 | 入口与宿主 | 改变选择的条件 |
| --- | --- | --- |
| 编辑右侧订单详情期间仍需使用左侧列表 | 用 `Drawer`，通过 `OpenOn` 限定右侧详情区域，并关闭遮罩。 [抽屉](./drawer.md) | 若必须先完成一个模态决定，采用对话框。 |
| 必须先在所属窗口完成确认才能继续 | 用模态 `Dialog`，明确选择覆盖层或独立窗口。 [对话框与消息框](./dialog-and-message-box.md) | 若动作只需在触发点附近确认一次，采用气泡确认。 |
| 在当前触发按钮旁确认归档等单次操作 | 用 `PopupConfirm`，将写入动作接到确认事件。 [气泡确认](./popup-confirm.md) | 若要持续编辑多项详情并保留页面上下文，采用局部抽屉。 |

## 本章小节

- [22.1 工具提示](./tooltip.md)
- [22.2 基础弹层](./popups-and-flyouts.md)
- [22.3 菜单与树浮层](./menu-and-tree-flyouts.md)
- [22.4 气泡确认](./popup-confirm.md)
- [22.5 抽屉](./drawer.md)
- [22.6 对话框与消息框](./dialog-and-message-box.md)
