---
title: 迁移与兼容性
---

从 5.x 接入的读者先用同一个验证窗口迁移包和启动代码。已有 6.x 项目的读者可以直接从订单草稿开始。下面的连续练习把订单草稿应用从 AtomUI `6.2.15` 升到 `6.4.0-preview.1`。同一笔 `ORD-1001` 在旧版保存后，先把主题偏好转换到新文件，再用新版打开、保存和重启。最后用旧版发布物打开升级前的备份，确认回退后仍能工作。

5.x 的两个对照工程在 `samples/MigrationFrom5/`。6.x 草稿示例位于手册根目录的 `samples/MigrationAndCompatibility/`。草稿示例的两个工程共用窗口、保存流程和样本数据，分别引用各自版本的框架。[完整示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/MigrationAndCompatibility)

逐版的项目改动和验证顺序见[跨版本升级](../changelog/upgrade-path.md)，需要按旧 API 查找时可用[变更索引](../changelog/by-component.md)。

## 36.1 确定升级范围

### 从 5.x 迁移

先用独立的验证窗口对照主题和点击行为，保留原工程和数据，再逐个接入实际项目用到的可选包。以下练习选取 `AtomUI.Desktop.Controls` 5.1.4，目标为本书的 6.4.0-preview.1。两端都使用 `net10.0`。其他 5.x 项目先查自己的包版本和目标框架。若目标是首个 6.x 版本，使用[6.0.0 的启动方式](../changelog/releases/6-0-0.md)，该版仍在应用初始化时注册。

从手册仓库根目录进入[迁移对照工程](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/MigrationFrom5)，运行旧版。记录点击结果后关闭窗口。保留原工程、可运行制品、配置和数据备份，迁移练习只使用合成数据。

```sh
cd samples/MigrationFrom5
dotnet restore Before
dotnet list Before/Before.csproj package --include-transitive
dotnet run --project Before -c Release
```

| 文件 | 5.1.4 的起点 | 6.4.0-preview.1 的改动 |
| --- | --- | --- |
| 项目文件 | 桌面主包 5.1.4，Avalonia 11.3.10 | 将 Avalonia、Desktop、Fluent 和 Inter 对齐到 12.2.2。换成同版 Ant Design 桌面取值包和 Generator，移除旧版桌面包的直接引用。 |
| `App.axaml.cs` | 加载 AXAML 后，在 `Initialize` 里调用 `this.UseAtomUI(builder => builder.UseDesktopControls())` | 保留 `partial` 类、资源加载和主窗口创建，移除旧注册及其 `using AtomUI.Theme`。 |
| `Program.cs` | `AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont()` | 在桌面宿主入口注册控件、语言与主题，见下方片段。 |
| `Shared/MainWindow.axaml` | `xmlns:atom="https://atomui.net"`，主按钮绑定 `OnVerifyClick` | 本例沿用同一文件。旧工程如使用 CLR 命名空间，按[包与注册](../appendices/packages-and-registration.md)逐项核对。 |

`After/After.csproj` 中的两项 AtomUI 引用如下。取值包会引入当前桌面主包，旧的中央版本声明也要一并检查。

```xml
<PackageReference Include="AtomUI.Desktop.Controls.Themes.AntDesign" Version="6.4.0-preview.1" />
<PackageReference Include="AtomUI.Generator" Version="6.4.0-preview.1" PrivateAssets="all" />
```

`After/Program.cs` 的 `BuildAvaloniaApp` 使用以下调用链。命名空间与完整入口见[安装指南](../get-started/installation.md)。

```csharp
AppBuilder.Configure<App>()
    .UseAtomUIPlatformDetect()
    .WithAtomUIDefaultOptions()
    .WithInterFont()
    .UseAtomUI(builder =>
    {
        builder.UseDesktopControls();
        builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
    })
    .LogToTrace();
```

在同一目录执行以下命令。核对依赖清单中桌面主包已切换至目标版本，运行后点击一次「验证 AtomUI」。两端初始文字都应为「点击按钮确认控件可以使用。」，随后都变成「已收到 AtomUI 按钮的点击事件。」如果应用能启动却没有预期样式，先核对取值包与语言注册。用到 DataGrid 或 ColorPicker 时，按[3.4 启用可选包](../get-started/existing-application.md)分别恢复依赖和注册，重建对应页面后逐一操作。

```sh
dotnet restore After
dotnet list After/After.csproj package --include-transitive
dotnet run --project After -c Release
```

