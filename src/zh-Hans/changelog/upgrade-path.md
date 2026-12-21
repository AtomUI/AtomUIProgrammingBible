---
title: 跨版本升级
---

先在应用项目目录运行 `dotnet list package --include-transitive`，记下实际还原的 AtomUI、Avalonia、独立字体包及可选包版本。将它们和目标框架、RID、上一次成功的发布目录一起保留。

升级到稳定版时，取高于起点且不高于目标的正式发行。按数值比较每一段，6.2.10 排在 6.2.9 后面。先按下表找出相关修改，最后用目标包集中还原、重建和发布。需要解读旧数据的转换程序应在旧格式仍可读取时执行。

## 目标为 6.4.0-preview.1

已用 6.3.5 的项目可直接查看[6.4.0-preview.1](./releases/6-4-0-preview-1.md)。更早的项目先查到 6.3.5 为止的稳定版变化，再叠加预览版迁移表。下面的 6.3.3 和 6.3.5 配置只用于相应的历史目标。

[第 36 章](../extensions-and-deployment/migration-and-compatibility.md)的 `Before` 从 6.2.15 读取原始草稿，`After` 直接用 6.4.0-preview.1 写出新版。用 Avalonia 12.2.2 和同版 AtomUI 生成器重建一次。程序升级与数据格式转换分别验证，回退时让旧程序打开旧草稿的副本。

## 从 6.2.15 升到 6.3.3

以使用 Ant Design 的订单页为例。先用旧版打开 ORD-1001，记录订单名、明暗、密度和查询条件。保存一份旧格式草稿，复制出独立的备份。旧程序、旧数据和备份均保留。

![按顺序核对四个发行版，合并重建，在目标应用读回，异常时用旧版和备份恢复](./images/upgrade-route.svg)

*升级顺序示意。依次核对四个版本的变化，使用目标版本生成一次发布物。恢复时让旧程序读取原格式的备份副本。*

| 顺序 | 本例要改的内容 | 能看见的变化 |
| --- | --- | --- |
| [6.3.0](./releases/6-3-0.md) | 保留桌面主包和表格注册。为两者增加 Ant Design 取值。将旧算法列表中的明暗和密度写入新版草稿。 | 表格行可见。紧凑密度与深色外观可同时恢复。 |
| [6.3.1](./releases/6-3-1.md) | `FlexPanel` 保留在 AtomUI。子项的 `Flex.Grow` 与 `Flex.Basis` 使用 Avalonia 类型。 | 缩窄查询栏，输入区伸缩，右侧按钮仍可见。 |
| [6.3.2](./releases/6-3-2.md) | 显式安装独立的 `AtomUI.Fonts.AlibabaSans` 6.3.2 并在 AppBuilder 注册。需要中文字体时另加普惠体。 | 发布物脱离开发机也能载入字体。 |
| [6.3.3](./releases/6-3-3.md) | 对齐 Avalonia 12.2.1 和 AtomUI 的主控件、可选控件、取值与生成器包。重建编译主题和自有扩展包。 | 冷启动后仍能显示表格、使用查询、打开并保存新版草稿。 |

### 合并项目改动

目标桌面项目引用 `AtomUI.Desktop.Controls.Themes.AntDesign` 和 `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` 6.3.3。下面的 `app` 是已经配置桌面宿主的 `AppBuilder`。引用 `AtomUI`、`AtomUI.Theme`、`AtomUI.Desktop.Controls`、`AtomUI.DesignLanguages.AntDesign`、`AtomUI.Desktop.Controls.Themes.AntDesign` 与 `AtomUI.Fonts.AlibabaSans` 命名空间。

```csharp
app.WithFontAlibabaSans().UseAtomUI(builder =>
{
    builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
    builder.UseDesktopControls();
    builder.UseDesktopDataGrid();
    builder.UseAntDesign(language =>
        language.AddDesktopControls().AddDesktopDataGrid());
});
```

在 AXAML 中保留 `xmlns:atom="https://atomui.net"`，默认命名空间为 Avalonia。检查查询区的子项属性。

```xml
<atom:FlexPanel Direction="Row">
    <atom:LineEdit Flex.Grow="1" PlaceholderText="Order number" />
    <atom:Button Content="Search" />
</atom:FlexPanel>
```

### 转换、验证和恢复

