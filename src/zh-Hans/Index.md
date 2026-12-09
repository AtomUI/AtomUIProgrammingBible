---
title: AtomUI 编程手册
---

AtomUI 是面向 Avalonia 桌面应用的开源 .NET 控件库。它把 Ant Design 6.0 的视觉语言和交互方式带到 Windows、macOS 和 Linux，也提供 PrimeNG 和 Shadcn 设计语言。使用 C# 和 AXAML，你可以用它搭建管理工具、编辑器和数据工作台。本手册适用于 **AtomUI 6.x**。

![AtomUI OSS 品牌横幅，展示 AtomUI 标识和跨平台标志](./images/atomui-oss-cover.webp)

- [AtomUI 项目介绍](./get-started/project-overview.md) · 了解 AtomUI 与 Avalonia 的分工，以及各控件包和平台的适用范围。
- [变更日志](https://github.com/AtomUI/AtomUI/blob/release/6.0/CHANGELOG.zh-CN.md) · 按版本查看框架变更和迁移说明。

## AtomUI 的主要特性

### 跨平台桌面开发

Avalonia 负责窗口宿主、布局、输入和渲染，AtomUI 在其上提供控件与主题。应用可以在不同桌面系统上复用视图、绑定和视图模型。文件选择、窗口装饰等系统相关的交互，在实际交付的系统上检查。

![AtomUI Gallery 在 macOS、Linux 和 Windows 上展示进度控件，右侧为 AtomUI 移动端探索页](./images/atomui-gallery.svg)

*桌面 Gallery 界面示意，三个桌面窗口展示同一组线形与环形进度条。右侧移动端界面由独立项目提供。* [AtomUI.Mobile](https://github.com/AtomUI/AtomUI.Mobile)

### 面向业务界面的控件

桌面控件覆盖布局、导航、输入、表单和操作反馈。以本手册的订单工作台为例，用户通过导航菜单（`NavMenu`）找到订单页，在数据表格（`DataGrid`）中选择一行，再打开抽屉（`Drawer`）修改表单（`Form`）。取消时保留原订单，保存后在原列表看到更新。

### 一套控件，多种设计语言

不同设计语言共用控件和交互接口。例如，「保存」按钮在三种设计语言中都能绑定同一条命令。应用启用所需语言和相应取值包后，可以换用另一套外观，原有视图模型和保存逻辑继续使用。[设计语言包指南](https://github.com/AtomUI/AtomUI/blob/release/6.0/docs/guides/theming/design-language-packages.md)

### 按品牌和作用范围定制主题

设计令牌（Design Token）集中表达颜色、圆角和间距等样式值。以 Ant Design 的主色为例，设置品牌色后，主题会推导悬停、按下等状态色。应用也可以用 `ThemeConfigProvider` 只调整某个区域，例如让详情面板使用独立的品牌色。[主题定制指南](https://github.com/AtomUI/AtomUI/blob/release/6.0/docs/guides/theming/customization.md)

### 按需组合控件包

一般桌面应用先选择主控件包对应的取值包。例如，使用 Ant Design 时，从 `AtomUI.Desktop.Controls.Themes.AntDesign` 开始。业务需要数据表格或颜色选择器时，再引入相应的 DataGrid 或 ColorPicker 取值包，并在启动时启用对应控件。[包与宿主说明](./get-started/project-overview.md)

## 开始使用

| 你现在想做什么 | 从哪里开始 |
| --- | --- |
| 从空目录运行第一个窗口 | [安装 Avalonia 和 AtomUI](./get-started/installation.md)。点击验证按钮，确认 AtomUI 已启用。 |
| 在已有 Avalonia 应用中加入控件 | [项目入门](./get-started/index.md)。先核对依赖，再在现有视图中接入一个 AtomUI 控件。 |
| 先看控件效果 | [AtomUI Gallery](https://github.com/AtomUI/AtomUI/blob/release/6.0/README.zh-CN.md#体验所有控件)。在桌面演示中查看控件外观和交互。 |

## 开源与社区

感谢 Gitee 对 AtomUI OSS 的认可。欢迎在项目仓库反馈问题或建议，提交问题时附上 AtomUI、Avalonia 版本和一个能复现现象的示例。[项目源码](https://github.com/AtomUI/AtomUI) · [问题反馈](https://github.com/AtomUI/AtomUI/issues)
