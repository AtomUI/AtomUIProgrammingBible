# 侧栏布局

在安装 .NET SDK 10.0.403 的桌面环境中，从手册仓库根目录运行。例子使用 AtomUI 6.3.3、Avalonia 12.2.1。

```sh
dotnet run --project samples/LayoutSidebar/LayoutSidebar.csproj -c Release
```

先打开侧栏，观察 Inline 模式下正文为侧栏让出 176 DIP。保持侧栏打开，切换到 Overlay，观察正文回到完整宽度而侧栏盖在左侧。关闭侧栏后正文完整可见。两个按钮位于侧栏的覆盖范围之外。

AtomUI 的 `SplitView` 在该版本标记为不支持 Browser。这个示例使用桌面 `AtomUI.Desktop.Controls.Window`。
