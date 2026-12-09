---
title: 自定义控件包
---

本章用订单工作台的草稿保存场景演示如何编写 `DraftSaveBar`，让不同页面复用同一套按钮行为与外观。从公开属性、事件和模板开始，给控件补上 Ant Design 取值，再将两个包安装到独立应用中。最后，在 Headless 窗口里点击一次「保存」，验证计数从 0 变为 1。

示例使用 `net10.0`、AtomUI `6.3.3`、Avalonia `12.2.1`。示例包版本是 `1.0.0`，只提供 Ant Design 取值。在手册仓库的 `samples/DraftSaveWorkbench/` 运行。下面的代码重点展示契约、注册和消费路径，项目配置和完整实现均可从对应文件链接查看。以下命令从示例根目录执行。[获取完整示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage)

| 项目 | 职责 |
| --- | --- |
| `Workbench.Extensions.Controls` | 定义 `DraftSaveBar`、Token、默认模板和启用入口。 |
| `Workbench.Extensions.Controls.Themes.AntDesign` | 引用控件包，提供 Ant Design 下的 Token 取值和登记入口。 |
| `Workbench.Consumer` | 通过本地 NuGet 安装并启用包，在 AtomUI `Window` 中显示控件。 |
| `Workbench.Consumer.Tests` | 引用消费应用，使用同一个窗口和注册配置运行 Headless 测试。 |

![控件包提供 DraftSaveBar 和默认模板，Ant Design 取值包引用控件包，消费应用分别启用控件和登记取值](./images/control-package-consumer.webp)

*包依赖与注册关系示意图。应用通过同一套注册配置运行桌面窗口和 Headless 测试。*

## 33.1 公共契约

保存栏呈现一条草稿说明和一个主要按钮。本例用订单号 `ORD-1001` 和名称「办公耗材」作说明。窗口把自己的保存命令绑定到控件，控件在模板中把它传给 AtomUI `Button`。什么时候写入数据、怎样处理失败，都由应用的命令决定。

| 契约 | 默认值或触发条件 | 消费方式 |
| --- | --- | --- |
| `Caption` | `订单草稿` | 用文本或绑定提供当前草稿的说明。 |
| `SaveText` | `保存` | 修改按钮的可见文字。 |
| `Command` | `null` | 提供 `ICommand`。有命令时，由按钮根据 `CanExecute` 决定是否可执行。 |
| `SaveRequested` | 模板中的保存按钮触发 `Click` | 观察本次激活。把实际保存放在 `Command` 中即可。 |
| `PART_SaveButton` | 默认模板提供一个 AtomUI `Button` | 控件用它挂接事件。自定义模板要保留同名按钮，把 `SaveText` 和 `Command` 传给该按钮。 |

创建 `Workbench.Extensions.Controls/Workbench.Extensions.Controls.csproj`。`PackageId` 与项目生成的程序集名一致。`AtomUI.Generator` 负责为当前库生成注册代码、Token 资源扩展和专用样式类型，`PrivateAssets="all"` 将该构建依赖留在当前项目。打包前在示例根目录准备一个 `README.md`，写明包的用途及运行步骤。 [完整 Workbench.Extensions.Controls.csproj](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/Workbench.Extensions.Controls.csproj)

新建 `Workbench.Extensions.Controls/DraftSaveBar/DraftSaveBar.cs`。`OnApplyTemplate` 在查找新按钮前先解除旧事件订阅，以便重新套用模板时只转发当前按钮的操作。

```csharp
/// <summary>Occurs when the template's save button is activated.</summary>
public event EventHandler? SaveRequested;

private Button? _saveButton;

protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
{
    if (_saveButton is not null)
    {
        _saveButton.Click -= OnSaveButtonClick;
    }

    base.OnApplyTemplate(e);
    _saveButton = e.NameScope.Find<Button>("PART_SaveButton");
    if (_saveButton is not null)
    {
        _saveButton.Click += OnSaveButtonClick;
    }
}

private void OnSaveButtonClick(object? sender, RoutedEventArgs e) =>
    SaveRequested?.Invoke(this, EventArgs.Empty);
```

