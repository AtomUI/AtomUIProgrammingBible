---
title: 启动屏
---

## 23.2 启动屏

工作台先检查本地缓存，再准备工作区。尚不知道总量时只说明正在做什么，随后用 0 到 1 的比例报告进度。比如 65% 对应 `0.65`，直接传 65 会把百分数当成比例。桌面应用由 `SplashWindow` 承载启动反馈，`UseMainWindow(...)` 的工厂负责准备并返回主窗口。

![Dispatch Workbench 实际启动窗口，提示正在准备调度工作区，蓝色进度条到达 65%。](./images/splash-progress.webp)

*桌面样例已载入本地缓存，正在准备工作区。这一帧属于独立的启动屏窗口。*

### 在页面内试用启动反馈

在下面的示例点击 **Start** 查看不定进度，再点 **Report 65%**。点击 **Show failure** 后，卡片显示错误消息和关闭入口。点击卡片右上角关闭，再次点击 **Start** 即可重试。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Splash_Inline" height="376" source="true" />

内嵌 `Splash` 时，在作用域内合并 `SplashDefaultTheme`。设置 `Title`、`Message`，由 `IsIndeterminate` 决定是否显示已知进度。确定进度用 `0` 到 `1` 的 `Progress` 值，进度条由模板中的 `SplashProgressBar` 绘制。错误时将 `Status` 设为 `SplashStatus.Error`，默认主题隐藏进度条并显示关闭入口。页面在 `CloseRequested` 中决定隐藏卡片、显示重试入口或切换到其他内容。

### 在桌面应用交接主窗口

在 [应用的 AtomUI 注册](../../fundamentals/startup-and-registration.md)中调用下面的配置。示例用短暂延时模拟读取缓存和准备工作区。接入业务时，将这两处替换为可取消的异步准备操作，并在测得进度时报告。

```csharp
using AtomUI;
using AtomUI.Controls;
using Avalonia.Controls;

namespace DispatchApp;

internal static class DispatchStartup
{
    public static void Configure(IAtomUIBuilder builder)
    {
        builder.UseSplash(SplashMode.Auto, splash => splash
            .WithTitle("Dispatch Workbench")
            .WithMessage("Checking the local dispatch cache..."));
        builder.UseMainWindow(CreateMainWindowAsync);
    }

    private static async Task<Window> CreateMainWindowAsync(MainWindowContext startup)
    {
        await Task.Delay(250, startup.CancellationToken);
        startup.Progress.Report(new StartupProgress(
            "Preparing the dispatch workspace...", 0.65));

        await Task.Delay(450, startup.CancellationToken);
        return new DispatchWindow();
    }
}
```

- 工厂在经典桌面生命周期的 UI 主循环开始后运行。把 `startup.CancellationToken` 传给准备操作，避免在 UI 线程同步等待 I/O。
- 配置启动消息后，可在尚无数值时保持不定进度。`StartupProgress` 的 `Message` 为 `null` 时保留既有消息，`Fraction` 为 `null` 时保留现有进度显示。首次报告数值后，启动屏切换为确定进度。
- 启动流程将工厂返回的窗口赋给 `MainWindow` 并显示它，等主窗口提交首帧后关闭启动屏。注册工厂的应用统一由该入口创建主窗口，移除 `OnFrameworkInitializationCompleted` 中直接设置 `MainWindow` 的代码。
- 工厂失败时，已显示的启动屏会呈现错误，用户可用关闭按钮或 Esc 确认。确认后启动异常继续交给应用的异常处理。适合在这里显示对用户可理解的失败原因，详细诊断由应用记录。

`SplashMode.Auto` 在 JIT 和 ReadyToRun 桌面运行时显示启动屏，NativeAOT 下跳过；`Always` 在桌面构建中始终尝试显示，`Off` 关闭启动屏。`SplashWindow` 会先于主窗口登记自己的主题和所需资源。用 `WithControlTheme<TTheme>()` 定制它时，把资源放进该主题字典，并使用可在提交主主题前解析的资源。

### 让启动屏先加载应用字体

样例中的英文统一使用 `AtomUI.Fonts.AlibabaSans` 6.3.2。启动屏会在 Avalonia 的 `AfterSetup` 之前测量文字。配合本章的 Avalonia 版本，在桌面端通过 `AfterPlatformServicesSetup` 提前注册字体集合。把这段接在 `WithAtomUIDefaultOptions()` 之后，并在 AtomUI 注册里调用 `builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily)`，让工作台主题也采用同一字体。

```csharp
using AtomUI.Fonts.AlibabaSans;
using Avalonia.Media;

// appBuilder 已设置桌面后端。
appBuilder
    .With(new FontManagerOptions { DefaultFamilyName = AlibabaSansFontConstants.FontFamily })
    .AfterPlatformServicesSetup(_ =>
        FontManager.Current.AddFontCollection(new AlibabaSansFontCollection()));
```
