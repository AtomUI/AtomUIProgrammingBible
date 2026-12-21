# 把一个验证窗口从 5.1.4 迁入 6.x

[第 36.1 节](../../src/zh-Hans/extensions-and-deployment/migration-and-compatibility.md)对照桌面包和启动入口。两个应用都以 `net10.0` 编译，使用 `Shared` 中同一份 AXAML、按钮事件和 Fluent 资源。请在本目录逐个运行，关窗后再执行下一条命令。

```sh
dotnet run --project Before -c Release
dotnet run --project After -c Release
```

| 入口 | 直接引用的桌面包或取值包 | Avalonia | 注册位置 |
| --- | --- | --- | --- |
| Before | AtomUI.Desktop.Controls 5.1.4 | 11.3.10 | App.Initialize |
| After | AtomUI.Desktop.Controls.Themes.AntDesign 6.4.0-preview.1 | 12.2.2 | Program.BuildAvaloniaApp |

两次都应显示「AtomUI 安装验证」。点一次「验证 AtomUI」后应显示「已收到 AtomUI 按钮的点击事件。」在两个窗口中分别检查按钮样式与事件。After 的程序入口与[安装指南](../../src/zh-Hans/get-started/installation.md)一致，下一步可直接比较[发货核对单](../AtomUIQuickStart/README.md)的主窗口文件。

本例保留两个版本的依赖和启动代码，便于回看。业务草稿格式的转换与恢复见[6.x 迁移练习](../MigrationAndCompatibility/README.md)。
