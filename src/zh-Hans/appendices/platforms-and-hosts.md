---
title: 附录 C　平台与宿主
---

先看页面由谁承载，再选要验证的交互。名称里含有 `Desktop` 的程序集也可以为 Browser 单视图提供控件。独立窗口、操作系统菜单、文件选择器和剪贴板仍由具体宿主决定。

## 选择宿主

| 任务 | 桌面窗口 | Browser 单视图 | 阅读入口 |
| --- | --- | --- | --- |
| 启动页面 | `IClassicDesktopStyleApplicationLifetime.MainWindow` | `ISingleViewApplicationLifetime.MainView` | [4.1 宿主职责](../fundamentals/startup-and-registration.md) |
| 侧栏和页面布局 | 窗口缩放后检查正文留位 | 6.4.0-preview.1 可以直接打开 `SplitView`，注意嵌入视口宽度 | [8.7 侧栏](../controls/layout-containers/split-view.md) |
| 验证码和输入法 | 测试真实键盘、组合输入和跨应用粘贴 | 6.4.0-preview.1 支持 `OtpLineEdit`，粘贴受页面权限影响 | [11.5 验证码输入](../controls/text-and-numeric-input/otp-line-edit.md) |
| 附件 | 文件选择、目录和系统拖放分别测试 | 通过浏览器选择文件，按内容源打开流 | [15.1 文件选择与拖放](../controls/file-upload/file-selection-and-drop.md) |
| 菜单、提示和树浮层 | 检查原生弹层和显示器工作区 | 使用单视图覆盖层，6.4.0-preview.1 可使用默认树呈现器 | [22.2 基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) · [22.3 菜单与树浮层](../controls/overlays-and-dialogs/menu-and-tree-flyouts.md) |
| 预览图片 | 可打开独立预览窗口，检查模态关系和置顶 | 在可见视图内展示覆盖层 | [17.5 图片预览](../controls/text-and-images/image-preview.md) |
| 弹出确认 | 根据所有者及模态需求选择对话框或消息框 | 留在当前视图的覆盖层 | [22.6 对话框与消息框](../controls/overlays-and-dialogs/dialog-and-message-box.md) |
| 启动屏 | 可由独立启动窗口交接给主窗口 | 在视图中展示加载和就绪状态 | [23.2 启动屏](../controls/desktop-windows/splash.md) |
| 系统标题栏 | 检查最小化、全屏、拖动和系统按钮 | 浏览器掌管外层窗口，示例只控制页面内容 | [23.1 窗口与标题栏](../controls/desktop-windows/window-and-title-bar.md) |

面向移动端应用时单独查看 [AtomUI.Mobile](https://github.com/AtomUI/AtomUI.Mobile) 的控件、目标框架与宿主说明。桌面程序集的适用范围不能直接推及移动端。

## 在 macOS 上检查原生窗口

本节保留上一稳定版的实测边界。预览版调整了 macOS 实时缩放时的标题栏按钮位置和 Windows 10 顶部边框。升级后需在目标桌面拖动缩放并复查窗口边缘。以下操作在 macOS 27.2.1、Apple Silicon、2 倍缩放下以 AtomUI 6.3.5、Avalonia 12.2.1 的桌面应用复验。屏幕坐标只用于判断边界。换显示器后应重新取得工作区。

1. **锚定与边缘。** 在窗口中央和靠近屏幕右边缘各打开一次菜单、工具提示和带备注框的弹层。三个内容根都位于原生 `PopupRoot` 内。在右侧余量不足时，右置提示移到按钮左侧。检查实际内容矩形位于当前屏幕工作区，关闭备注框后输入焦点回到按钮。参见 [10.1 菜单](../controls/navigation/menu.md)、[22.1 工具提示](../controls/overlays-and-dialogs/tooltip.md)。
2. **图片预览。** 给单图及图组设置 `IsDialogModal=True`，分别关闭和开启 `IsDialogTopmost`。打开后核对 `Owner` 是发起窗口。单图放大一次，倍率从 1 变为 1.5。图组点下一张，索引从 0 变为 1。通过预览控件将 `IsOpen` 设为 `false`，等窗口关闭后检查原触发控件获得焦点。
3. **跨窗口反馈。** 给发货窗口和盘点窗口分别创建消息及通知管理器。用不同的订单说明发出消息，确认两组互不混用。释放第一组并关闭发货窗口后，盘点窗口仍能新建和关闭通知。参见 [21.5 即时消息与通知](../controls/loading-and-feedback/message-and-notification.md)。
4. **键盘操作。** 在 [31.3 保存与取消](../order-workbench/order-editing.md) 中聚焦订单的编辑按钮，按空格打开抽屉。在名称框按 Command+A、Backspace，按 Tab 依次经过重置、取消和保存，按空格提交。必填失败后焦点应回到名称框。输入有效名称再保存，核对订单列表与焦点返回位置。需要评估朗读效果时，用 VoiceOver 在实际应用中检查名称、错误和操作顺序。

## 按交付平台复验

| 平台 | 常用 RID 示例 | 需要保留的检查条件 |
| --- | --- | --- |
| macOS | `osx-arm64` | 使用实际架构的发布物，检查标题栏、全屏、窗口所有者、键盘焦点和字体回退。 |
| Windows | `win-x64` | 在目标系统检查缩放、窗口命令、输入法与系统文件选择，包含取消路径。 |
| Linux | `linux-x64` | 记录桌面环境、显示协议和字体来源，检查窗口装饰、链接启动与发布物依赖。 |
| Browser | `browser-wasm` | 以 HTTP 加载同一批静态资源，检查普通文本和验证码的组合输入、嵌入高度、离页和重新加载。 |

Windows 和 Linux 两行给出目标系统的复验方法。本文的桌面实测范围为 macOS。需要比较自包含、裁剪与 NativeAOT 时，按 [35.4 目标平台验证](../extensions-and-deployment/deployment-and-trimming.md) 直接从各自发布目录启动。
