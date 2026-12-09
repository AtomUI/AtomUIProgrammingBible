---
title: 设计语言与资源包
---

沿用[第 33 章的草稿保存栏](./custom-control-package.md)和 `ORD-1001`，为同一个 `DraftSaveBar` 增加派生语言 Harbor、具名主题 Cedar 和双语文案。用独立应用安装这些包，在同一窗口切换外观与界面语言，再点击一次「保存」。看到间距、文字和保存次数各自按预期更新，就可以确认配置进入了实际控件。

示例使用 AtomUI `6.3.3`、Avalonia `12.2.1` 和 `net10.0`。源码在手册仓库的 `examples/CustomControlPackage/DesignLanguageAndResources/`。父目录的控件包、Ant Design 取值包、`DraftViewModel.cs` 和本地 `NuGet.Config` 由第 33 章提供。本章继续使用版本 `1.0.0` 的本地示例包。

| 包或项目 | 负责的内容 | 消费入口 |
| --- | --- | --- |
| `Workbench.Extensions.DesignLanguages.Harbor` | Harbor 的种子、变体、语言 Token 和全局推导 | `UseHarbor()` |
| `Workbench.Extensions.Controls.Themes.Harbor` | Harbor 下的保存栏间距、继承的 Ant Design 取值和编译后的 Cedar | `AddHarborWorkbench()` |
| `Workbench.Extensions.Resources` | Inter Regular、自制稿件图标和英文源文案 | `WithWorkbenchFont()`、`DraftMark`、`UseWorkbenchResources()` |
| `Workbench.Extensions.Resources.I18n.ZhCN` | 可在编译期导入的简体中文译文 | NuGet 引用和 `UseLanguages()` |
| `Workbench.LanguageConsumer` | 独立消费应用 | 验证语言、主题、资源和保存命令 |

## 34.1 定义设计语言

新设计语言适用于一整套取值规则需要独立演进的场景。项目希望保留现有样式和变体，同时改动少数规则时，可以派生现有语言。只需给现有语言提供品牌色或固定变体时，用具名主题即可。

Harbor 继承 Ant Design 的桌面推导，把默认主色种子设为 `#3156C8`。它保留默认风格，声明 `Default` 和 `Compact` 两种密度，并用语言 Token `ActionGap` 表达草稿说明与主操作的距离。在常规密度下取 20 DIP，紧凑密度下取 14 DIP。明暗仍由选择中的 `Appearance` 传入基语言，本文的可复现对照固定为亮色。

创建 `DesignLanguageAndResources/Directory.Build.props`，让下面的包和消费工程统一使用目标框架与包版本。同目录的 `README.md` 用作 NuGet 包的运行说明。

```xml
<Project>
    <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
        <PackageId>$(MSBuildProjectName)</PackageId>
        <Version>1.0.0</Version>
        <PackageReadmeFile>README.md</PackageReadmeFile>
    </PropertyGroup>
    <ItemGroup>
        <None Include="$(MSBuildThisFileDirectory)README.md" Pack="true" PackagePath="/" />
    </ItemGroup>
</Project>
```

在此目录下创建 `Workbench.Extensions.DesignLanguages.Harbor/Workbench.Extensions.DesignLanguages.Harbor.csproj`。

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <Description>A derived design language for the AtomUI manual workbench.</Description>
    </PropertyGroup>
    <ItemGroup>
        <PackageReference Include="AtomUI.DesignLanguages.AntDesign" Version="6.3.3" />
        <PackageReference Include="AtomUI.Generator" Version="6.3.3" PrivateAssets="all" />
    </ItemGroup>
