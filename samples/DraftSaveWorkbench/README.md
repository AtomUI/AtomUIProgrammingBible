# 第 33 章 · 自定义控件包

示例由草稿保存栏控件包、Ant Design 取值包、独立桌面应用和 Headless 测试组成。应用通过本地 NuGet 源安装示例包，控件项目和取值项目同版本打包。

在本目录用 .NET 10 SDK 运行以下命令。上一级 `samples/NuGet.Config` 为各示例配置了共用的本地包源和缓存。

```sh
mkdir -p ../artifacts/packages
dotnet pack Workbench.Extensions.Controls -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.AntDesign -c Release -o ../artifacts/packages
dotnet test Workbench.Consumer.Tests -c Release --logger 'console;verbosity=normal'
dotnet run --project Workbench.Consumer -c Release
```

点击桌面窗口里的「保存」，计数从 0 变为 1。测试使用同一个窗口与启动注册，通过一次指针点击验证计数、事件和控件样式。

重新打包已安装的示例包时，使用新的版本号。同步更新两个包项目的 `Version` 与消费项目中的取值包版本，再按相同顺序打包和运行。

第 34 章沿用本目录的控件包、Ant Design 取值包和保存命令。派生语言、资源包和消费验证工程位于同级的 [DesignLanguageAndResources](../DesignLanguageAndResources/README.md)。

第 36 章在同级的 [MigrationAndCompatibility](../MigrationAndCompatibility/README.md) 保留 6.2.15 与 6.4.0-preview.1 的迁移对照工程、草稿样本和回退步骤。
