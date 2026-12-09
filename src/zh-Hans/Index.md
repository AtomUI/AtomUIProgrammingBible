---
title: AtomUI 编程手册
---

AtomUI 是基于 Avalonia 的开源控件库。使用 C# 和 AXAML，你可以为 Windows、macOS 和 Linux 桌面应用构建导航、表单、表格和对话框，并通过设计语言统一这些控件的外观。本手册面向 AtomUI 6.x，从启动第一个应用讲起，也帮助你在已有项目中接入控件、定制主题和处理版本升级。

![AtomUI OSS 品牌横幅，展示 AtomUI 标识和跨平台标志](./images/atomui-oss-cover.webp)

- [AtomUI 项目介绍](./get-started/project-overview.md) · 了解 AtomUI 与 Avalonia 的分工，以及各控件包和平台的适用范围。
- [变更日志](https://github.com/AtomUI/AtomUI/blob/release/6.0/CHANGELOG.zh-CN.md) · 按版本查看框架变更和迁移说明。

## 用 AtomUI 开发桌面应用

**在目标系统上运行同一套应用。** 界面和业务代码可以共用。涉及系统文件选择、窗口装饰或键盘操作时，在应用实际发布的系统上验证这些交互。

**用控件解决具体的界面任务。** 以订单工作台为例，用户先通过菜单进入订单列表，在数据表格中筛选和选择订单，再打开抽屉编辑详情。基础桌面控件覆盖导航、表单和浮层，DataGrid 与 ColorPicker 按需接入。

**让多处界面遵循同一套样式。** 在 Ant Design、PrimeNG 或 Shadcn 中选择一套设计语言，由颜色、圆角和间距等设计令牌统一控件外观。需要突出某个区域时，可以在局部范围调整主题，例如只改变订单详情区的品牌色。

## 从你的项目开始

第一次使用 AtomUI，先[安装 Avalonia 和 AtomUI](./get-started/installation.md)并运行验证窗口，再做一张发货核对单。已有 Avalonia 应用可以从一张现有视图开始接入，保留它的视图模型和命令，再按业务需要加入可选控件包。[项目入门](./get-started/index.md)
