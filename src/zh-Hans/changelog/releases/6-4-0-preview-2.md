---
title: AtomUI 6.4.0-preview.2 · 页签菜单与紧凑布局
---

预览版 · 2026-12-22（桌面包，北京时间） · 从 [6.4.0-preview.1](./6-4-0-preview-1.md) 升级

配套 Avalonia `12.2.2`，支持 .NET 8、10 和 11。

本版增加页签菜单和批量关闭操作。已基于本版开发的项目可查阅 [6.4.0 正式版](./6-4-0.md)的最终行为变化。

[迁移指南](../guides/6-4-0-preview-2.md) · [API 变更清单](../api/6-4-0-preview-2.md) · [English](https://github.com/AtomUI/AtomUI/blob/v6.4.1/docs/releases/6.4.0-preview.2-api-changes.md)

<!-- docskit:heading notice -->

## 破坏性变更

- **页签关闭权限**　`TabControl` 和 `TabStrip` 依次采用容器显式设置、数据项设置和宿主默认值。需要继承宿主设置时，省略 `TabItemData.IsClosable`。显式设为 `false` 会保护该页签。
- **生成代码**　控件库、设计语言、规则包和图标的部分公开成员补充了可空标注。使用 API 基线的项目需检查生成签名及重写成员，重新生成并编译相关包。

<!-- docskit:heading feature -->

## 新增功能

- 设置 `IsTabContextMenuEnabled` 启用本地化页签菜单。可批量关闭其他页签，或关闭目标前后的页签。
- 使用 `SideNav.PopupMinWidth` 设置折叠菜单和级联子菜单的最小宽度。

<!-- docskit:heading fix -->

## 问题修复

- 修复按内容定宽的输入框和可编辑组合框在清空后光标消失的问题。
- 修复紧凑高度下部分控件文字被裁切、附加项错位的问题。
- 修复 macOS 上窗口所在显示器刷新率低于主屏时拖动缩放卡顿的问题。

## 重建与发布

将控件、主题、语言包和生成器统一到 `6.4.0-preview.2`。独立字体包保持 `6.3.2`。还原依赖，编译应用和 AXAML，重新发布裁剪或 NativeAOT 应用。

## 升级验证

在允许关闭页签的宿主中，给一个页签显式设置 `IsClosable = false`。执行“关闭全部”后，受保护的页签应保留。再切换宿主的默认权限，确认未显式设置权限的页签跟随宿主变化。

## 版本依据

[桌面包](https://www.nuget.org/packages/AtomUI.Desktop.Controls/6.4.0-preview.2) · [框架更新日志](https://github.com/AtomUI/AtomUI/blob/v6.4.1/CHANGELOG.zh-CN.md#640-preview2) · [框架迁移原文](https://github.com/AtomUI/AtomUI/blob/v6.4.1/docs/releases/6.4.0-preview.2-api-changes.zh-CN.md)

[上一预览版](./6-4-0-preview-1.md) · [变更日志](../index.md) · [正式版](./6-4-0.md)
