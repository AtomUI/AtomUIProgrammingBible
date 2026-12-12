---
title: 表单
---

编辑订单时，用表单 `Form` 集中管理字段的初始值、校验和提交。每个表单项 `FormItem` 将输入控件与字段名、标签和规则关联，应用通过提交事件取得通过校验的值。

本章使用 AtomUI 6.3.5、Avalonia 12.2.1 和 Ant Design 桌面取值。表单随 `AtomUI.Desktop.Controls` 注册，AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 显示订单名称和核对备注，安排标签、输入框和按钮 | [16.1 字段与布局](./fields-and-layout.md) |
| 限制名称不能为空或超长，在字段下显示错误 | [16.2 字段校验](./validation.md) |
| 读取提交值，把正在编辑的字段恢复到初始状态 | [16.3 提交与重置](./submit-and-reset.md) |

三节共用订单 `ORD-1001` 的表单示例。将表单放进抽屉并保存到工作台列表的完整流程见[订单编辑](../../order-workbench/order-editing.md)。
