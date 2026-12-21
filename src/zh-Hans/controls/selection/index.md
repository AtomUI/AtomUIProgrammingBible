---
title: 选择控件
---

保存配送方式时需要一个选项，分配打包工位时需要目标侧的键，选择配送区域还要保留父级路径。先写下提交给服务的数据形状，再决定界面要不要搜索、多选或按层级展开。

本章按 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值编写。AXAML 使用 `xmlns:atom="https://atomui.net"`，示例沿用桌面控件的注册入口。 [启动与注册](../../fundamentals/startup-and-registration.md)

## 组合框、选择器与自动完成怎么选

| 控件 | 候选之外的文本 | 选择数量 | 输入和提交 |
| --- | --- | --- | --- |
| [ComboBox](./combo-box-and-select.md) | 开启 `IsEditable` 后可编辑文本。应用自行决定是否保存这段文本。 | 单选 | 编辑结果从 `Text` 读，明确选择的候选从 `SelectedItem` 读。 |
| [Select](./combo-box-and-select.md) | `Single`、`Multiple` 模式从已有选项选择。`Tags` 模式允许把新文本加入选项。 | 单选、多选或标签 | 搜索文字用于筛选，确认后读取 `SelectedOption` 或 `SelectedOptions`。 |
| [AutoComplete](../text-and-numeric-input/auto-complete.md) | 允许继续输入。应用可以接受自由文本，也可以要求确认候选。 | 一次确认一个候选 | 用 `Value` 保存编辑中的文本，用 `SelectedOption` 读取确认的候选。可从远端异步加载建议。 |

例如，订单只能发往已登记的仓库时，用单选 `Select` 并保存仓库 ID。需求改为让用户边写配送备注边获取建议时，用 `AutoComplete`，保留用户最终输入的文字。如果仍是单行的仓库录入，但允许临时手写库名，用可编辑的 `ComboBox` 并为手写文本制定保存规则。

| 读者任务 | 对应小节 |
| --- | --- |
| 勾选若干打包任务并显示全选状态 | [12.1 复选框](./check-box.md) |
| 从几个交付速度中选一项 | [12.2 单选与选项按钮](./radio-and-option-buttons.md) |
| 开启或关闭配送通知 | [12.3 开关](./toggle-switch.md) |
| 切换订单区的视图 | [12.4 分段选择](./segmented.md) |
| 筛选已知仓库并确认一项 | [12.5 组合框与选择器](./combo-box-and-select.md) |
| 按区域层级选择配送范围 | [12.6 级联选择](./cascader.md) |
| 在组织树中找到审核队列 | [12.7 树选择](./tree-select.md) |
| 在待分配和已分配之间移动工位 | [12.8 穿梭选择](./transfer.md) |
