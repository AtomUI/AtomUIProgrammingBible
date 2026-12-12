---
title: 桌面窗口
---

从启动订单工作台到关闭它，有三段生命周期需要分别处理。窗口负责承载页面、标题栏和系统操作，启动屏负责在工作台就绪前反馈进度，ReactiveUI 窗口负责随视图加载和卸载管理视图模型订阅。本章使用 AtomUI 6.3.5、Avalonia 12.2.1 和 Ant Design 桌面取值，示例英文使用 Alibaba Sans。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 要实现的行为 | 入口 | 验证宿主 |
| --- | --- | --- |
| 在窗口上放置应用操作，保留拖动及系统按钮 | `Window`、`WindowTitleBar` | 桌面 |
| 启动期间报告进度，首帧出现后交接给主窗口 | `UseSplash(...)`、`UseMainWindow(...)` | 桌面 |
| 在页面内显示启动进度和错误 | `Splash`、`SplashDefaultTheme` | Browser 或桌面 |
| 随窗口加载、切换模型和关闭回收订阅 | `ReactiveWindow<TViewModel>` | 桌面 |

## 本章小节

- [23.1 窗口与标题栏](./window-and-title-bar.md)
- [23.2 启动屏](./splash.md)
- [23.3 ReactiveUI 窗口](./reactive-window.md)
