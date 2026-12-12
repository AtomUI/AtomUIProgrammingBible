---
title: 发布与裁剪
---

从[第 33 章的草稿保存栏](./custom-control-package.md)和[第 34 章的消费应用](./design-language-and-resource-packs.md)继续，把 `Workbench.LanguageConsumer` 发布成三种桌面产物。在输出目录直接启动，对照同一笔 `ORD-1001` 验证裁剪后还能切换 Cedar、读到中文译文并保存草稿。

本文以 .NET SDK `10.0.403`、运行时及 ILCompiler `10.0.14`、AtomUI `6.3.5`、Avalonia `12.2.1` 为例，目标为 `osx-arm64`。原始示例的运行环境是 macOS 27.2.1 arm64，NativeAOT 构建使用 Xcode 26.6。先按第 33、34 章命令准备六个本地 NuGet 包，再进入 `samples/DesignLanguageAndResources/`。[完整消费应用源码](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/DesignLanguageAndResources/Workbench.LanguageConsumer)

使用 AtomUI 6.3.5 的非多线程 Browser 应用要随 WASM 一并部署同次构建的静态资源，以装载 `AtomUI.Native` 提供的输入兼容初始化器。 [6.3.5 Browser 升级](./migration-and-compatibility.md)

## 35.1 桌面发布

先确认交付对象的操作系统和架构，再选运行时标识符（RID）。本章在 Apple Silicon 上发布 `osx-arm64`。Windows x64 与 Linux x64 分别使用 `win-x64`、`linux-x64`，并在各自目标系统复验。这里发布的是可直接运行的目录，安装包、签名和分发属于应用的交付流程。

| 发布方式 | 示例配置 | 如何启动 |
| --- | --- | --- |
| 框架依赖 | 应用与依赖随产物交付，目标机提供兼容 .NET 运行时 | 按应用的启动方式进入，适用于运行时由部署环境统一管理的场合。 |
| 普通自包含 | `SelfContained` | 从发布目录启动，使用随目录携带的 CoreCLR。 |
| 裁剪自包含 | `Trimmed` | 保留 CoreCLR，链接器依据代码及资源引用移除未使用内容。 |
| NativeAOT | `NativeAot` | 直接启动按所选 RID 生成的本机可执行文件，保留随应用发布的本机依赖。 |

自包含与裁剪的关系、NativeAOT 的工具链和系统要求以目标 .NET 版本为准。发布前应在实际构建机确认编译器和 SDK，macOS 可用 `xcode-select -p` 和 `xcodebuild -version` 检查。 [自包含裁剪](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/trim-self-contained) · [NativeAOT 部署](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/)

在 `Workbench.LanguageConsumer/Properties/PublishProfiles/` 建立下面三个 `.pubxml`。每个文件在 `<Project><PropertyGroup>` 下设置属性。三个配置均设 `SelfContained=true` 与 `RuntimeFrameworkVersion=10.0.14`，把模式和运行时补丁随示例固定下来。命令通过 `-r` 指定 RID，`-o` 指定独立的输出目录。

| 配置文件 | `PublishTrimmed` | `TrimMode` | `PublishAot` | `TrimmerSingleWarn` |
| --- | --- | --- | --- | --- |
| `SelfContained.pubxml` | `false` | 省略 | `false` | 省略 |
| `Trimmed.pubxml` | `true` | `full` | `false` | `false` |
| `NativeAot.pubxml` | `true` | `full` | `true` | `false` |

先发布普通自包含版本，建立相同包、数据和主题操作的运行基线。每轮将 `-o` 指向本轮的空目录。`samples/artifacts/` 用于保存本地验证包和发布输出。

```sh
dotnet publish Workbench.LanguageConsumer -c Release -r osx-arm64 \
  -p:PublishProfile=SelfContained -o ../artifacts/publish/osx-arm64/SelfContained
```

## 35.2 NativeAOT

先检查参与裁剪的引用路径。在示例的 `MainWindow.axaml`，根声明 `x:DataType="vm:DraftViewModel"`，项目启用编译绑定。下面是绑定保存命令的片段，`MainWindow.axaml.cs` 提供同一个数据上下文。链接器可以跟随编译后的绑定和 `DraftSaveBar` 类型引用。[完整 MainWindow.axaml](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/DesignLanguageAndResources/Workbench.LanguageConsumer/MainWindow.axaml) · [消费项目配置](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/DesignLanguageAndResources/Workbench.LanguageConsumer/Workbench.LanguageConsumer.csproj)

```xml
<ext:DraftSaveBar x:Name="SaveBar" Caption="ORD-1001"
                  SaveText="{res:WorkbenchLangResource Save}"
                  Command="{Binding SaveCommand}" />
```

