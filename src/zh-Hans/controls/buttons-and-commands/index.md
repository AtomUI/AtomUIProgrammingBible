---
title: 按钮与命令
---

从「保存草稿」开始。普通按钮只发出一次命令，星标按钮还要保留开关状态。把「另存副本」放到分裂按钮的次级菜单后，分别试一次主操作和菜单操作，核对同一次点击只增加一次计数。

本章在线示例使用 AtomUI 6.4.2 和 Avalonia 12.2.2。桌面或 Browser 项目启用 `UseDesktopControls()` 和所选设计语言的桌面取值，并在 AXAML 中声明 `xmlns:atom="https://atomui.net"`。本章在线示例只用 Ant Design。需要对比切换设计语言前后的命令状态时，见[24.3 切换主题](../../theming-and-localization/design-languages.md#243-切换主题)。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 用户的任务 | 对应小节 |
| --- | --- |
| 保存或提交，并在执行期间给出反馈 | [9.1 按钮](./button.md) |
| 用图标快速执行操作或切换状态 | [9.2 图标按钮](./icon-buttons.md) |
| 打开关联说明或导航到地址 | [9.3 链接按钮](./hyperlink-button.md) |
| 从菜单选操作，或直接执行默认项 | [9.4 下拉与分裂按钮](./dropdown-and-split-buttons.md) |
| 在滚动中使用常驻操作或返回顶部 | [9.5 悬浮按钮](./float-buttons.md) |
