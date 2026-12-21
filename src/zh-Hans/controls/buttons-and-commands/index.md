---
title: 按钮与命令
---

从「保存草稿」开始。普通按钮只发出一次命令，星标按钮还要保留开关状态。把「另存副本」放到分裂按钮的次级菜单后，分别试一次主操作和菜单操作，核对同一次点击只增加一次计数。

本章示例以 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 为准。桌面或 Browser 项目启用 `UseDesktopControls()` 和所选设计语言的桌面取值，并在 AXAML 中声明 `xmlns:atom="https://atomui.net"`。9.1 另注册 Shadcn 桌面取值，供同一命令的亮色对照。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 用户的任务 | 对应小节 |
| --- | --- |
| 保存或提交，并在执行期间给出反馈 | [9.1 按钮](./button.md) |
| 用图标快速执行操作或切换状态 | [9.2 图标按钮](./icon-buttons.md) |
| 打开关联说明或导航到地址 | [9.3 链接按钮](./hyperlink-button.md) |
| 从菜单选操作，或直接执行默认项 | [9.4 下拉与分裂按钮](./dropdown-and-split-buttons.md) |
| 在滚动中使用常驻操作或返回顶部 | [9.5 悬浮按钮](./float-buttons.md) |
