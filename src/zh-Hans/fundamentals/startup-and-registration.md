---
title: 启动与注册
---

沿用「第一个应用」的桌面启动方式。本章用含属性、滚动和抽屉三页的示例，分辨哪个入口选择宿主，哪个入口启用控件，何时能创建窗口和读取主题。运行后应看到浅色的「框架原理」窗口，并能在三页之间切换。 [第一个应用](../get-started/first-application.md)

示例使用 .NET SDK 10.0.403、`net10.0`、Avalonia 12.2.2 和 AtomUI 6.4.0-preview.1 的预览包。取得手册源码后，从仓库根目录运行。后续三章沿用同一项目。 [完整示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/FrameworkPrinciples)

```sh
dotnet run --project samples/FrameworkPrinciples/FrameworkPrinciples.csproj -c Release
```

## 4.1 宿主职责

Avalonia 的 `AppBuilder` 将应用类型与窗口系统、渲染和生命周期入口组合起来。桌面端用 `UseAtomUIPlatformDetect()` 选择 Avalonia 桌面后端，`WithAtomUIDefaultOptions()` 为当前平台设置 AtomUI 推荐的选项。`StartWithClassicDesktopLifetime(args)` 启动桌面应用生命周期。

在示例的 `Program.cs` 中，`ConfigureAtomUI` 接收已选择宿主的构建器。用同一配置启动单视图宿主时，改动发生在构建器的宿主和启动入口，以及应用最终赋值的容器。控件注册和页面数据可以复用。 [桌面宿主入口源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/DesktopAppBuilderExtensions.cs)

```csharp
[STAThread]
public static void Main(string[] args) => ConfigureAtomUI(
        AppBuilder.Configure<App>().UseAtomUIPlatformDetect().WithAtomUIDefaultOptions())
    .StartWithClassicDesktopLifetime(args);
```

![启动图示，从平台初始化和 AtomUI 配置到内核挂接，再到桌面窗口或单视图](./images/startup-registration-flow.svg)

## 4.2 框架分层

以在窗口中显示一个订单编辑按钮为例，Avalonia 接收平台输入，提供属性系统、布局、数据绑定与事件路由。AtomUI 的共享层提供控件机制和共用契约，桌面包提供该场景实际使用的按钮、窗口、输入框和抽屉。设计语言与控件取值包一起决定这些控件在指定主题中的视觉值。

| 检查位置 | 能解释的现象 |
| --- | --- |
| Avalonia 宿主与基础设施 | 窗口由哪个平台打开，输入如何送入应用，视图如何布局。 |
| `AtomUI.Core` | AtomUI 何时挂接，当前应用的主题和本地化服务何时就绪。 |
| `AtomUI.Controls.Shared`、`AtomUI.Controls` | 多个控件或使用环境可共享哪些契约与机制，例如桌面与可选控件复用的滚动基础。 |
| `AtomUI.Desktop.Controls`、可选桌面包 | 页面上的控件由哪个包启用，DataGrid 等额外控件需要哪些引用。 |
| Ant Design 设计语言与对应取值包 | 控件有哪些已注册的设计语言取值，初始界面使用哪种外观。 |

保留窗口、数据和控件包，把 `WithAppearance` 从 `Light` 改为 `Dark` 后重新启动。对照窗口初始外观，并用一次相同输入确认编辑行为。这个改动作用于初始主题选择。 [启动与注册架构](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/foundations/startup-and-registration.md)

## 4.3 包注册

在示例的 `FrameworkPrinciples.csproj` 中，`Avalonia.Desktop` 提供桌面宿主，`AtomUI.Desktop.Controls.Themes.AntDesign` 带入 Ant Design 桌面取值及对应依赖，`AtomUI.Generator` 参与生成应用挂接代码。可选包要同时核对控件包和该设计语言下的取值覆盖。

```csharp
public static AppBuilder ConfigureAtomUI(AppBuilder builder) => builder.UseAtomUI(atom =>
{
    atom.UseDesktopControls();
    atom.UseAntDesign(language => language.AddDesktopControls());
    atom.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
});
```

这里 `UseDesktopControls()` 启用控件包，`UseAntDesign(...)` 登记设计语言，`AddDesktopControls()` 显式提供桌面及共用控件的 Ant Design 取值。使用生成式包注册的应用，也可由构建时链接的包和启动时启用的语言推导适用取值。排查启动错误时，依次检查实际还原的包版本、控件包启用、语言登记及取值覆盖。 [Ant Design 桌面取值入口](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/AntDesignDesktopControlsExtensions.cs)

> [!IMPORTANT]
> 保留 `App : Application` 上的 `partial`。应用生成的 `RegisterServices()` 覆写负责挂接 AtomUI。一次启动只在同一个 `AppBuilder` 上登记一次 `UseAtomUI`。

`UseAtomUI` 调用登记配置回调。普通桌面启动在平台服务就绪后运行该回调，随后生成的挂接入口在应用初始化早期提交 AtomUI 内核。Browser 等单线程运行时使用挂接时的同步路径。依赖应用资源或已打开窗口的工作放到相应的应用或视图生命周期。 [启动生命周期](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/systems/startup/lifecycle.md)

启用 Extras 时，`UseDesktopExtras()` 是 `ExtrasThemeManagerBuilderExtensions` 提供的扩展方法。若编译器找不到它，先检查 `AtomUI.Desktop.Controls.Extras` 包引用与 `using AtomUI.Desktop.Controls`，再检查桌面主包是否一并注册。

## 4.4 应用生命周期

应用在 `App.cs` 的 `OnFrameworkInitializationCompleted()` 中接收宿主提供的生命周期。桌面端把窗口设为 `MainWindow`，单视图端把同一个 `LabView` 设为 `MainView`。要运行单视图分支，需要实际提供 `ISingleViewApplicationLifetime` 的入口，例如上游 Browser Gallery 的 `StartBrowserAppAsync`。本示例的启动命令使用桌面入口。 [Avalonia 应用生命周期](https://docs.avaloniaui.net/docs/fundamentals/application-lifetimes) · [AtomUI Browser Gallery](https://github.com/AtomUI/AtomUI/tree/v6.4.0-preview.1/controlgallery/AtomUIGallery.Browser)

```csharp
public override void OnFrameworkInitializationCompleted()
{
    switch (ApplicationLifetime)
    {
        case IClassicDesktopStyleApplicationLifetime desktop:
            desktop.MainWindow = new MainWindow();
            break;
        case ISingleViewApplicationLifetime singleView:
            singleView.MainView = new LabView();
            break;
    }

    base.OnFrameworkInitializationCompleted();
}
```

桌面端关闭单个窗口后是否退出，由生命周期的 `ShutdownMode` 决定。示例只有一个窗口，沿用关闭最后一个窗口后退出的行为。单视图应用切换内容时，页面可以离开视觉树，宿主仍可继续运行。把页面输入订阅随页面挂载和卸载释放，把应用级资源交给宿主的退出边界。 [挂载与卸载](./control-tree-and-hosts.md)