[完整 DraftSaveBar.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/DraftSaveBar/DraftSaveBar.cs)

> [!NOTE]
> `SaveRequested` 反映的是按钮激活。应用需要通知保存成功时，在 `SaveCommand` 完成写入后更新状态。

## 33.2 令牌与部件

`ActionSpacing` 表示草稿说明与按钮之间的水平距离，单位是 DIP。它可以在不同设计语言下有不同默认值，因此在控件包声明其语义，在取值包给出数值规则。

新建 `Workbench.Extensions.Controls/DraftSaveBar/DraftSaveBarToken.cs`。用 `public partial` 属性声明令牌，由生成器提供实现。

```csharp
/// <summary>Design tokens of <see cref="DraftSaveBar"/>.</summary>
[ControlDesignToken]
public sealed partial class DraftSaveBarToken : AbstractControlDesignToken
{
    /// <summary>Horizontal space, in DIPs, between the draft caption and its action.</summary>
    public partial double ActionSpacing { get; set; }
}
```

[完整 DraftSaveBarToken.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/DraftSaveBar/DraftSaveBarToken.cs)

同目录新建 `DraftSaveBar.SemanticParts.cs`，声明稳定的 `action` 部件。它在默认模板中恰好出现一次，类型是 AtomUI `Button`。`Since` 对应这个示例包引入该部件的版本。应用通过生成的 `DraftSaveBarActionStyle` 设置部件属性。

```csharp
// A single action button is present in each supported template.
[SemanticPart(
    "action",
    SelectorClass = "semantic-action",
    ContractType = typeof(Button),
    Cardinality = SemanticPartCardinality.Single,
    Since = "1.0.0")]
public sealed partial class DraftSaveBar
{
}
```

[完整 DraftSaveBar.SemanticParts.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/DraftSaveBar/DraftSaveBar.SemanticParts.cs)

新建 `Workbench.Extensions.Controls/DraftSaveBar/Themes/DraftSaveBarTheme.axaml`，用控件类型作为主题资源键。模板绑定标题、按钮文案和命令，并用 `DraftSaveBarTokenResource` 读取 `ActionSpacing`。`PART_SaveButton` 用于控件查找按钮，`semantic-action` 用于专用 Style 选中按钮。同一个节点兑现这两项契约。

```xml
<StackPanel Orientation="Horizontal"
            Spacing="{tokens:DraftSaveBarTokenResource ActionSpacing}">
    <TextBlock Text="{TemplateBinding Caption}" VerticalAlignment="Center" />
    <atom:Button Name="PART_SaveButton"
                 Classes.semantic-action="True"
                 ButtonType="Primary"
                 Content="{TemplateBinding SaveText}"
                 Command="{TemplateBinding Command}" />
</StackPanel>
```

[完整 DraftSaveBarTheme.axaml](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/DraftSaveBar/Themes/DraftSaveBarTheme.axaml)

## 33.3 取值与注册

把取值放进 `Workbench.Extensions.Controls.Themes.AntDesign` 项目。该项目引用控件工程和 AtomUI 的桌面 Ant Design 取值包。后者同时带入 Ant Design 语言。打包时，项目引用成为对同版控件包的 NuGet 依赖。 [完整 Workbench.Extensions.Controls.Themes.AntDesign.csproj](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls.Themes.AntDesign/Workbench.Extensions.Controls.Themes.AntDesign.csproj)

新建 `Workbench.Extensions.Controls.Themes.AntDesign/DraftSaveBarTokenRule.cs`。`ControlTokenRule` 给 `ActionSpacing` 赋值，组合两档 Ant Design 全局间距。在本例的亮色主题中是 8 DIP 加 4 DIP。控件模板会读取计算得到的 12 DIP。

```csharp
public void Apply(in TokenEvaluationContext<AntDesignToken> context,
                  ControlTokenTarget<DraftSaveBarToken> target)
{
    target.Own.ActionSpacing = target.Global.UniformlyPaddingXS + target.Global.UniformlyPaddingXXS;
}
```

[完整 DraftSaveBarTokenRule.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls.Themes.AntDesign/DraftSaveBarTokenRule.cs)