若旧应用还保存主题算法或业务数据，先用副本验证转换和回退。下面的 JSON 结构只属于另一个草稿示例。旧版资料见[5.1.4 桌面包](https://www.nuget.org/packages/AtomUI.Desktop.Controls/5.1.4)与[应用初始化源码](https://github.com/AtomUI/AtomUI/blob/v5.1.4/src/AtomUI.Core/ApplicationExtensions.cs)。

### 确定 6.x 应用的升级起点

回到手册根目录，进入 `samples/MigrationAndCompatibility`。下文的 `Before` 和 `After` 均相对于这个目录。

先从项目的包引用和已发布应用的 `.deps.json` 确定实际起点。同一个解决方案可能有桌面控件、DataGrid、字体和生成器等多个包。查看直接引用与传递引用，核对正在运行的版本，再逐版阅读起点到目标之间的迁移说明。示例固定了以下组合。

| 检查项 | `Before` | `After` |
| --- | --- | --- |
| AtomUI | `6.2.15`，引用 `AtomUI.Desktop.Controls` | `6.4.0-preview.1`，引用 `AtomUI.Desktop.Controls.Themes.AntDesign`，由它带入桌面控件和语言包 |
| Avalonia Desktop | `12.1.6` | `12.2.2` |
| AtomUI.Generator | `6.2.15` | `6.4.0-preview.1` |
| 应用主题偏好 | 草稿 JSON 中的 `algorithms` | 草稿 JSON 中的 `theme.appearance` 和 `theme.density` |

两份工程都以 `net10.0` 为目标，在 macOS arm64 上使用 SDK `10.0.403` 和运行时 `10.0.14` 构建。应用自己保存订单号、名称与主题偏好。两种 JSON 格式是本例的业务文件约定。实际应用若把 AtomUI 主题 XML 单独存盘，需要另外核对该主题文件的版本与转换步骤。[旧版项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/Before/Workbench.Migration.Before.csproj) · [新版项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/After/Workbench.Migration.After.csproj) · [草稿样本](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/Fixtures/draft-v1.json)

把旧版制品、当前依赖和原始数据放在可单独取回的位置。回验计划至少覆盖一条已经在旧版可用的业务路径。本例核对进入订单、显示实际主题、编辑并保存草稿和重新打开，并用同一套动作对照两个发布物。使用 DataGrid 或自定义主题的应用，还应从对应发行指南挑选会影响该业务路径的操作。

## 36.2 6.x 系列升级

按版本顺序看影响，再把适用的修改合并到一次升级中。本例从 `6.2.15` 直接构建到 `6.4.0-preview.1`，每个中间版本用于核对契约。

| 跨过的版本 | 检查内容 | 本例行动 |
| --- | --- | --- |
| `6.3.0` | 控件包启用与设计语言取值分开。主题算法改为语言、明暗和密度等独立选择。 | 安装 Ant Design 桌面取值包，显式启用语言，并将旧偏好转换为明暗和密度。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.0/docs/releases/6.3.0-api-changes.zh-CN.md) |
| `6.3.1` | Avalonia 升到 `12.2.0`。检查强类型 `FlexDirection`、AXAML 附加属性和其他受影响 API。 | 在目标工程直接对齐 `12.2.2`。使用 Flex 的应用同时核对 `Avalonia.Controls.FlexDirection` 与 `Flex.Grow`。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.1/docs/releases/6.3.1-api-changes.zh-CN.md) |
| `6.3.2` | 生成启动清单升级，语言专用隐式主题改为类型键。使用 Alibaba 字族的应用核对独立字体包与注册方法。 | 同步更新 Generator 和消费项目，重新生成启动登记。已有隐式主题、字体或翻译的项目按实际引用核对。 [迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/releases/6.3.2-api-changes.zh-CN.md) |
| `6.3.3` | Avalonia `12.2.1`，生成登记类型标识随包版本变化。 | 按目标包版本重新生成。 |
| `6.3.4` | 原导航菜单分拆为侧栏与顶栏。 | 有旧菜单的页面按[导航菜单](../controls/navigation/nav-menu.md)选择宿主。 |
| `6.3.5` | 上传队列、树加载与列表分页调整。 | 先查[稳定版变更](../changelog/releases/6-3-5.md)，再核对预览版动作。 |
| `6.4.0-preview.1` | Avalonia `12.2.2`，主题键、输入、选择和弹层 API 变化。 | 用[迁移表](../changelog/releases/6-4-0-preview-1.md)检索旧名称。按最终版本重编扩展、应用和 AXAML。 |

旧版从草稿读出已校验的 `algorithms`，创建主题配置，并在启用桌面控件时传入它。[旧版完整启动代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/Before/Program.cs)

```csharp
var algorithms = draft.Algorithms.Select(Enum.Parse<ThemeAlgorithm>).ToArray();
var theme = new ThemeConfigBuilder().WithAlgorithms(algorithms).Build();
```

新版先校验 JSON，再将明暗和密度映射到 `ThemeAppearance` 与 `DesignDensity` 的公共值。`DesignDensity` 是值类型，示例直接选择它的 `Default` 或 `Compact`。启动时用 `ThemeSelection` 应用这两个设置，并调用 `UseDesktopControls()` 和 `UseAntDesign(language => language.AddDesktopControls())`。[新版完整启动代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/After/Program.cs)

```csharp
var appearance = draft.Theme.Appearance == "Dark" ? ThemeAppearance.Dark : ThemeAppearance.Light;
var density = draft.Theme.Density == "Compact" ? DesignDensity.Compact : DesignDensity.Default;
var theme = ThemeSelection.Of<AntDesignLanguage>()
    .WithAppearance(appearance)
    .WithDensity(density);
```

