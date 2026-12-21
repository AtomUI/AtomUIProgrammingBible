---
title: AtomUI 编程手册
---

AtomUI 是面向 Avalonia 桌面应用的开源 .NET 控件库，支持 Windows、macOS 和 Linux。本手册沿 6.x 系列维护，当前教程和示例使用 **AtomUI 6.4.0-preview.1** 与 **Avalonia 12.2.2**。初次接入从 Ant Design 开始，随后可切换其他设计语言。

![AtomUI OSS 品牌横幅，展示 AtomUI 标识和跨平台标志](./images/atomui-oss-cover.webp)

- [AtomUI 项目介绍](./get-started/project-overview.md) · 了解 AtomUI 与 Avalonia 的分工，以及各控件包和平台的适用范围。
- [变更日志](./changelog/index.md) · 已用 6.3.5 的应用请先核对[预览版迁移表](./changelog/releases/6-4-0-preview-1.md)，再按项目使用的控件重编扩展和 AXAML。

## 一套控件，多种设计语言

AtomUI 将控件实现与设计语言分开。以「保存」按钮为例，切换设计语言后，按钮仍绑定同一条保存命令，颜色、圆角、间距和状态反馈则按所选语言呈现。

- **控件包**提供控件 API、行为与默认模板，并声明控件所需的设计令牌（Design Token）。
- **设计语言包**定义全局设计令牌的默认值和推导规则，例如如何从主色生成一组状态色。
- **取值包**连接控件包与设计语言包，为控件的设计令牌提供该语言下的具体取值规则。

Ant Design、PrimeNG 和 Shadcn 各有独立的语言包和取值包。应用可以单独启用其中任一种，也可以启用多种语言并配齐各自的控件取值包，在运行时切换。[设计语言架构](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/systems/theming/design-languages.md) · [设计语言包指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/theming/design-language-packages.md)

### 默认设计语言 Ant Design

AtomUI 以**尽可能在原生桌面应用中复现 Ant Design 6 的设计理念**为目标，把视觉层级、信息密度和交互反馈落实到控件细节。例如，主按钮使用 Ant Design 的悬停色和按下色，紧凑模式沿用 Ant Design 的密度规则调整控件尺寸和间距。本手册的入门示例采用 Ant Design。

## AtomUI 的主要特性

### 跨平台桌面开发

Avalonia 负责窗口宿主、布局、输入和渲染，AtomUI 在其上提供控件与主题。应用可以在不同桌面系统上复用视图、绑定和视图模型。文件选择、窗口装饰等系统相关的交互，在实际交付的系统上检查。

![AtomUI Gallery 在 macOS、Linux 和 Windows 上展示进度控件，右侧为 AtomUI 移动端探索页](./images/atomui-gallery.svg)

*桌面 Gallery 界面示意，三个桌面窗口展示同一组线形与环形进度条。右侧移动端界面由独立项目提供。* [AtomUI.Mobile](https://github.com/AtomUI/AtomUI.Mobile)

### 面向业务界面的控件

桌面控件覆盖布局、导航、输入、表单和操作反馈。以本手册的订单工作台为例，用户通过侧栏导航（`SideNav`）找到订单页，在数据表格（`DataGrid`）中选择一行，再打开抽屉（`Drawer`）修改表单（`Form`）。取消时保留原订单，保存后在原列表看到更新。

### 按品牌和作用范围定制主题

选定设计语言后，应用可以进一步定制品牌色、明暗和密度。以 Ant Design 为例，设置品牌主色后，由它推导的状态色也会随之更新。应用可以用 `ThemeConfigProvider` 为具体区域设置局部主题，例如让详情面板采用独立的品牌色。[主题定制指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/theming/customization.md)

### 按需组合控件包

使用 Ant Design 的桌面应用可以从 `AtomUI.Desktop.Controls.Themes.AntDesign` 开始。该取值包会引入桌面控件和 Ant Design 语言包，应用在启动配置中启用它们。需要数据表格或颜色选择器时，再添加同一设计语言下的 DataGrid 或 ColorPicker 取值包，并启用对应控件包。[包与宿主说明](./get-started/project-overview.md)

## 开始使用

| 你现在想做什么 | 从哪里开始 |
| --- | --- |
| 从空目录运行第一个窗口 | [安装 Avalonia 和 AtomUI](./get-started/installation.md)。点击验证按钮，确认 AtomUI 已启用。 |
| 已经跑通验证窗口，想做一个完整练习 | [第一个应用](./get-started/first-application.md)。把验证窗口改成可以勾选、取消和重置的发货核对单。 |
| 在已有 Avalonia 应用中加入控件 | [项目入门](./get-started/index.md)。先核对依赖，再在现有视图中接入一个 AtomUI 控件。 |
| 用 AI 助手开发 AtomUI 应用 | [AI 支持](./ai-support/index.md)。核对目标版本的控件 API，再编译并在窗口中验证。 |
| 理解注册、绑定、输入和宿主 | [框架原理](./fundamentals/index.md)。用同一个示例观察启动、取消编辑、滚动接力与弹层。 |
| 先看控件效果 | [AtomUI Gallery](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/README.zh-CN.md#体验所有控件)。在桌面演示中查看控件外观和交互。 |

## 查控件和处理问题

- [控件索引](./appendices/control-index.md)按中文用法、.NET 类型或 Gallery 名称查找示例。[包与注册](./appendices/packages-and-registration.md)列出配套取值包和注册入口。
- 输入候选较多时，先比较[选择控件](./controls/selection/index.md)。要让用户确认或保留页面上下文时，比较[浮层与对话框](./controls/overlays-and-dialogs/index.md)。
- 在不同系统部署时，查[平台与宿主](./appendices/platforms-and-hosts.md)和[故障诊断](./appendices/troubleshooting.md)。旧项目可以从[术语与版本](./appendices/terms-and-versions.md)进入[跨版本升级](./changelog/upgrade-path.md)。

## 开源与社区

AtomUI OSS 入选 2024 年 Gitee 最有价值开源项目（GVP），并获 AtomGit G-Star 项目毕业认证。

![AtomUI OSS 的 2024 年 Gitee GVP 证书](./images/atomui-gitee-gvp.webp "75%")

![AtomUI OSS 的 AtomGit G-Star 项目毕业认证证书](./images/atomui-atomgit-gstar.webp "75%")

欢迎在项目仓库反馈问题或建议。提交问题时，请附上 AtomUI、Avalonia 版本和一个能复现现象的示例。[项目源码](https://github.com/AtomUI/AtomUI) · [问题反馈](https://github.com/AtomUI/AtomUI/issues)
