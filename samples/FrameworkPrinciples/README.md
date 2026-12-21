# 框架原理示例

在 macOS、Windows 或 Linux 的 Avalonia 桌面开发环境中，用 .NET SDK 10.0.403 运行。项目使用 `net10.0`、Avalonia 12.2.2 和 AtomUI 6.4.0-preview.1。由手册仓库根目录执行。

```sh
dotnet run --project samples/FrameworkPrinciples/FrameworkPrinciples.csproj -c Release
```

| 场景 | 操作与预期 |
| --- | --- |
| 属性与绑定 | 两次分别用「开始直接绑定」「开始草稿绑定」恢复同一原始订单。都把名称替换为「办公耗材（补单）」后取消。直接绑定的原订单和列表首行均已改名，草稿绑定保留原名。 |
| 布局与输入 | 在 180 DIP 的内层视口滚到 500 DIP，再转动一格。开启接力时外层滚动，关闭时外层偏移保持。Tab 切换焦点。用鼠标主键对照纵向起手和横向起手，再试快速和持续按压后的松手。 |
| 控件树与宿主 | 先用「局部宿主打开」再用「窗口根打开」，比较同一抽屉的右侧边界。切到其他页再回来，继续验证输入操作。 |

`Program.cs` 配置桌面入口和共用 AtomUI 注册，`App.cs` 按宿主生命周期创建窗口或单视图，`LabView.axaml` 是共用内容。`BindingView`、`LayoutView` 和 `HostView` 保存各章使用的完整场景。
