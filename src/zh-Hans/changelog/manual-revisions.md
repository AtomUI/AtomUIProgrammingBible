---
title: 手册修订
---

这里按日期记录读者能看到的手册和示例修订。查框架的发布日期和 API 变更请看[发布记录](./release-notes.md)。

## 2026-12-21

- [第一个应用](../get-started/first-application.md)增加可独立运行的核对单工程。[迁移与兼容性](../extensions-and-deployment/migration-and-compatibility.md)用同一窗口对照 5.1.4 和 6.x 的包引用、注册与点击结果。
- [控件索引](../appendices/control-index.md)修正内容视口的跳转。新增[分隔导航项](../controls/navigation/nav-menu.md)、[紧凑输入候选](../controls/text-and-numeric-input/auto-complete.md)、[切换级联路线](../controls/selection/cascader.md)、[跨月盘点](../controls/date-and-time/calendar.md)、[图像水印](../controls/text-and-images/qr-and-watermark.md)、[卡片网格与页签](../controls/content-display/card-and-group-box.md)、[动态字段](../controls/content-display/descriptions.md)及[标签骨架](../controls/loading-and-feedback/loading-and-skeleton.md)练习。
- [组合框与选择器](../controls/selection/combo-box-and-select.md)区分撤回候选与保留选中值。[局部主题](../theming-and-localization/tokens-and-scoped-theming.md)和[动效](../theming-and-localization/motion-and-transitions.md)补充连续练习所需的恢复步骤。[跨版本升级](./upgrade-path.md)标出 6.3.3 和预览版的搜索、表格和日期属性差异。
- [AI 会话](../ai-support/conversation-ui.md)增加流式生成、中断与重试入口两幅图。[启动工作台](../order-workbench/async-operations-and-feedback.md)区分第一页与总记录数。

本轮以 [6.4.0-preview.1](./releases/6-4-0-preview-1.md) 为教程基线。桌面和 Browser 示例分别使用 .NET 10 和 11。新增[自适应面板](../controls/layout-containers/breakpoints.md)的宽度对照，统一[订单查询](../order-workbench/order-query.md)、[编辑](../order-workbench/order-editing.md)和[提交](../order-workbench/async-operations-and-feedback.md)的范围、抽屉和确认流程。[附录 E](../appendices/terms-and-versions.md)列出源码、历史材料与示例的版本边界。

## 2026-12-12

- [升级路线](./upgrade-path.md)收录 6.0.0–6.3.5 的正式桌面包，补入可由 NuGet 核实的 6.0.4。新增[包与注册](../appendices/packages-and-registration.md)、[控件索引](../appendices/control-index.md)、[平台与宿主](../appendices/platforms-and-hosts.md)、[故障诊断](../appendices/troubleshooting.md)和[术语与版本](../appendices/terms-and-versions.md)。
- [侧栏](../controls/layout-containers/split-view.md)和[验证码输入](../controls/text-and-numeric-input/otp-line-edit.md)增加 Browser 练习。[树与浮层](../controls/lists-and-trees/floatable-tree-view.md)使用默认树呈现器。
- [上传任务](../controls/file-upload/upload-tasks.md)区分取消和移除。[表单校验](../controls/forms/validation.md)和[行编辑](../controls/data-grid/row-editing.md)补充从真实鼠标聚焦开始的键盘验证，避免旧输入混入新提交。
- [开发 AI 会话界面](../ai-support/conversation-ui.md)补充本地模拟流式回复，覆盖停止、失败后重试和会话切换。示例无需模型服务。

## 2026-12-10

- [布局容器](../controls/layout-containers/index.md)等在线示例统一英文默认字体为 Alibaba Sans，更新对应截图和[字体注册说明](../theming-and-localization/fonts-and-icons.md)。
- [表单](../controls/forms/index.md)补充必填、长度校验和提交快照的区别，串联[订单编辑](../order-workbench/order-editing.md)中的抽屉与草稿。

## 2026-12-09

- [迁移与兼容性](../extensions-and-deployment/migration-and-compatibility.md)补入 6.2.15 至 6.3.3 的草稿转换、重启读回和旧版回退步骤。
- [发布与裁剪](../extensions-and-deployment/deployment-and-trimming.md)增加 macOS arm64 上的自包含、裁剪和 NativeAOT 发布物对照。
