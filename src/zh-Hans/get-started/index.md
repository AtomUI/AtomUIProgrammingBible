---
title: 项目入门
---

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

完成包引用和启动注册后，在原视图里新增一个 AtomUI 按钮，绑定现有命令。打开原窗口，连续操作原有控件和新按钮，确认命令仍触发预期动作。需要数据表格或颜色选择时，再启用对应可选包与取值包。[设计语言包指南](https://github.com/AtomUI/AtomUI/blob/v6.3.3/docs/guides/theming/design-language-packages.md)

如果还在比较设计语言、控件包或桌面与移动端的边界，可以先读[项目概览](./project-overview.md)。
