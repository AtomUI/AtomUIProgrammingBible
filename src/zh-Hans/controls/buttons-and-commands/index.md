---
title: 按钮与命令
---

给订单页面加入操作时，先确定用户要直接执行命令、决定一个持续状态，还是选择下一步。按钮的视觉优先级、激活方式与命令是否可执行，可以分别设计。

本章示例以 AtomUI 6.3.3、Avalonia 12.2.1 为准。桌面或 Browser 项目启用 `UseDesktopControls()` 和所选设计语言的桌面取值，并在 AXAML 中声明 `xmlns:atom="https://atomui.net"`。9.1 另注册 Shadcn 桌面取值，供同一命令的亮色对照。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 用户的任务 | 对应小节 |
| --- | --- |
| 保存或提交，并在执行期间给出反馈 | [9.1 按钮](./button.md) |
| 用图标快速执行操作或切换状态 | [9.2 图标按钮](./icon-buttons.md) |
| 打开关联说明或导航到地址 | [9.3 链接按钮](./hyperlink-button.md) |
| 从菜单选操作，或直接执行默认项 | [9.4 下拉与分裂按钮](./dropdown-and-split-buttons.md) |
| 在滚动中使用常驻操作或返回顶部 | [9.5 悬浮按钮](./float-buttons.md) |