转换程序保留订单号和已保存名称，从旧算法列表提取明暗与密度，写出 `schemaVersion: 2` 的独立文件。`overwrite: false` 让转换对已存在的输出路径报错，便于识别那里的既有数据。[完整数据校验和转换代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/Shared/DraftStore.cs)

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

### 6.4.0-preview.1 的 Browser 升级

从 6.3.5 起，Browser 可使用 `SplitView`、`OtpLineEdit` 和 `TreeViewFlyout` 的默认呈现器 `TreeViewFlyoutPresenter`。以非多线程的 `browser-wasm` 项目为例，保持 `Avalonia.Browser` 12.2.2，统一应用所用的 AtomUI 控件、取值包和生成器版本，再重新构建和发布。手册的在线示例已统一锁定 AtomUI 6.4.0-preview.1。字体包使用独立版本，例如 Alibaba Sans 6.3.2。本章的迁移对照工程仍固定在 6.2.15 和 6.4.0-preview.1，以便复现旧版草稿转换。 [6.4.0-preview.1 发布记录](https://github.com/AtomUI/AtomUI/releases/tag/v6.4.0-preview.1) · [Browser 宿主说明](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/gallery/platforms/browser-gallery-porting-notes.md)

| 检查项 | 升级后如何验证 |
| --- | --- |
| 侧栏 | 在单视图中开合 `SplitView`。比较 `Inline` 打开后的正文留位与 `Overlay` 的覆盖效果。 [侧栏](../controls/layout-containers/split-view.md) |
| 普通文本与验证码 | 用目标浏览器的输入法提交合成文本，检查普通输入框和字符模式验证码只接收一次提交。数字模式再核对分格、过滤与 `Completed`。网页剪贴板行为受实际浏览器和页面权限约束。 [验证码输入](../controls/text-and-numeric-input/otp-line-edit.md) |
| 树浮层 | 保留 Browser 覆盖层，使用默认 `TreeViewFlyoutPresenter`，打开后实际点击展开器并选择叶节点。为 6.3.4 自建的呈现器如承载额外布局，按应用需要迁移。 [树与浮层](../controls/lists-and-trees/floatable-tree-view.md) |

`AtomUI.Native` 的构建资产会为这组 Browser 条件登记 `AtomUI.Native.lib.module.js`。如果应用原先手工安装了同类输入初始化器，升级时移除重复登记。部署同一次发布生成的整套静态资源，再确认入口、脚本和 WASM 都来自该构建。原生 `Window`、`WindowTitleBar`、系统窗口装饰、独立启动窗和独立窗口式弹层继续按对应桌面宿主验证。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md) · [控件树与宿主](../fundamentals/control-tree-and-hosts.md)

若应用同时使用下列功能，先核对 6.4.0-preview.1 的接口和行为，再重建编译型 AXAML、生成登记和运行制品。

| 功能 | 升级时需核对 |
| --- | --- |
| Upload | 文件集合改为只读。录入文件用 `AddFilesAsync`，等待准入结果并检查 `AcceptedFiles` 和 `RejectedItems`，传输改为 `IUploadTransport`，上传后单独检查 `UploadAttemptResult.Status`。 |
| TreeView、Select、TreeSelect | 加载完成以 `Node` 识别数据，`Target` 容器可为空。使用 `OptionsLoader` 时，等待新一轮加载和浮层打开，再访问候选项。 |
| ListView、ListBox | `ListView.PageIndex` 为零基、只读，无当前页时为 `-1`。通过分页器或视图方法换页。按新契约配置共享视图、过滤、分组和行回收。 |
| Transfer、Form、文本输入 | 通过 `SourceSelectedKeys` 和 `TargetSelectedKeys` 读取两侧最终勾选键。显式引用属性所有者时，检查 `AbstractForm`、`AbstractFormItem` 和 `AbstractTextInput`。整体赋值也会执行 `MaxLength`，可用 `EffectiveMaxLength` 核对有效上限。 |

完整 API 对照和重建要求以对应的发行指南为准。 [6.4.0-preview.1 更新日志](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/CHANGELOG.zh-CN.md#640-preview1) · [6.4.0-preview.1 API 迁移表](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md)

## 36.3 验证与回退

在 macOS arm64 上依次构建两个自包含发布物。其他目标按[第 35 章](./deployment-and-trimming.md)选择 RID 和发布方式，并在应用实际采用的裁剪或 AOT 配置下复验。

```sh
dotnet publish Before -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/Before
dotnet publish After -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/After
```

从发布目录启动旧版，使用样本的工作副本。把订单名称改为「办公耗材（基线）」，将焦点移到「保存」并按空格。看到 `已保存：办公耗材（基线）` 与 `实际主题：Dark / Compact` 后关闭窗口。[完整共用窗口](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/MigrationAndCompatibility/Shared/DraftWindow.cs)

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
