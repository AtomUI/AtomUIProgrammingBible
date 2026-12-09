---
title: 迁移与兼容性
---

本章把订单草稿应用从 AtomUI `6.2.15` 升到 `6.3.3`。同一笔 `ORD-1001` 在旧版保存后，先把主题偏好转换到新文件，再用新版打开、保存和重启。最后用旧版发布物打开升级前的备份，确认回退后仍能工作。

示例位于手册根目录的 `samples/MigrationAndCompatibility/`。两个工程共用窗口、保存流程和样本数据，分别引用各自版本的框架。下文命令从该示例目录执行。[完整示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility)

## 36.1 确定升级范围

先从项目的包引用和已发布应用的 `.deps.json` 确定实际起点。同一个解决方案可能有桌面控件、DataGrid、字体和生成器等多个包。查看直接引用与传递引用，核对正在运行的版本，再逐版阅读起点到目标之间的迁移说明。示例固定了以下组合。

| 检查项 | `Before` | `After` |
| --- | --- | --- |
| AtomUI | `6.2.15`，引用 `AtomUI.Desktop.Controls` | `6.3.3`，引用 `AtomUI.Desktop.Controls.Themes.AntDesign`，由它带入桌面控件和语言包 |
| Avalonia Desktop | `12.1.6` | `12.2.1` |
| AtomUI.Generator | `6.2.15` | `6.3.3` |
| 应用主题偏好 | 草稿 JSON 中的 `algorithms` | 草稿 JSON 中的 `theme.appearance` 和 `theme.density` |

两份工程都以 `net10.0` 为目标，在 macOS arm64 上使用 SDK `10.0.403` 和运行时 `10.0.14` 构建。应用自己保存订单号、名称与主题偏好。两种 JSON 格式是本例的业务文件约定。实际应用若把 AtomUI 主题 XML 单独存盘，需要另外核对该主题文件的版本与转换步骤。[旧版项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/Before/Workbench.Migration.Before.csproj) · [新版项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/After/Workbench.Migration.After.csproj) · [草稿样本](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/Fixtures/draft-v1.json)

把旧版制品、当前依赖和原始数据放在可单独取回的位置。回验计划至少覆盖一条已经在旧版可用的业务路径。本例核对进入订单、显示实际主题、编辑并保存草稿和重新打开，并用同一套动作对照两个发布物。使用 DataGrid 或自定义主题的应用，还应从对应发行指南挑选会影响该业务路径的操作。

## 36.2 6.x 系列升级

按版本顺序看影响，再把适用的修改合并到一次升级中。本例从 `6.2.15` 直接构建到 `6.3.3`，每个中间版本用于核对契约。

| 跨过的版本 | 检查内容 | 本例行动 |
| --- | --- | --- |
| `6.3.0` | 控件包启用与设计语言取值分开。主题算法改为语言、明暗和密度等独立选择。 | 安装 Ant Design 桌面取值包，显式启用语言，并将旧偏好转换为明暗和密度。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.0/docs/releases/6.3.0-api-changes.zh-CN.md) |
| `6.3.1` | Avalonia 升到 `12.2.0`。检查强类型 `FlexDirection`、AXAML 附加属性和其他受影响 API。 | 在目标工程直接对齐 `12.2.1`。使用 Flex 的应用同时核对 `Avalonia.Controls.FlexDirection` 与 `Flex.Grow`。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.1/docs/releases/6.3.1-api-changes.zh-CN.md) |
| `6.3.2` | 生成启动清单升级，语言专用隐式主题改为类型键。使用 Alibaba 字族的应用核对独立字体包与注册方法。 | 同步更新 Generator 和消费项目，重新生成启动登记。已有隐式主题、字体或翻译的项目按实际引用核对。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/releases/6.3.2-api-changes.zh-CN.md) |
| `6.3.3` | Avalonia `12.2.1`，生成登记类型标识随包版本变化。 | 同步还原、重建并发布。依赖旧生成登记的应用及自定义包要按目标版本重建。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.3/docs/releases/6.3.3-api-changes.zh-CN.md) |

旧版从草稿读出已校验的 `algorithms`，创建主题配置，并在启用桌面控件时传入它。[旧版完整启动代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/Before/Program.cs)

```csharp
var algorithms = draft.Algorithms.Select(Enum.Parse<ThemeAlgorithm>).ToArray();
var theme = new ThemeConfigBuilder().WithAlgorithms(algorithms).Build();
```

