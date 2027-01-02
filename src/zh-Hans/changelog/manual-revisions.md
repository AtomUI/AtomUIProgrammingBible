---
title: 附录 F　手册修订
---

这里记录正文、示例和图片的修订日期。核对产品版本、依赖和 API 变化，请看[发布记录](./release-notes.md)。

## 2027-01-02

手册中的 91 个在线示例使用 AtomUI 6.4.2。滚动到示例时先显示静态预览，点击 **运行** 后才能操作。含示例的正文页在网络条件允许时会提前缓存基础库。查看源码不会启动示例。

- [按钮](../controls/buttons-and-commands/button.md)改为从两个入口保存草稿，检查忙碌时能否阻止重复保存。[局部主题](../theming-and-localization/tokens-and-scoped-theming.md)和[语义部件](../theming-and-localization/semantic-parts-and-templates.md)在 Ant Design 下对照修改前后的效果。
- [设计语言](../theming-and-localization/design-languages.md)补充首次选择时的加载过程，以及保存、恢复和清除外观偏好的操作。重新运行可分别核对草稿计数和主题。
- [搜索框](../controls/text-and-numeric-input/search-edit.md)补充按键与点击的请求计数。[文件选择与拖放](../controls/file-upload/file-selection-and-drop.md)说明样例文件的字节数和准入结果。

## 2026-12-30

[变更日志](./index.md)补充 6.4.0-preview.2、6.4.0 与 6.4.1 的发布记录，可按版本号和发布日期查阅历史版本。升级项目时，可从[跨版本升级](./upgrade-path.md)选择路线，或在 [API 变更清单](./api/6-4-0.md)中查找旧成员。

## 2026-12-21

**教程基线**　桌面和 Browser 示例对齐 [6.4.0-preview.1](./releases/6-4-0-preview-1.md) 与 Avalonia 12.2.2。桌面使用 .NET 10，Browser 使用 .NET 11。[附录 E](../appendices/terms-and-versions.md)列出版本边界。

### 变更日志与升级示例

- [发布记录](./release-notes.md)恢复原有横幅，按版本补充新特性、故障表现和升级动作。可从[旧名称](./by-component.md)查到具体替换，或从[跨版本升级](./upgrade-path.md)查主题转换、上传事件和框架目标。
- [第一个应用](../get-started/first-application.md)附完整的发货核对单。[迁移与兼容性](../extensions-and-deployment/migration-and-compatibility.md)增加 5.1.4 与 6.x 的同窗口对照，和后面的草稿迁移分开操作。

### 示例更新

<!-- docskit:table stack -->

| 练习 | 可以观察什么 |
| --- | --- |
| [自适应面板](../controls/layout-containers/breakpoints.md)、[导航菜单](../controls/navigation/nav-menu.md) | 宽度变化时的紧凑入口、分隔线两侧的页面选择 |
| [自动完成](../controls/text-and-numeric-input/auto-complete.md)、[级联选择](../controls/selection/cascader.md) | 紧凑输入框的候选位置、替换分支后重新选择 |
| [日历](../controls/date-and-time/calendar.md)、[水印](../controls/text-and-images/qr-and-watermark.md) | 盘点范围跨月、文字和图像水印分区绘制 |
| [卡片](../controls/content-display/card-and-group-box.md)、[描述列表](../controls/content-display/descriptions.md)、[加载与占位](../controls/loading-and-feedback/loading-and-skeleton.md) | 网格和页签、动态增删字段、加载完成后恢复同一组控件 |
| [AI 会话](../ai-support/conversation-ui.md) | 补充生成中与失败后的两幅图，区分停止、重试和完整结束 |

### 勘误

- [控件索引](../appendices/control-index.md)中的 ContentViewport 现在指向第 6.2 节。[组合框与选择器](../controls/selection/combo-box-and-select.md)明确编辑文字后按 Esc，旧选择不会自动恢复。
- [局部主题](../theming-and-localization/tokens-and-scoped-theming.md)、[动效](../theming-and-localization/motion-and-transitions.md)与[本地化](../theming-and-localization/localization.md)补上连续练习的起始状态。
- [订单查询](../order-workbench/order-query.md)、[编辑](../order-workbench/order-editing.md)和[提交](../order-workbench/async-operations-and-feedback.md)统一了日期范围和抽屉流程。三笔订单分两页，第一页两笔。

## 2026-12-12

- [升级路线](./upgrade-path.md)补入早期正式版本与 6.0.4。新增[包与注册](../appendices/packages-and-registration.md)、[控件索引](../appendices/control-index.md)、[平台与宿主](../appendices/platforms-and-hosts.md)、[故障诊断](../appendices/troubleshooting.md)和[术语与版本](../appendices/terms-and-versions.md)。
- [侧栏](../controls/layout-containers/split-view.md)、[验证码](../controls/text-and-numeric-input/otp-line-edit.md)增加 Browser 练习，[树与浮层](../controls/lists-and-trees/floatable-tree-view.md)改用默认树呈现器。
- [上传任务](../controls/file-upload/upload-tasks.md)区分取消和移除。[表单校验](../controls/forms/validation.md)及[行编辑](../controls/data-grid/row-editing.md)从鼠标聚焦开始验证全选和退格。
- [开发 AI 会话界面](../ai-support/conversation-ui.md)增加本地流式回复，无需模型服务。

## 2026-12-10

[布局容器](../controls/layout-containers/index.md)等 Browser 示例使用 Alibaba Sans 显示英文，见[字体注册](../theming-and-localization/fonts-and-icons.md)。[表单](../controls/forms/index.md)补充必填、长度与提交快照的区别，衔接[订单编辑](../order-workbench/order-editing.md)。

## 2026-12-09

[迁移与兼容性](../extensions-and-deployment/migration-and-compatibility.md)最初用 6.2.15 与 6.3.3 演示草稿转换、重启和回退。当前 After 工程已更新到预览版。[发布与裁剪](../extensions-and-deployment/deployment-and-trimming.md)补充 macOS arm64 自包含、裁剪和 NativeAOT 制品对照。