`App.ConfigureAtomUI()` 通过 `UseDesktopControls()`、`UseWorkbenchControls()`、`UseAntDesign()`、`UseHarbor()` 和 `UseWorkbenchResources()` 启用各包，并选定语言和主题。资源与模板由 AtomUI 生成器和发布工具链处理。应用代码用确定的 CLR 类型、编译 AXAML 和类型化注册表达依赖。需要按业务配置选择控件时，可以把允许的配置值映射到确定的工厂方法，再分别从发布物覆盖这些入口。[完整 App.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/DesignLanguageAndResources/Workbench.LanguageConsumer/App.cs) · [AtomUI 第三方控件包指南](https://github.com/AtomUI/AtomUI/blob/26058128edbaf83deb0116e916d0978ed78512ee/docs/guides/theming/third-party-control-packages.md)

按下列顺序发布裁剪版和 NativeAOT。两次使用相同的项目与依赖。`TrimmerSingleWarn=false` 让裁剪警告尽量定位到具体调用。出现 `IL2026` 时检查被调用的裁剪不兼容 API 以及静态可达性，出现 `IL3050` 时检查运行时生成代码的调用。把反射选择改成类型化入口后，重新发布并复验受影响操作。[排查裁剪警告](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/fixing-warnings) · [NativeAOT 分析器](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/)

```sh
dotnet publish Workbench.LanguageConsumer -c Release -r osx-arm64 \
  -p:PublishProfile=Trimmed -o ../artifacts/publish/osx-arm64/Trimmed
dotnet publish Workbench.LanguageConsumer -c Release -r osx-arm64 \
  -p:PublishProfile=NativeAot -o ../artifacts/publish/osx-arm64/NativeAot
```

使用 AtomUI 6.3.5 正式包时，`AtomUI.Controls.Shared` 可能报告 `IL2104`。在同一发布命令中设置 `-p:TrimmerSingleWarn=false` 可展开明细。若出现 `IL2075` 且指向 `ListCollectionView.ItemType`，说明裁剪器无法确认运行时取到的集合类型保留了 `GetInterfaces()` 所需的接口信息。用实际裁剪产物核对排序和空集合首次新增，再按所用框架版本核对修复。保留这条诊断，避免用关闭分析代替验证。

> [!IMPORTANT]
> 保留三次 `dotnet publish` 的日志。发布退出码和诊断检查用于确认生成阶段，资源和交互由发布物运行结果确认。如果启动报告缺少取值，优先检查真实入口调用、语言与取值包的对应关系，以及实际发布所安装的包版本。

## 35.3 发布资源

从发布目录读取主程序、运行时和资源的实际位置，再用同一窗口验证生效。CoreCLR 两版都带 `libcoreclr.dylib` 和应用 DLL。NativeAOT 版的 `Workbench.LanguageConsumer` 是已编译的 Mach-O 可执行文件，仍须随目录交付 `libAvaloniaNative.dylib`、`libHarfBuzzSharp.dylib` 和 `libSkiaSharp.dylib`。`file` 可确认架构，`otool -L` 可列出本机依赖；判断发布模式还要结合目录内容和构建日志。

```sh
publish_root=../artifacts/publish/osx-arm64
file "$publish_root/NativeAot/Workbench.LanguageConsumer"
otool -L "$publish_root/NativeAot/Workbench.LanguageConsumer"
shasum -a 256 "$publish_root/NativeAot/Workbench.LanguageConsumer"
```

| 检查对象 | 取证方法 | 验证目标 |
| --- | --- | --- |
| 控件与静态注册 | 打开同一个 AtomUI `Window`，核对 `DraftSaveBar` 的实际按钮和绑定 | 保存按钮可聚焦并执行原命令。 |
| 主题与取值 | 在当前窗口选择 Harbor、Cedar，再切回 Ant Design | `HarborCedar` 状态和绿色按钮可见，切回后计数保持。 |
| 字体与图标 | 核对包内字体与发布产物中的字节，检查窗口订单号和文档图标 | 三种产物均保留 Inter Regular。CoreCLR 下位于 `Workbench.Extensions.Resources.dll`，NativeAOT 下位于主程序。第 34 章测试另核对实际字面。 |
| 翻译 | 切到「简体中文」并读回标题和保存按钮 | `zh-CN` 译文已在消费应用构建时导入，运行中显示「订单草稿」与「保存」。 |

> [!NOTE]
> 比较发布体积时，统一是否计入符号及本机依赖。辨识 CoreCLR 的普通版与裁剪版时，记录应用 DLL 或整个目录的清单。两个模式可以使用完全相同的启动器。

## 35.4 目标平台验证

在实际目标系统，从各模式的输出目录运行其中的主程序。下面以 NativeAOT 为例，切换 `publish_mode` 可复验另外两种产物。

```sh
publish_mode=NativeAot
(cd "../artifacts/publish/osx-arm64/$publish_mode" && ./Workbench.LanguageConsumer)
```

1. 启动后确认窗口标题、`Order draft`、`ORD-1001`、文档图标和 `Count: 0`。确认窗口及主要按钮已呈现，再开始输入。
2. 在同一个窗口选择「Harbor」「Cedar · Compact」「简体中文」。状态文本显示 `HarborCedar`，标题和保存按钮切成中文。
3. 把键盘焦点移到「保存」，按一次空格。`Count: 0` 变为 `Count: 1`。切回「English」和「Ant Design」，确认原外观恢复，计数保留。
4. 关闭窗口，确认进程正常退出。把结果与 RID、运行系统、发布配置和工件指纹一同记录。

![NativeAOT 应用显示订单草稿、文档图标、订单号、Cedar 主题的保存按钮和计数 1](./images/published-app-smoke.webp)

*图中为原始 AtomUI 6.3.3 示例在 macOS 27.2.1 arm64 上直接运行的 `osx-arm64` NativeAOT 发布物。选用 Cedar 紧凑主题与简体中文，按一次空格完成保存后的实际画面。*

本轮三种 macOS arm64 产物均通过启动、切换、聚焦、空格保存与关闭验证。若应用面向其他系统或架构，使用对应产物复验同一条操作路径，再核对各平台的窗口装饰、系统依赖和分发配置。
