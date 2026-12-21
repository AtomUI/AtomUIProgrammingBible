# 发货核对单

对应[第 2 章](../../src/zh-Hans/get-started/first-application.md)。安装 .NET 10 SDK，使用 `samples/global.json` 指定的 SDK 补丁版本。示例按 Avalonia 12.2.2、AtomUI 6.4.0-preview.1 和 Ant Design 的 Daybreak Blue 主题运行。

在本目录执行以下命令。手册离线包已带本例所需的 NuGet 包。单独使用源码仓库时，首次还原需能访问 NuGet 或已有对应缓存。

```sh
dotnet run -c Release
```

1. 确认初始为 0 / 3，「重新核对」不可用。
2. 先勾选运单，再勾选数量，读数到 2 / 3。取消运单后退到 1 / 3。
3. 勾选剩下两项，进度填满。点「重新核对」后全部取消，读数归零，按钮再次禁用。

`Program.cs` 和安装指南使用同一注册入口。`MainWindow.axaml` 与 `MainWindow.axaml.cs` 是第 2 章的完成态。若要先体验安装验证窗口，请运行[迁移对照中的 After](../MigrationFrom5/README.md)。
