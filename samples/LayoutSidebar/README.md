# 侧栏布局

在安装 .NET SDK 10.0.403 的桌面环境中，从手册仓库根目录运行。例子使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2。

```sh
dotnet run --project samples/LayoutSidebar/LayoutSidebar.csproj -c Release
```

先打开侧栏，观察 Inline 模式下正文为侧栏让出 176 DIP。保持侧栏打开，切换到 Overlay，观察正文回到完整宽度而侧栏盖在左侧。关闭侧栏后正文完整可见。两个按钮位于侧栏的覆盖范围之外。

这个工程使用桌面窗口 `AtomUI.Desktop.Controls.Window`。从 AtomUI 6.3.5 起，`SplitView` 也支持 Browser 单视图。参见[第 8.7 节「侧栏」](../../src/zh-Hans/controls/layout-containers/split-view.md)和[浏览器示例源码](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/controls/layout/split-view)。