</Project>
```

在同一项目创建 `HarborLanguage.cs`。`HarborToken` 继承 `AntDesignToken`，使框架能沿语言 Token 的继承关系查找基语言的控件取值。对全局颜色和排版，`DeriveGlobal` 继续调用 Ant Design 推导，并传入当前的变体与 Token。生成的 `DesignLanguageRegistration` 把 Harbor 加入应用可选语言目录。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Generated.WorkbenchExtensionsDesignLanguagesHarbor;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;
using Avalonia.Media;

namespace Workbench.Extensions.DesignLanguages.Harbor;

[LanguageDesignToken]
public partial class HarborToken : AntDesignToken
{
    /// <summary>Gap between a task description and its primary action, in DIPs.</summary>
    public partial double ActionGap { get; set; }
}

[DesignLanguage]
public sealed class HarborLanguage : DesignLanguage<HarborToken>
{
    private static readonly AntDesignLanguage AntDesign = new();

    public override string Id => "Harbor";

    public override DesignLanguageAxes Axes { get; } = new(
        [AntDesignLanguage.DefaultStyle], AntDesignLanguage.DefaultStyle,
        [DesignDensity.Default, DesignDensity.Compact], [DesignIdiom.Desktop],
        [GlobalTokenSchema.Get(nameof(DesignToken.ColorPrimary))]);

    public override void DefineSeeds(in DesignVariant variant, DesignToken seed, HarborToken languageSeed)
    {
        AntDesign.DefineSeeds(variant, seed, languageSeed);
        seed.ColorPrimary = Color.Parse("#3156C8");
    }

    public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, HarborToken language)
    {
        AntDesign.DeriveLanguage(variant, seed, language);
        language.ActionGap = variant.Density == DesignDensity.Compact ? 14 : 20;
    }

    public override void DeriveGlobal(in TokenEvaluationContext<HarborToken> context, DesignToken token) =>
        AntDesign.DeriveGlobal(new TokenEvaluationContext<AntDesignToken>(context.Variant, context.Language), token);
}

public static class HarborLanguageExtensions
{
    /// <summary>Enables the Harbor language and configures its value packages.</summary>
    public static IAtomUIBuilder UseHarbor(this IAtomUIBuilder builder,
        Action<DesignLanguageBuilder<HarborLanguage>> configure)
    {
        DesignLanguageRegistration.Register(builder.Theme);
        configure(new DesignLanguageBuilder<HarborLanguage>(builder));
        return builder;
    }
}
```

## 34.2 主题与取值包

第 33 章的控件包已经声明 `DraftSaveBarToken.ActionSpacing`，默认模板会读取它。Harbor 的取值包给这个 Token 接上 `ActionGap`。模板、`action` 语义部件、命令和事件沿用控件包的现有实现。

创建 `Workbench.Extensions.Controls.Themes.Harbor/Workbench.Extensions.Controls.Themes.Harbor.csproj`，引用派生语言项目和第 33 章的 Ant Design 取值包。后者把控件包及其所需的桌面 Ant Design 取值一起带入。`AtomUIThemeDefinition` 将具名主题加入构建输入。

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <Description>DraftSaveBar values and the Cedar theme for Harbor.</Description>
    </PropertyGroup>
    <ItemGroup>
        <ProjectReference Include="../Workbench.Extensions.DesignLanguages.Harbor/Workbench.Extensions.DesignLanguages.Harbor.csproj" />
        <PackageReference Include="Workbench.Extensions.Controls.Themes.AntDesign" Version="1.0.0" />
        <PackageReference Include="AtomUI.Generator" Version="6.3.3" PrivateAssets="all" />
        <AtomUIThemeDefinition Include="Themes/Cedar.theme.xml" />
    </ItemGroup>
</Project>
```

新建 `Workbench.Extensions.Controls.Themes.Harbor/Themes/Cedar.theme.xml`。`Language="Harbor"` 指明所属语言；`Id="HarborCedar"` 供应用选择。XML 只改主色，未固定密度，因此应用可用 Cedar 搭配 `Compact`。构建期校验语言和 Token 名称，并生成主题注册代码。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Theme xmlns="https://atomui.net/schemas/theme/v2"
       Id="HarborCedar" Name="Cedar" Language="Harbor">
  <Tokens>
    <Token Name="ColorPrimary" Value="#0F766E" />
  </Tokens>
</Theme>
```

新建 `Workbench.Extensions.Controls.Themes.Harbor/HarborWorkbenchExtensions.cs`。先登记继承所需的 Ant Design 取值，再登记 Harbor 的规则与 Cedar。这样 Harbor 会用专用规则计算保存栏间距，模板内的普通桌面按钮仍能取得基语言的规则。

```csharp
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Generated.WorkbenchExtensionsControlsThemesHarbor;
using AtomUI.Theme.Languages;
using Workbench.Extensions.Controls.Themes.AntDesign;
using Workbench.Extensions.DesignLanguages.Harbor;

[assembly: DesignLanguageThemePackage(typeof(HarborLanguage))]

namespace Workbench.Extensions.Controls.Themes.Harbor;

[ControlTokenRule]
internal sealed class HarborDraftSaveBarRule : IControlTokenRule<HarborToken, DraftSaveBarToken>
{
    public void Apply(in TokenEvaluationContext<HarborToken> context, ControlTokenTarget<DraftSaveBarToken> target)
    {
        target.Own.ActionSpacing = context.Language.ActionGap;
    }
}

public static class HarborWorkbenchExtensions
{
    public const string CedarTheme = "HarborCedar";

    /// <summary>Registers inherited values, the Harbor rule, and Cedar's compiled theme.</summary>
    public static DesignLanguageBuilder<HarborLanguage> AddHarborWorkbench(
        this DesignLanguageBuilder<HarborLanguage> language)
    {
        var ant = new DesignLanguageBuilder<AntDesignLanguage>(language.Root);
        ant.AddDesktopControls().AddWorkbenchControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        ThemePackageRegistration.Register(language.Theme);
        return language;
    }
}
```