1. [第 36 章](../extensions-and-deployment/migration-and-compatibility.md)给出了旧文件备份、转换与恢复的步骤。当前示例的 After 目标是预览版。若目标为 6.3.3，按本节的历史依赖构建对应应用。转换练习只处理草稿。表格查询和伸缩布局在使用这些控件的应用中另验。
2. 使用 After 的 `--migrate` 将旧文件转换到**新的文件名**。核对订单号与名称不变，`Dark` 和 `Compact` 分别进入外观和密度。重复执行同一个输出路径应拒绝覆盖。另有自定义主题 XML 时，按 6.3.0 的指南单独转换。
3. 在消费项目目录执行 `dotnet restore`、`dotnet build -c Release --no-restore`。检查依赖变动后更新锁文件，再用部署目标的 RID 重新发布。参照[订单查询](../order-workbench/order-query.md)中的操作切换筛选及分页，恢复初始查询，核对 ORD-1001 的行键和名称。第 30 章代码面向 6.4 预览版。目标为 6.3.3 时，搜索按钮用 `SearchButtonText`，表格自动生成列用 `AutoGenerateColumns`。日期端点分别读写 `RangeStartSelectedDate` 和 `RangeEndSelectedDate`，不要直接复制预览版的 `SelectedRange` 与 `DateTimeRange`。
4. 使用新程序保存更改，退出并重启后检查新版草稿。需要回退时停止写入，保留新文件，另复制旧备份供 Before 打开。升级后新增的业务改动应先核对并单独带回，避免丢失。

## 继续升到 6.3.5

从 6.3.3 起只需再核对 [6.3.4](./releases/6-3-4.md) 的导航迁移和 [6.3.5](./releases/6-3-5.md) 的上传、选择、表单、集合视图与浏览器资源。6.3.5 仍配套 Avalonia 12.2.1，字体包保持独立版本。

## 其他起点和目标

从下列顺序中跳过已安装版本及之前的条目，到目标版本为止。每页列出修改对象与可观察的验证结果。

### 6.0 系列

[6.0.0](./releases/6-0-0.md) → [6.0.1](./releases/6-0-1.md) → [6.0.2](./releases/6-0-2.md) → [6.0.3](./releases/6-0-3.md) → [6.0.4](./releases/6-0-4.md) → [6.0.5](./releases/6-0-5.md) → [6.0.6](./releases/6-0-6.md) → [6.0.7](./releases/6-0-7.md) → [6.0.8](./releases/6-0-8.md)

### 6.1 系列

[6.1.0](./releases/6-1-0.md) → [6.1.1](./releases/6-1-1.md) → [6.1.2](./releases/6-1-2.md) → [6.1.3](./releases/6-1-3.md) → [6.1.4](./releases/6-1-4.md) → [6.1.5](./releases/6-1-5.md) → [6.1.6](./releases/6-1-6.md) → [6.1.7](./releases/6-1-7.md) → [6.1.8](./releases/6-1-8.md) → [6.1.9](./releases/6-1-9.md)

### 6.2 系列

[6.2.0](./releases/6-2-0.md) → [6.2.1](./releases/6-2-1.md) → [6.2.2](./releases/6-2-2.md) → [6.2.3](./releases/6-2-3.md) → [6.2.4](./releases/6-2-4.md) → [6.2.5](./releases/6-2-5.md) → [6.2.6](./releases/6-2-6.md) → [6.2.7](./releases/6-2-7.md) → [6.2.8](./releases/6-2-8.md) → [6.2.9](./releases/6-2-9.md) → [6.2.10](./releases/6-2-10.md) → [6.2.11](./releases/6-2-11.md) → [6.2.12](./releases/6-2-12.md) → [6.2.13](./releases/6-2-13.md) → [6.2.14](./releases/6-2-14.md) → [6.2.15](./releases/6-2-15.md)

### 6.3 系列

[6.3.0](./releases/6-3-0.md) → [6.3.1](./releases/6-3-1.md) → [6.3.2](./releases/6-3-2.md) → [6.3.3](./releases/6-3-3.md) → [6.3.4](./releases/6-3-4.md) → [6.3.5](./releases/6-3-5.md)

早期依赖的核对范围见[变更日志首页](./index.md)。按控件跳查见[变更索引](./by-component.md)。