新版先校验 JSON，再将明暗和密度映射到 `ThemeAppearance` 与 `DesignDensity` 的公共值。`DesignDensity` 是值类型，示例直接选择它的 `Default` 或 `Compact`。启动时用 `ThemeSelection` 应用这两个设置，并调用 `UseDesktopControls()` 和 `UseAntDesign(language => language.AddDesktopControls())`。[新版完整启动代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/After/Program.cs)

```csharp
var appearance = draft.Theme.Appearance == "Dark" ? ThemeAppearance.Dark : ThemeAppearance.Light;
var density = draft.Theme.Density == "Compact" ? DesignDensity.Compact : DesignDensity.Default;
var theme = ThemeSelection.Of<AntDesignLanguage>()
    .WithAppearance(appearance)
    .WithDensity(density);
```

转换程序保留订单号和已保存名称，从旧算法列表提取明暗与密度，写出 `schemaVersion: 2` 的独立文件。`overwrite: false` 让转换对已存在的输出路径报错，便于识别那里的既有数据。[完整数据校验和转换代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/Shared/DraftStore.cs)

```csharp
var original = ReadLegacy(oldFile);
var theme = new ThemePreference(
    original.Algorithms.Contains("Dark") ? "Dark" : "Light",
    original.Algorithms.Contains("Compact") ? "Compact" : "Default");
var converted = new DraftV2(2, original.OrderNumber, original.DraftName, theme);
Write(newFile, JsonSerializer.Serialize(converted, DraftJsonContext.Default.DraftV2), overwrite: false);
```

> [!NOTE]
> AtomUI 的主题 XML 有自己的 v1、v2 格式。应用如果携带旧 XML，先按 6.3.0 指南将它转换到独立的输出目录，再用新版启动验证实际主题。样例的 `--migrate` 处理订单草稿 JSON。

## 36.3 验证与回退

在 macOS arm64 上依次构建两个自包含发布物。其他目标按[第 35 章](./deployment-and-trimming.md)选择 RID 和发布方式，并在应用实际采用的裁剪或 AOT 配置下复验。

```sh
dotnet publish Before -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/Before
dotnet publish After -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/After
```

从发布目录启动旧版，使用样本的工作副本。把订单名称改为「办公耗材（基线）」，将焦点移到「保存」并按空格。看到 `已保存：办公耗材（基线）` 与 `实际主题：Dark / Compact` 后关闭窗口。[完整共用窗口](https://github.com/AtomUI/AtomUIProgrammingBible/blob/9b475af813c3d07a3c995f2f1b8c47b0e93d9fca/samples/DraftSaveWorkbench/MigrationAndCompatibility/Shared/DraftWindow.cs)

```sh
publish_root=$(cd ../artifacts/migration/osx-arm64 && pwd)
before="$publish_root/Before/Workbench.Migration.Before"
after="$publish_root/After/Workbench.Migration.After"
run_dir=$(mktemp -d "$publish_root/draft-run.XXXXXXXX")
cp Fixtures/draft-v1.json "$run_dir/draft-v1.json"
"$before" "$run_dir/draft-v1.json"
```

备份这次保存后的 v1 文件，再生成 v2 并启动新版。核对名称「办公耗材（基线）」和 `Dark / Compact`。把名称改为「办公耗材（升级后）」并保存，关闭后用同一个 v2 文件再启动一次，核对新版确实从磁盘读回新名称。

```sh
cp "$run_dir/draft-v1.json" "$run_dir/backup-v1.json"
"$after" --migrate "$run_dir/draft-v1.json" "$run_dir/draft-v2.json"
"$after" "$run_dir/draft-v2.json"
```

回退时将工作入口切回旧版发布物，使用备份的工作副本。本例回退后读到「办公耗材（基线）」，可以继续保存为「办公耗材（回退后）」，新版草稿仍单独保存「办公耗材（升级后）」。

```sh
cp "$run_dir/backup-v1.json" "$run_dir/rollback-v1.json"
"$before" "$run_dir/rollback-v1.json"
```

> [!IMPORTANT]
> 回退需要配对旧程序和升级前的数据。新版已经产生的业务修改应单独保留，待有经过验证的反向转换或补录方案后再合并。验收时要比较文件内容，确认回退实际打开的是备份的工作副本。
