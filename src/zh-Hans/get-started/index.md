---
title: 项目入门
---

先确定项目使用的包。下文以 6.4.0-preview.1 搭配 Avalonia 12.2.2。升级旧应用时请保留原有锁文件作为对照。[从 6.3.5 迁移](../changelog/releases/6-4-0-preview-1.md)

新建项目时，先做一张「发货核对单」，用复选框记录核对结果，实时显示完成项数。已有 Avalonia 项目可以从一张正在使用的视图入手，验证 AtomUI 控件能与原控件一起工作。

## 新建桌面应用

先按[安装 Avalonia 和 AtomUI](./installation.md)创建项目并运行验证窗口，再按[第一个应用](./first-application.md)把验证窗口改成发货核对单。

### 发货核对单

以示例订单 `ORD-1001`「办公耗材」为起点。经办人逐项确认收件信息、货品数量和运单。每项用一个复选框（`CheckBox`）记录，进度条（`ProgressBar`）的最大值是核对项总数，当前值是已勾选项数。底部文字也使用这两个数，因此发现一项需要重新检查时，取消勾选就能看到进度回退。

![发货核对单的收件信息和货品数量已勾选，运单待确认，进度为 2 / 3](./images/first-app-progress.webp)

*第 2 章发货核对单的 macOS 桌面运行画面。*

首次运行时显示 `0 / 3`。「重新核对」按钮清空勾选并恢复初始进度。完整代码和回验步骤见[第一个应用](./first-application.md)。

## 接入已有 Avalonia 项目

从一张能正常运行的现有视图开始。先查项目的 `TargetFramework` 和实际解析的 Avalonia 版本，再选择匹配的 AtomUI 发行版本。使用集中包管理时，也要检查 `Directory.Packages.props`。例如，在已有项目的目录中执行以下命令，把 `MyApp.csproj` 换成应用的项目文件。

```sh
dotnet list MyApp.csproj package --include-transitive
```

用同一张发货核对单对照接入前后，保留已有 Fluent 资源与保存命令，再使用 AtomUI 窗口、按钮和可选 DataGrid。[接入已有项目](./existing-application.md)

如果还在比较设计语言、控件包或桌面与移动端的边界，可以先读[项目概览](./project-overview.md)。