为两个包分别提供扩展方法。先在 `Workbench.Extensions.Controls/WorkbenchControlsExtensions.cs` 用生成的 `PackageMetadata.Definition` 暴露控件包启用入口。编译后，应用可以通过这条静态入口注册控件及其主题。

```csharp
/// <summary>Enables the Workbench control package.</summary>
public static IAtomUIBuilder UseWorkbenchControls(this IAtomUIBuilder builder) =>
    AtomUI.Generated.WorkbenchExtensionsControls.PackageMetadata.Definition.Register(builder);
```

[完整 WorkbenchControlsExtensions.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls/WorkbenchControlsExtensions.cs)

再在 `Workbench.Extensions.Controls.Themes.AntDesign/AntDesignWorkbenchExtensions.cs` 暴露取值登记入口。这一步把生成的规则注册到当前 `AntDesignLanguage` 的主题构建器。

```csharp
public static DesignLanguageBuilder<AntDesignLanguage> AddWorkbenchControls(
    this DesignLanguageBuilder<AntDesignLanguage> language)
{
    GeneratedControlTokenRuleRegistration.Register(language.Theme);
    return language;
}
```

[完整 AntDesignWorkbenchExtensions.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Extensions.Controls.Themes.AntDesign/AntDesignWorkbenchExtensions.cs)

> [!IMPORTANT]
> 应用启动时要同时调用 `UseWorkbenchControls()` 和 Ant Design 配置中的 `AddWorkbenchControls()`。前者启用控件，后者让框架为 `ActionSpacing` 找到取值。使用 `DraftSaveBar` 的应用还要启用 AtomUI 桌面控件及其 Ant Design 取值，模板里的保存按钮来自这个包。

## 33.4 验证控件包

### 打包并安装到独立应用

在示例根目录新建 `NuGet.Config`。源映射使 `Workbench.Extensions.*` 从本地 `artifacts/packages` 获取，其余依赖走 NuGet.org。`.packages` 将示例缓存放在工程自己的目录内，便于识别本次安装的包。 [完整 NuGet.Config](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/NuGet.Config)

用 .NET 10 SDK 生成两个包。本章用 SDK `10.0.403` 验证。

```sh
mkdir -p artifacts/packages
dotnet pack Workbench.Extensions.Controls -c Release -o artifacts/packages
dotnet pack Workbench.Extensions.Controls.Themes.AntDesign -c Release -o artifacts/packages
```

看到 `Workbench.Extensions.Controls.1.0.0.nupkg` 和 `Workbench.Extensions.Controls.Themes.AntDesign.1.0.0.nupkg` 后，创建 `Workbench.Consumer/Workbench.Consumer.csproj`。应用只需引用取值包，NuGet 会传递安装控件包。这样可以直接验证打包后交给使用者的制品。 [完整 Workbench.Consumer.csproj](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/Workbench.Consumer.csproj)

在 `Workbench.Consumer/App.cs` 登记两个包并显式选择亮色主题。桌面应用有经典桌面生命周期时，由 `App` 创建主窗口。测试通过同一个 `ConfigureAtomUI` 静态方法复用注册。

```csharp
public static void ConfigureAtomUI(IAtomUIBuilder builder)
{
    builder.UseDesktopControls();
    builder.UseWorkbenchControls();
    builder.UseAntDesign(language => language.AddDesktopControls().AddWorkbenchControls());
    builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
}
```

[完整 App.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/App.cs)

新建 `Workbench.Consumer/Program.cs` 启动桌面应用。 [完整 Program.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/Program.cs)

新建 `Workbench.Consumer/DraftViewModel.cs`。示例命令每执行一次增加一次计数，并通知窗口刷新。这是按钮示例采用的保存计数约定，方便直接观察一次用户操作对应几次命令执行。 [完整 DraftViewModel.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/DraftViewModel.cs)

新建 `Workbench.Consumer/MainWindow.axaml`。`workbench-save` 限定专用样式的作用范围。`DraftSaveBarActionStyle` 生成在控件包的 `AtomUI.Theme.Styling` 命名空间，给 `Setter` 写上 `x:SetterTargetType` 后就能编译期解析 `MinWidth`。`Command` 仍由控件绑定到模板按钮。

