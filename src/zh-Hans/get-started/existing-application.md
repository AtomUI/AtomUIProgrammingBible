---
title: 接入已有项目
---

已有 Avalonia 应用时，可以从一张正常工作的页面开始接入。沿用第 2 章的 `ORD-1001`「办公耗材」，本章比较同一张「发货核对单」的接入前后。保留 Fluent 主题和保存备注的视图模型，在接入版使用 AtomUI 窗口、按钮和 DataGrid。

完整示例位于 `samples/ExistingApplication/`，使用 `net10.0`、Avalonia `12.2.2` 与 AtomUI `6.4.0-preview.1`。`Before` 是原应用，`Integrated` 是本章完成态。两版分别启动后都能使用相同的备注流程。对照两个工程时，先在原应用改一条备注，再在接入版重做一次。若备注只在其中一个窗口变化，先检查两边是否仍使用同一份视图模型实现。[完整示例工程](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/ExistingApplication)

## 3.1 项目配置

先运行原项目，确认窗口标题、原有控件和业务操作都正常。检查项目 `TargetFramework` 和实际解析的 Avalonia 依赖。使用集中包管理时，还要核对 `Directory.Packages.props`。在示例目录运行以下命令，先看一遍原来的三条核对明细和备注操作。[原项目入口](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Before/Program.cs)

```sh
dotnet list Before package --include-transitive
dotnet run --project Before -c Release
```

应用先引入与其 Avalonia 版本配套的 AtomUI 桌面 Ant Design 取值包。该取值包会传递带入桌面控件和设计语言。本例显式引用同版 `AtomUI.Generator`，由它为 `partial App` 生成启动挂接。`PrivateAssets="all"` 把生成器限制在当前工程的构建中。完整示例还包含 3.4 用到的 DataGrid 取值包。[接入版项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Integrated/ShippingChecklist.Integrated.csproj)

```xml
<PackageReference Include="AtomUI.Desktop.Controls.Themes.AntDesign" Version="6.4.0-preview.1" />
<PackageReference Include="AtomUI.Generator" Version="6.4.0-preview.1" PrivateAssets="all" />
```

在原 `AppBuilder` 链上接入 AtomUI。配置同时启用控件包与设计语言，示例固定亮色，便于和原 Fluent 窗口对照。`App.Initialize()` 继续加载同一份 `App.axaml`，由原桌面生命周期代码创建主窗口。[接入版程序入口](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Integrated/Program.cs) · [共用 App 类](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Shared/App.cs) · [原有主题与应用资源](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Shared/App.axaml)

```csharp
.UseAtomUI(builder =>
{
    builder.UseDesktopControls();
    builder.UseDesktopDataGrid();
    builder.UseAntDesign(ant => ant.AddDesktopControls().AddDesktopDataGrid());
    builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>()
                                           .WithAppearance(ThemeAppearance.Light));
})
```

> [!IMPORTANT]
> 保留现有 `App.axaml` 的 `FluentTheme` 和应用资源，让它们继续服务原有 Avalonia 控件。AtomUI 的启动配置为新控件提供设计语言及取值。若项目自定义过基础类型的主题，接入后要用实际窗口检查同名资源键的优先级。 [主题集成指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/theming/framework-theme-integration.md)

## 3.2 控件混用

接入版的根元素是 `<atom:Window>`，代码隐藏基类是 `AtomUI.Desktop.Controls.Window`，两处声明要配对。窗口标题仍为「发货核对单」。在原备注区域保留 Avalonia 的 `TextBox` 和「清空备注」，把「保存备注」换为 `atom:Button`，主按钮用 `ButtonType="Primary"`。[接入版窗口 AXAML](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Integrated/MainWindow.axaml) · [接入版窗口代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Integrated/MainWindow.axaml.cs)

```xml
<Button x:Name="ClearButton" Content="清空备注" Command="{Binding ClearCommand}" />
<atom:Button x:Name="SaveButton" Content="保存备注" ButtonType="Primary"
             Command="{Binding SaveCommand}" />
```

运行接入版。看到 AtomUI 标题栏、三条表格明细和蓝色保存按钮时，可以再对照 Fluent 的输入框与清空按钮。订单号和底部保存状态仍使用应用自有的 `Shipping.SecondaryText` 画刷。

```sh
dotnet run --project Integrated -c Release
```

![发货核对单的 AtomUI 窗口内显示三条核对明细和蓝色保存按钮，同时保留 Fluent 输入框及清空按钮](./images/mixed-controls.webp)

*接入版在 macOS 上的实运行画面。保存备注后，底部显示已保存一次。*

## 3.3 复用视图模型

两个窗口都把 `ShippingChecklistViewModel` 作为 `DataContext`。输入框用双向绑定更新 `DraftNote`，`SaveCommand` 根据修剪前的输入是否为空白决定能否执行。`DraftNote` 改变时通知 Avalonia 更新绑定，同时发出 `CanExecuteChanged`，两个框架的保存按钮便能走相同命令。[完整视图模型与命令](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Shared/ShippingChecklistViewModel.cs)

```csharp
_draftNote = value;
PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DraftNote)));
_saveCommand.NotifyCanExecuteChanged();
```

对照两版完成同一组操作。备注和保存次数保存在本次运行的视图模型里。

| 操作 | 两版都应看到的结果 |
| --- | --- |
| 点击「清空备注」 | 输入框变空，「保存备注」禁用。 |
| 输入「包装完整，等待揽收」 | 「保存备注」恢复可用。 |
| 聚焦「保存备注」并按一次空格 | 底部显示「已保存 1 次 · 包装完整，等待揽收」。 |
| 再次点击「清空备注」 | 草稿变空，已保存的文字和次数继续显示。 |

## 3.4 启用可选包

按页面实际需要引入可选包。取值包、控件启用入口和设计语言下的取值登记要配套。图中的核对明细使用了 DataGrid。

| 控件 | Ant Design 取值包 | 控件加取值的显式入口 |
| --- | --- | --- |
| `DataGrid` | `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `UseDesktopDataGrid()`、`AddDesktopDataGrid()` |
| `ColorPicker` | `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `UseDesktopColorPicker()`、`AddDesktopColorPicker()` |

将普通列表替换为 DataGrid 时，在视图层用 `DataGridLocalSource` 适配已有集合。DataGrid 的 `ItemsSource` 要求 `IDataGridSource`，直接绑定原 `IReadOnlyList<ChecklistItem>` 时只能看到表头。本例的列与字段描述符共用 `FieldId`，每项通过稳定 `Id` 生成行键，适配后的数据源随窗口关闭释放。[完整表格接入代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ExistingApplication/Integrated/MainWindow.axaml.cs)

```csharp
_checklistSource = DataGridLocalSource.Create(viewModel.Items, RowDescriptor);
ChecklistGrid.ItemsSource = _checklistSource;
```

打开接入版后，核对「收件信息」「货品数量」「运单」三行的内容和各自状态，再重复 3.3 的保存流程。后续需要复杂的查询、分页和状态恢复时，可以沿[订单查询](../order-workbench/order-query.md)扩展数据源。
