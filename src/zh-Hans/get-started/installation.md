---
title: 安装 Avalonia 和 AtomUI
---

从空目录创建一个 Avalonia 桌面应用，再给它装上 AtomUI 控件。先确认模板自带的窗口可以打开，最后点击窗口里的蓝色「验证 AtomUI」按钮，看到反馈文字改变。这样可以分别检验 .NET 环境、Avalonia 宿主和 AtomUI 的控件注册。

> [!TIP]
> 已解压离线手册并安装 .NET 10 SDK 时，先进入解压目录的 `samples`，执行 `dotnet run --project MigrationFrom5/After -c Release`，可用包内依赖直接检查安装验证窗口。再运行 `dotnet run --project AtomUIQuickStart -c Release` 进入核对单。下面从空目录建项的路线需要安装 Avalonia 模板并取得 NuGet 包。

## 1. 准备 .NET SDK

本文使用 .NET 10 SDK，项目目标框架为 `net10.0`。从 .NET 下载页选择与你的系统和 CPU 架构对应的 **SDK**。Linux 可按下载页提供的发行版说明安装。安装后重新打开终端，运行下面的命令，确认 SDK 列表中有 `10.0`，当前目录使用的版本可构建 `net10.0` 项目。[.NET 10 SDK 下载](https://dotnet.microsoft.com/download/dotnet/10.0)

```sh
dotnet --list-sdks
dotnet --version
```

本次安装固定到 6.4.0-preview.1。预览包需要显式指定版本，省略版本可能取得另一个稳定版。Avalonia 模板负责生成项目文件，项目实际引用的 Avalonia 版本在创建项目时单独指定。

| 用途 | 包与版本 |
| --- | --- |
| 生成 Avalonia 桌面工程 | `Avalonia.Templates` `12.0.2` |
| 运行桌面窗口 | `Avalonia` 和 `Avalonia.Desktop` `12.2.2` |
| 安装桌面控件及 Ant Design 取值 | `AtomUI.Desktop.Controls.Themes.AntDesign` `6.4.0-preview.1` |
| 编译期生成注册代码 | `AtomUI.Generator` `6.4.0-preview.1`，仅供当前项目构建 |

## 2. 安装 Avalonia 模板并运行窗口

在准备存放项目的目录中运行以下命令。`-f` 选择目标框架，`-av` 将新项目的 Avalonia 包引用设为 `12.2.2`。创建项目时会还原工程依赖。[Avalonia 模板安装说明](https://docs.avaloniaui.net/docs/get-started/install-avalonia)

> [!TIP]
> 已装过 Avalonia 模板时，先运行 `dotnet new avalonia.app --help`。若模板支持 `-f` 和 `-av`，可直接从创建项目的命令开始。

```sh
dotnet new install Avalonia.Templates@12.0.2
dotnet new avalonia.app -n AtomUIQuickStart -o AtomUIQuickStart -f net10.0 -av 12.2.2
cd AtomUIQuickStart
dotnet run
```

看到显示 `Welcome to Avalonia!` 的窗口后，关闭窗口。后面的命令均在包含 `AtomUIQuickStart.csproj` 的目录执行。

## 3. 安装并启用 AtomUI

安装桌面控件的 Ant Design 取值包。它会引入桌面控件及所需的设计语言包。还原后可列出直接与传递依赖，检查 `Avalonia` 解析到 `12.2.2`，`AtomUI.Desktop.Controls` 与取值包解析到 `6.4.0-preview.1`。[AtomUI 6.4.0-preview.1 NuGet 包](https://www.nuget.org/packages/AtomUI.Desktop.Controls.Themes.AntDesign/6.4.0-preview.1)

```sh
dotnet add package AtomUI.Desktop.Controls.Themes.AntDesign --version 6.4.0-preview.1
dotnet add package AtomUI.Generator --version 6.4.0-preview.1
dotnet list package --include-transitive
```

在 `AtomUIQuickStart.csproj` 中给生成器引用加上 `PrivateAssets="all"`。应用用它在编译时生成登记代码，打包时无需将生成器作为依赖传给使用方。

```xml
<PackageReference Include="AtomUI.Generator" Version="6.4.0-preview.1" PrivateAssets="all" />
```

将 `Program.cs` 替换为下方内容。`UseAtomUIPlatformDetect()` 配置桌面宿主。`UseDesktopControls()` 注册桌面控件，`UseAntDesign()` 启用 Ant Design 并选用 DaybreakBlue 主题。

> [!IMPORTANT]
> 保留模板中 `App.axaml.cs` 的 `partial` 声明和创建主窗口的代码。AtomUI 生成器通过这个声明把控件初始化接入应用启动流程。

```csharp
using System;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using Avalonia;

namespace AtomUIQuickStart;

internal class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseAtomUIPlatformDetect()
        .WithAtomUIDefaultOptions()
        .WithInterFont()
        .UseAtomUI(builder =>
        {
            builder.UseDesktopControls();
            builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
        })
        .LogToTrace();
}
```

保留 `App.axaml` 中的 `FluentTheme`，它继续为模板使用的 Avalonia 控件提供样式。[AtomUI 应用入口配置](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/README.zh-CN.md#配置程序入口文件)

## 4. 验证控件和点击事件

替换 `MainWindow.axaml`。`atom` 前缀用于引用 AtomUI 控件，`atom:Button` 是这次验证的主按钮。窗口和状态文字仍使用 Avalonia 自带控件。

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:atom="https://atomui.net"
        x:Class="AtomUIQuickStart.MainWindow"
        Title="AtomUI 安装验证"
        Width="480"
        Height="240">
    <StackPanel Margin="32" Spacing="16" VerticalAlignment="Center">
        <TextBlock Text="验证 AtomUI 安装" FontSize="24" FontWeight="SemiBold" />
        <TextBlock x:Name="StatusText"
                   Text="点击按钮确认控件可以使用。"
                   TextWrapping="Wrap" />
        <atom:Button Content="验证 AtomUI"
                     ButtonType="Primary"
                     HorizontalAlignment="Left"
                     Click="OnVerifyClick" />
    </StackPanel>
</Window>
```

替换 `MainWindow.axaml.cs`。点击事件只更新窗口内的确认文字。

```csharp
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUIQuickStart;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnVerifyClick(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "已收到 AtomUI 按钮的点击事件。";
    }
}
```

再次运行 `dotnet run`。窗口应显示蓝色的「验证 AtomUI」按钮。点击后，窗口内的文字更新为「已收到 AtomUI 按钮的点击事件。」

![安装验证窗口中蓝色的 AtomUI 主按钮，以及点击后显示的确认文字](./images/installation-verified.webp)

*macOS 桌面运行画面。按钮使用 Ant Design 的 DaybreakBlue 主题。*

需要对照文件时，可运行[安装验证工程](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/MigrationFrom5)。在手册根目录执行 `dotnet run --project samples/MigrationFrom5/After -c Release`。`After` 引用同级 `Shared` 中的窗口和应用资源。按本页从模板建项时，这些文件直接位于项目根目录。

## 遇到安装问题时

| 现象 | 先检查哪里 |
| --- | --- |
| `dotnet new` 找不到 `avalonia.app` | 运行 `dotnet new list avalonia`，确认模板安装成功。模板与工程的 NuGet 包引用各有自己的版本。 |
| 还原提示 `NU1605` 或包版本冲突 | 用 `dotnet list package --include-transitive` 查看解析结果。检查项目文件是否把部分 Avalonia 包固定到了更早的版本。已有项目也要检查 `Directory.Packages.props`。 |
| AXAML 无法解析 `atom:Button` | 检查启动项目是否引用了取值包，然后核对 `xmlns:atom="https://atomui.net"` 和包还原结果。 |
| 启动时报 AtomUI 尚未挂接 | 核对 `App` 的 `partial` 声明，以及 `Program.cs` 是否调用了 `UseAtomUI()`。 |

安装完成后，按[第一个应用](./first-application.md)将验证窗口改成发货核对单。