```xml
<atom:Window.Styles>
    <Style Selector="ext|DraftSaveBar.workbench-save">
        <parts:DraftSaveBarActionStyle x:SetterTargetType="atom:Button">
            <Setter Property="MinWidth" Value="112" />
        </parts:DraftSaveBarActionStyle>
    </Style>
</atom:Window.Styles>
```

[完整 MainWindow.axaml](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/MainWindow.axaml)

新建 `Workbench.Consumer/MainWindow.axaml.cs`，设置窗口的视图模型。 [完整 MainWindow.axaml.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer/MainWindow.axaml.cs)

运行桌面应用。窗口打开后显示「ORD-1001 · 办公耗材」和「保存次数：0」。点击一次「保存」，按钮旁的订单仍是同一笔，下方计数变为「保存次数：1」。

```sh
dotnet run --project Workbench.Consumer -c Release
```

### 运行 Headless 回归测试

创建 `Workbench.Consumer.Tests/Workbench.Consumer.Tests.csproj`。这里使用 VSTest，配对 `Avalonia.Headless.XUnit 12.2.1`、`xunit.v3 3.2.2` 和 Visual Studio 适配器 `3.1.5`。`Avalonia.Headless.XUnit` 同时带入对应版本的 `Avalonia.Headless`。 [完整 Workbench.Consumer.Tests.csproj](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer.Tests/Workbench.Consumer.Tests.csproj)

新建 `Workbench.Consumer.Tests/TestApplication.cs`。程序集特性登记应用构建器和按用例隔离的方式。`UseHeadless` 提供无桌面的窗口与输入后端，`UseAtomUI` 仍注册两个示例包和 Ant Design。 [完整 TestApplication.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer.Tests/TestApplication.cs)

新建 `Workbench.Consumer.Tests/DraftSaveBarTests.cs`。窗口执行完布局后，测试先找到模板生成的实际按钮，核对专用样式把最小宽度设为 112 DIP、取值规则把间距设为 12 DIP。随后把按钮中心换算到窗口坐标，用一次按下和松开模拟点击，最后同时核对计数、文字和事件次数。

```csharp
Assert.Equal(0, draft.SaveCount);
Assert.Equal("保存次数：0", status.Text);

Assert.True(button.Bounds.Width > 0 && button.Bounds.Height > 0);
var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window);
var point = Assert.IsType<Point>(center);
window.MouseDown(point, MouseButton.Left);
window.MouseUp(point, MouseButton.Left);

Assert.Equal(1, draft.SaveCount);
Assert.Equal(1, requests);
Assert.Equal("保存次数：1", status.Text);
```

[完整 DraftSaveBarTests.cs](https://github.com/AtomUI/AtomUIProgrammingBible/blob/1047648ab9a1c58a005f3b0fab1f6ada9ef04faf/examples/CustomControlPackage/Workbench.Consumer.Tests/DraftSaveBarTests.cs)

从示例根目录执行下面的命令。VSTest 应发现 `One_pointer_click_saves_once`，报告 `Total tests: 1` 和 `Passed: 1`。应用代码改动导致一次点击触发多次保存时，测试会在计数或事件断言处失败。

```sh
dotnet test Workbench.Consumer.Tests -c Release --logger 'console;verbosity=normal'
```

| 遇到的现象 | 先检查什么 |
| --- | --- |
| 还原时找不到示例包 | 从示例根目录执行两条 `dotnet pack`，确认本地源中存在两个同版 `.nupkg`。 |
| 启动报告缺少取值或 Schema 不匹配 | 核对 `AddWorkbenchControls()`，以及取值包和控件包是否基于同一版本的 Token 声明打包。 |
| 保存有效，但 `MinWidth` 没有应用 | 检查外层 Style 的 owner 类、模板上的 `semantic-action` 标记，以及 `x:SetterTargetType` 指向的实际按钮类型。 |

> [!TIP]
> 重打包时给两个包换成同一个新版本，并同步更新消费项目里的取值包版本。NuGet 会按新包标识还原，方便核对本次改动。
