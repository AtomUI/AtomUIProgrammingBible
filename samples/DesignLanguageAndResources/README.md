# 第 34 章 · 设计语言与资源包

Harbor 派生自 Ant Design，复用第 33 章的草稿保存栏、取值包和保存命令。这个目录增加了 Harbor 语言包、Harbor 取值包及 Cedar 主题、字体与图标资源程序集、独立简体中文翻译包，以及消费端和测试项目。

先在同级的 `samples/DraftSaveWorkbench/` 打包第 33 章的控件和取值，再进入本目录。两个示例共用 `samples/artifacts/packages/` 本地源。

```sh
mkdir -p ../artifacts/packages
dotnet pack Workbench.Extensions.Controls -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.AntDesign -c Release -o ../artifacts/packages
cd ../DesignLanguageAndResources
dotnet pack Workbench.Extensions.DesignLanguages.Harbor -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.Harbor -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Resources -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Resources.I18n.ZhCN -c Release -o ../artifacts/packages
dotnet test Workbench.LanguageConsumer.Tests -c Release --logger 'console;verbosity=normal'
dotnet run --project Workbench.LanguageConsumer -c Release
```

在同一个窗口依次切换 Ant Design、Harbor 和 Cedar · Compact。切换「简体中文」后，标题和保存按钮改用中文。点击一次「保存」，计数由 0 变为 1。

第 35 章的发布配置在 `Workbench.LanguageConsumer/Properties/PublishProfiles/`。在当前目录选择 `SelfContained`、`Trimmed` 或 `NativeAot` 发布，输出继续保存在父目录的 `artifacts/` 中。下例在 macOS arm64 生成并运行本机版。

```sh
dotnet publish Workbench.LanguageConsumer -c Release -r osx-arm64 \
  -p:PublishProfile=NativeAot -o ../artifacts/publish/osx-arm64/NativeAot
(cd ../artifacts/publish/osx-arm64/NativeAot && ./Workbench.LanguageConsumer)
```

Inter Regular 原件来自 Inter v4.1，经 AtomUI.Fonts 仓库的已登记资产取得。它采用 SIL Open Font License 1.1，许可全文随源码和资源包交付。原文件 SHA-256 为 `40d692fce188e4471e2b3cba937be967878f631ad3ebbbdcd587687c7ebe0c82`。[Inter v4.1](https://github.com/rsms/inter/releases/tag/v4.1) · [AtomUI.Fonts 字体清单](https://github.com/AtomUI/AtomUI.Fonts/blob/7ac7821a2300973ef1707b51ed165c1f4694f6d3/src/AtomUI.Fonts.Inter/font-manifest.json)