> [!IMPORTANT]
> 应用需要为每组已启用的控件包和设计语言提供取值。派生语言可以继承取值，但要让基语言的规则参与登记。示例用 `AddHarborWorkbench()` 统一登记基语言取值，应用配置中的 `UseAntDesign()` 负责启用 Ant Design。

若将来要改变某个控件的视觉树，可在对应的语言取值包内提供编译型 `ControlTheme`。以目标控件的类型为资源键，保留必需的 `PART_*` 节点以及已公开的语义部件。对于本例的颜色和间距，两种配置已经能复用现成模板。应用局部调整按钮属性时，仍可按第 33 章使用 `DraftSaveBarActionStyle`。

## 34.3 制作资源包

字体与图标可以共用资源程序集。本例将它们和英文源 Catalog 放在 `Workbench.Extensions.Resources`。简体中文译文单独打包，消费应用可以按需要安装。界面语言决定标题和按钮文案，主题选择仍由 `ThemeSelection` 管理，二者可以独立切换。

### 封装字体与图标

创建 `Workbench.Extensions.Resources/Workbench.Extensions.Resources.csproj`。将示例保留的 `Inter-Regular.ttf` 放在 `Assets/`，并保留同项目的 `FONT-LICENSE.txt`。字体来自 Inter v4.1，遵循 SIL Open Font License 1.1。后续替换字体时，先确认实际字族名称、字符覆盖和分发许可能满足页面需要。[Inter v4.1](https://github.com/rsms/inter/releases/tag/v4.1)

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <Description>Embedded font, icon and source-language catalog for the workbench.</Description>
        <AtomUILanguageModuleId>Workbench.Extensions.Resources</AtomUILanguageModuleId>
    </PropertyGroup>
    <ItemGroup>
        <PackageReference Include="AtomUI.Core" Version="6.3.3" />
        <PackageReference Include="AtomUI.Fonts.Shared" Version="1.0.0" />
        <PackageReference Include="Avalonia" Version="12.2.1" />
        <PackageReference Include="AtomUI.Generator" Version="6.3.3" PrivateAssets="all" />
        <AvaloniaResource Include="Assets/Inter-Regular.ttf" />
        <None Update="FONT-LICENSE.txt" Pack="true" PackagePath="/" />
    </ItemGroup>
</Project>
```

新建 `Workbench.Extensions.Resources/WorkbenchFont.cs`。集合 URI `fonts:WorkbenchInter` 标识本包，`avares://` 地址定位嵌入资源所在程序集。完整字体族 URI 用 `#Inter` 选择内部字族，应用要在 `AppBuilder` 上注册该集合，再设置文本控件的 `FontFamily`。

```csharp
using AtomUI.Fonts.Shared;
using Avalonia;
using Avalonia.Media.Fonts;

namespace Workbench.Extensions.Resources;

public static class WorkbenchFont
{
    private static readonly Uri CollectionKey = new("fonts:WorkbenchInter");

    public const string Family = "fonts:WorkbenchInter#Inter";

    /// <summary>Registers the embedded Inter Regular face.</summary>
    public static AppBuilder WithWorkbenchFont(this AppBuilder builder) =>
        builder.ConfigureFonts(manager => FontCollectionRegistration.EnsureRegistered(
            manager, CollectionKey, static () => new Collection()));

    private sealed class Collection() : EmbeddedFontCollection(CollectionKey,
        new Uri("avares://Workbench.Extensions.Resources/Assets"));
}
```

在同一项目创建 `DraftMark.cs`，用 24 × 24 的视框定义一个文档图标。AtomUI `Icon` 从当前主题取得画刷，再把路径缩放到视图指定的大小。窗口在标题旁使用这个图标，标题文本提供可访问名称所需的信息。

```csharp
using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Media;

namespace Workbench.Extensions.Resources;

/// <summary>A 24-unit document glyph for the draft header.</summary>
public sealed class DraftMark : Icon
{
    private static readonly DrawingInstruction[] Shapes =
    [
        new PathDrawingInstruction
        {
            Data = StreamGeometry.Parse("M5,2 H14 L20,8 V22 H5 Z M7,4 V20 H18 V9 H13 V4 Z M15,5 V7 H17 Z"),
            FillBrush = IconBrushType.Fill
        }
    ];

    public DraftMark()
    {
        IconTheme = IconThemeType.Filled;
        ViewBox = new Rect(0, 0, 24, 24);
    }

    public override Icon CreateInstance() => new DraftMark();

    protected override IList<DrawingInstruction> DrawingInstructions => Shapes;
}
```

### 封装翻译

在 `Workbench.Extensions.Resources/WorkbenchResourcesExtensions.cs` 声明 Catalog 和注册入口。`DraftTitle`、`Save` 分别供窗口标题区和保存按钮使用。

```csharp
using AtomUI;
using AtomUI.Generated.WorkbenchExtensionsResources;
using AtomUI.Localization;

namespace Workbench.Extensions.Resources;

[LanguageCatalog]
public enum WorkbenchLangResourceKind
{
    DraftTitle,
    Save
}

public static class WorkbenchResourcesExtensions
{
    /// <summary>Registers the workbench source-language catalog.</summary>
    public static IAtomUIBuilder UseWorkbenchResources(this IAtomUIBuilder builder)
    {
        GeneratedLanguageModuleRegistration.Register(builder.Localization);
        return builder;
    }
}
```

在该项目的 `Localization/Workbench/en-US.xlf` 写英文源文案。`file` 的 `id` 是 Catalog 枚举的完整 CLR 名，`unit` 的 `id` 对应枚举成员。

```xml
<?xml version="1.0" encoding="utf-8"?>
<xliff version="2.1" srcLang="en-US" xmlns="urn:oasis:names:tc:xliff:document:2.0">
  <file id="Workbench.Extensions.Resources.WorkbenchLangResourceKind">
    <unit id="DraftTitle">
      <segment>
        <source>Order draft</source>
      </segment>
    </unit>
    <unit id="Save">
      <segment>
        <source>Save</source>
      </segment>
    </unit>
  </file>
</xliff>
```

创建 `Workbench.Extensions.Resources.I18n.ZhCN/Workbench.Extensions.Resources.I18n.ZhCN.csproj`。项目引用让构建工具取得英文源契约，静态翻译包交付 XLIFF、语言包清单和 NuGet 导入所需的构建资产。

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <Description>Static Simplified Chinese translations for the workbench.</Description>
        <IncludeBuildOutput>false</IncludeBuildOutput>
        <SuppressDependenciesWhenPacking>true</SuppressDependenciesWhenPacking>
        <AtomUIBuildLanguagePackage>true</AtomUIBuildLanguagePackage>
        <AtomUILanguageTag>zh-CN</AtomUILanguageTag>
        <AtomUILanguageModuleId>Workbench.Extensions.Resources</AtomUILanguageModuleId>
    </PropertyGroup>
    <ItemGroup>
        <ProjectReference Include="../Workbench.Extensions.Resources/Workbench.Extensions.Resources.csproj" />
        <PackageReference Include="AtomUI.Generator" Version="6.3.3" PrivateAssets="all" />
    </ItemGroup>
</Project>
```

在翻译项目的 `Localization/Workbench/zh-CN.xlf` 写译文。保持 Catalog ID、资源键和 `source` 内容一致，用 `target state="final"` 提供核定译文。

```xml
<?xml version="1.0" encoding="utf-8"?>
<xliff version="2.1" srcLang="en-US" trgLang="zh-CN" xmlns="urn:oasis:names:tc:xliff:document:2.0">
  <file id="Workbench.Extensions.Resources.WorkbenchLangResourceKind">
    <unit id="DraftTitle">
      <segment>
        <source>Order draft</source>
        <target state="final">订单草稿</target>
      </segment>
    </unit>
    <unit id="Save">
      <segment>
        <source>Save</source>
        <target state="final">保存</target>
      </segment>
    </unit>
  </file>
</xliff>
```

### 在独立应用中验证

使用 .NET 10 SDK。在第 33 章的 `examples/CustomControlPackage/` 中先打包控件与 Ant Design 取值，再进入第 34 章示例目录完成其余打包。两章共用 `artifacts/packages/` 本地源和包版本。

```sh
mkdir -p artifacts/packages
dotnet pack Workbench.Extensions.Controls -c Release -o artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.AntDesign -c Release -o artifacts/packages
cd DesignLanguageAndResources
dotnet pack Workbench.Extensions.DesignLanguages.Harbor -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.Harbor -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Resources -c Release -o ../artifacts/packages
dotnet pack Workbench.Extensions.Resources.I18n.ZhCN -c Release -o ../artifacts/packages
```

创建 `Workbench.LanguageConsumer/Workbench.LanguageConsumer.csproj`。它通过 NuGet 安装 Harbor 取值包与两个资源包，并从第 33 章链接同一个保存命令源文件。使用随章工程时，可直接执行下面的运行命令。

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <OutputType>WinExe</OutputType>
        <IsPackable>false</IsPackable>
        <AvaloniaUseCompiledBindingsByDefault>true</AvaloniaUseCompiledBindingsByDefault>
    </PropertyGroup>
    <ItemGroup>
        <Compile Include="../../Workbench.Consumer/DraftViewModel.cs" Link="DraftViewModel.cs" />
        <PackageReference Include="Avalonia.Desktop" Version="12.2.1" />
        <PackageReference Include="AtomUI.Generator" Version="6.3.3" PrivateAssets="all" />
        <PackageReference Include="Workbench.Extensions.Controls.Themes.Harbor" Version="1.0.0" />
        <PackageReference Include="Workbench.Extensions.Resources" Version="1.0.0" />
        <PackageReference Include="Workbench.Extensions.Resources.I18n.ZhCN" Version="1.0.0" />
    </ItemGroup>
</Project>
```

在 `Workbench.LanguageConsumer/App.cs` 接入控件、设计语言、源 Catalog 和支持的应用语言。`HarborDefault` 选择 Harbor 的默认外观，`CedarCompact` 在同一个语言上采用 Cedar 和紧凑密度。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Workbench.Extensions.Controls;
using Workbench.Extensions.Controls.Themes.Harbor;
using Workbench.Extensions.DesignLanguages.Harbor;
using Workbench.Extensions.Resources;

namespace Workbench.LanguageConsumer;

public sealed partial class App : Application
{
    public static ThemeSelection BaseTheme { get; } =
        ThemeSelection.Of<AntDesignLanguage>().WithoutTheme().WithAppearance(ThemeAppearance.Light);

    public static ThemeSelection HarborDefault { get; } =
        ThemeSelection.Of<HarborLanguage>().WithoutTheme().WithAppearance(ThemeAppearance.Light);

    public static ThemeSelection CedarCompact { get; } =
        HarborDefault.WithTheme(HarborWorkbenchExtensions.CedarTheme).WithDensity(DesignDensity.Compact);

    public static void ConfigureAtomUI(IAtomUIBuilder builder)
    {
        builder.UseDesktopControls();
        builder.UseWorkbenchControls();
        builder.UseAntDesign();
        builder.UseHarbor(static language => language.AddHarborWorkbench());
        builder.WithInitialTheme(BaseTheme);
        builder.UseWorkbenchResources();
        builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN]);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
```

新建 `Workbench.LanguageConsumer/Program.cs`。在桌面启动前注册字体集合。

```csharp
using AtomUI;
using Avalonia;
using Workbench.Extensions.Resources;

namespace Workbench.LanguageConsumer;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args) =>
        AppBuilder.Configure<App>()
                  .UseAtomUIPlatformDetect()
                  .WithAtomUIDefaultOptions()
                  .WithWorkbenchFont()
                  .UseAtomUI(App.ConfigureAtomUI)
                  .StartWithClassicDesktopLifetime(args);
}
```

新建 `Workbench.LanguageConsumer/MainWindow.axaml`。序号 `ORD-1001` 用自定义字体族显示。生成的 `WorkbenchLangResource` 让标题和 `SaveText` 随应用语言提交更新。

```xml
<atom:Window xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:atom="https://atomui.net"
             xmlns:ext="using:Workbench.Extensions.Controls"
             xmlns:res="using:Workbench.Extensions.Resources"
             xmlns:vm="using:Workbench.Consumer"
             x:Class="Workbench.LanguageConsumer.MainWindow"
             x:DataType="vm:DraftViewModel"
             Title="Workbench · Theme and resources"
             Width="620" Height="310">
    <StackPanel Margin="24" Spacing="16">
        <StackPanel Orientation="Horizontal" Spacing="12">
            <res:DraftMark x:Name="HeaderIcon" Width="24" Height="24"
                           AutomationProperties.AccessibilityView="Raw" />
            <TextBlock x:Name="DraftTitle" FontSize="22" VerticalAlignment="Center"
                       Text="{res:WorkbenchLangResource DraftTitle}" />
        </StackPanel>
        <TextBlock x:Name="OrderNumber" FontFamily="fonts:WorkbenchInter#Inter" Text="ORD-1001" />
        <StackPanel Orientation="Horizontal" Spacing="8">
            <atom:Button Content="Ant Design" Click="OnAntDesign" />
            <atom:Button Content="Harbor" Click="OnHarbor" />
            <atom:Button Content="Cedar · Compact" Click="OnCedar" />
            <atom:Button Content="English" Click="OnEnglish" />
            <atom:Button Content="简体中文" Click="OnChinese" />
        </StackPanel>

        <ext:DraftSaveBar x:Name="SaveBar" Caption="ORD-1001"
                          SaveText="{res:WorkbenchLangResource Save}"
                          Command="{Binding SaveCommand}" />
        <TextBlock x:Name="SaveStatus" Text="{Binding SaveCount, StringFormat='Count: {0}'}" />
        <TextBlock x:Name="ThemeStatus" Text="Ant Design" TextWrapping="Wrap" />
    </StackPanel>
