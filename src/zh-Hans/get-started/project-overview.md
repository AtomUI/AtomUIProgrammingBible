---
title: 项目概览
---

AtomUI 为使用 C# 和 AXAML 的 Avalonia 桌面应用提供控件、设计语言与主题工具。如果你要做一个工作台，可以用导航菜单切换页面，用数据表格查询订单，再在抽屉里编辑订单详情。读完本章，你可以判断项目需要哪些 AtomUI 包、应该在哪种宿主上验证界面，并找到下一步的接入示例。

## 1.1 项目定位

Avalonia 提供布局、数据绑定、输入、渲染与应用宿主。AtomUI 在这些基础能力上提供桌面应用常用的控件和交互，例如分裂按钮、日期范围选择和局部抽屉。应用自己定义业务状态、校验和命令，控件把这些状态呈现给用户，并把交互传给应用。已有 Avalonia 应用可以在原有视图里按需使用 AtomUI 控件。

## 1.2 框架与设计语言

同一个按钮（`Button`）可以绑定视图模型的保存命令。控件负责在用户操作时执行命令，设计语言和相应的取值包决定按钮在正常、悬停或禁用时的颜色、间距和圆角。

AtomUI 提供 Ant Design、PrimeNG 和 Shadcn 三种平级的设计语言。为应用启用所需语言及控件取值包后，可以在同一套视图中切换语言，也可以沿用当前语言调整品牌色或明暗模式。保存命令仍由原来的视图模型提供。[设计语言包指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/theming/design-language-packages.md)

## 1.3 项目组成

| 项目需要 | 对应包或组件 |
| --- | --- |
| 主题、设计令牌、动效及共享控件基础 | `AtomUI.Core`、`AtomUI.Controls.Shared` 和 `AtomUI.Controls`。桌面应用通常由控件和取值包传递引用。 |
| 导航、表单、抽屉等桌面控件 | `AtomUI.Desktop.Controls`。按所选设计语言引入对应取值包，例如 `AtomUI.Desktop.Controls.Themes.AntDesign`。 |
| 数据表格和颜色选择器 | 按需启用 `AtomUI.Desktop.Controls.DataGrid` 和 `AtomUI.Desktop.Controls.ColorPicker`。两者各有对应的取值包。 |
| 图标或控件开发工具 | `AtomUI.Icons.AntDesign` 提供 Ant Design 图标。`AtomUI.Generator` 在编译时生成控件注册、令牌及本地化所需的代码。 |

## 1.4 支持平台

| 使用场景 | 选择与验证方式 |
| --- | --- |
| Windows、macOS 或 Linux 桌面应用 | 使用桌面宿主。需要原生窗口、系统文件选择或辅助功能时，在应用实际要交付的操作系统上验证。 |
| 浏览器中体验控件 | 使用 Browser Gallery 观察单视图案例。自 6.3.5 起支持侧栏、验证码输入和默认树浮层呈现器，原生窗口和桌面系统操作按各自宿主验证。 [6.4.0-preview.1 Browser 升级](../extensions-and-deployment/migration-and-compatibility.md) |
| iOS 或 Android 应用 | 以独立的 AtomUI.Mobile 项目为入口，按该项目说明选择移动端控件与宿主。 |

[AtomUI.Mobile](https://github.com/AtomUI/AtomUI.Mobile)

## 1.5 典型应用

以订单工作台为例。面包屑（`Breadcrumb`）标明当前所在的订单查询页，数据表格（`DataGrid`）显示筛选结果。点击某笔订单的「编辑」，在右侧抽屉（`Drawer`）中打开表单（`Form`）。表单编辑草稿，取消时保留列表中的原值，保存成功后更新该行。打开抽屉时，查询条件、列表和当前页仍然可见。

![订单工作台左侧显示面包屑、查询条件和订单列表，右侧抽屉打开 ORD-1001](./images/workbench-overview.webp)

*macOS 桌面运行画面。编辑「办公耗材」时，可以对照左侧的订单号、原名称和日期。*

面包屑、抽屉和表单来自同一桌面控件包，表格按需引入 DataGrid。选定设计语言后，为桌面控件和 DataGrid 分别引用该语言的取值包，使列表与详情使用同一套外观规则。可以先练习搜索、日期筛选和分页，再接入异步保存与删除确认。[订单查询](../order-workbench/order-query.md) · [异步操作与反馈](../order-workbench/async-operations-and-feedback.md)

## 1.6 开发者资源

- **新建桌面应用。** 从空目录安装模板和控件包，打开窗口并验证 AtomUI 按钮。[安装 Avalonia 和 AtomUI](./installation.md)
- **接入已有项目。** 从应用的 `AppBuilder` 入手，保留原有主题和视图模型，按需接入桌面控件与 DataGrid。[接入已有项目](./existing-application.md)
- **查看可运行示例。** 在桌面 Gallery 中体验控件及其状态，在手册示例库查看独立工程的源码与依赖。[运行桌面 Gallery](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/README.zh-CN.md#体验所有控件) · [手册示例](https://github.com/AtomUI/AtomUI.ManualExamples)
- **查询 API 或升级信息。** 先核对应用引用的 AtomUI 版本，再查 API 或版本变更。[API Reference](https://www.atomui.net/reference/AtomUIOSS/6.0-snapshot) · [框架发布记录](https://github.com/AtomUI/AtomUI/releases)

> [!TIP]
> API 快照早于应用依赖时，可以在对应发行标签的源码中核对成员。
