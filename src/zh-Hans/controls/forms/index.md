---
title: 表单
---

打开 `ORD-1001`，清空订单名称，提交一次，再点重置。这个流程需要三份信息分别保留。`InitialValues` 提供重置起点，`FormItem.FieldName` 标识正在编辑的字段，`Form` 校验通过后才把提交值交给应用。

本章使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。表单随 `AtomUI.Desktop.Controls` 注册，AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 显示订单名称和核对备注，安排标签、输入框和按钮 | [16.1 字段与布局](./fields-and-layout.md) |
| 限制名称不能为空或超长，在字段下显示错误 | [16.2 字段校验](./validation.md) |
| 读取提交值，把正在编辑的字段恢复到初始状态 | [16.3 提交与重置](./submit-and-reset.md) |

三节共用订单 `ORD-1001` 的表单示例。将表单放进抽屉并保存到工作台列表的完整流程见[订单编辑](../../order-workbench/order-editing.md)。