</atom:Window>
```

新建 `Workbench.LanguageConsumer/MainWindow.axaml.cs`。按钮处理程序调用 `ApplyAsync()` 切换外观，调用 `ChangeLanguage()` 切换文案。这些入口共用一个窗口和保存命令。

```csharp
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Interactivity;
using Workbench.Consumer;

namespace Workbench.LanguageConsumer;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new DraftViewModel();
    }

    private async void OnAntDesign(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.BaseTheme);

    private async void OnHarbor(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.HarborDefault);

    private async void OnCedar(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.CedarCompact);

    private void OnEnglish(object? sender, RoutedEventArgs e) =>
        Application.Current!.GetLanguageManager()!.ChangeLanguage(LanguageTags.EnUS);

    private void OnChinese(object? sender, RoutedEventArgs e) =>
        Application.Current!.GetLanguageManager()!.ChangeLanguage(LanguageTags.ZhCN);

    private async Task SelectThemeAsync(ThemeSelection selection)
    {
        var result = await Application.Current!.GetThemeManager()!.ApplyAsync(selection);
        if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
        {
            ThemeStatus.Text = result.State?.ThemeId;
        }
        else if (result.Status == ThemeTransitionStatus.Failed)
        {
            ThemeStatus.Text = result.Exception?.Message ?? "Theme change failed.";
        }
    }
}
```

在 `DesignLanguageAndResources/` 执行 `dotnet run --project Workbench.LanguageConsumer -c Release`，在同一个窗口按顺序核对下表。初始语言为英文，计数从 0 开始。

| 操作 | 应观察到的结果 |
| --- | --- |
| 启动并查看 `ORD-1001` | 界面显示文档图标和 Inter 字体的订单号，保存栏处于 Ant Design 亮色，说明与按钮间距为 12 DIP。 |
| 点击「Harbor」 | 应用 Harbor 的默认外观，主色为 `#3156C8`，间距变为 20 DIP。 |
| 点击「Cedar · Compact」 | 仍使用 Harbor，主色变为 `#0F766E`，间距变为 14 DIP。 |
| 点击「简体中文」，然后点击「保存」一次 | 标题变为「订单草稿」，按钮变为「保存」，`Count: 0` 变为 `Count: 1`。 |
| 切回「English」和「Ant Design」 | 英文标题和 12 DIP 间距恢复，计数仍是 1。 |

保留工程的 `Workbench.LanguageConsumer.Tests` 使用同一个窗口与注册，在 Headless/Skia 下检查以上切换。测试从窗口指定的字体取得真实字面并检查 `O` 的字形，通过指针点击保存按钮，还核对 Token 值和本地化文本。在 `DesignLanguageAndResources/` 执行以下命令，预期发现并通过 1 项。

```sh
dotnet test Workbench.LanguageConsumer.Tests -c Release --logger 'console;verbosity=normal'
```

> [!TIP]
> 如果主题能切换而中文仍显示英文，先查消费工程是否引用 `Workbench.Extensions.Resources.I18n.ZhCN`，再核对包清单的模块 ID 和 `UseLanguages()` 中的标签。字体看起来相近时，用上述测试核对实际字面，避免把系统回退字体当成包内字体。
