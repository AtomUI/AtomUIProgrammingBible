---
title: 变更索引
---

用页面查找输入旧类型或属性名。一个名称对应多个版本时，只读高于当前版本、且不高于目标版本的条目。查今天应使用的控件，见[附录 B](../appendices/control-index.md)。

## 从 6.3.5 迁到预览版

在 [6.4.0-preview.1](./releases/6-4-0-preview-1.md) 的迁移表中按 `IsAllowClear`、`BatchCompleted`、`RangeStartSelectedDate`、`AutoGenerateColumns`、`ShouldUseOverlayPopup` 或 `SharedTokenKind` 查替代写法。下方索引保留各稳定版引入的变化。

## 常见迁移

| 查找项 | 迁移动作 |
| --- | --- |
| 表格用集合索引记录选择 | [6.1.8](./releases/6-1-8.md) 改用数据源与稳定键，再核对 [6.2.11](./releases/6-2-11.md) 的写入字段和 [6.2.12](./releases/6-2-12.md) 的选择触发方式。 |
| 旧主题注册 | [6.2.6](./releases/6-2-6.md) 调整入口，[6.2.7](./releases/6-2-7.md) 调整执行时机，[6.3.0](./releases/6-3-0.md) 分开登记控件与设计语言。 |
| `SearchButtonClick` | [6.1.4](./releases/6-1-4.md) 改用 `SearchRequested`，再核对 [6.2.0](./releases/6-2-0.md) 枚举名。 |
| 首次打开成功，裁剪后主题丢失 | 先查 [6.2.2](./releases/6-2-2.md) 的生成登记，再查 [6.2.4](./releases/6-2-4.md) 的目标框架和[裁剪诊断](../appendices/troubleshooting.md)。 |

## 名称与版本

| 类型、成员或主题 | 相关版本（升序） |
| --- | --- |
| `AbstractForm` | [6.3.5](./releases/6-3-5.md) |
| `AbstractMotion` | [6.2.10](./releases/6-2-10.md) |
| `AbstractRate` | [6.2.15](./releases/6-2-15.md) |
| `AbstractSkeleton` | [6.2.14](./releases/6-2-14.md) |
| `AbstractTextInput` | [6.1.6](./releases/6-1-6.md) |
| `AlibabaPuHuiTi` | [6.2.9](./releases/6-2-9.md) |
| `Animations` | [6.2.10](./releases/6-2-10.md) |
| `AotTrimRegistration` | [6.2.2](./releases/6-2-2.md) |
| `AppBuilder` | [6.2.6](./releases/6-2-6.md) · [6.2.7](./releases/6-2-7.md) |
| `Application.UseAtomUI` | [6.2.6](./releases/6-2-6.md) |
| `Avalonia` | [6.2.13](./releases/6-2-13.md) · [6.2.14](./releases/6-2-14.md) · [6.3.3](./releases/6-3-3.md) |
| `Avatar` | [6.1.6](./releases/6-1-6.md) |
| `Browser` | [6.0.2](./releases/6-0-2.md) · [6.1.7](./releases/6-1-7.md) · [6.2.2](./releases/6-2-2.md) · [6.3.5](./releases/6-3-5.md) |
| `Button` | [6.0.6](./releases/6-0-6.md) · [6.1.7](./releases/6-1-7.md) |
| `Calendar` | [6.2.3](./releases/6-2-3.md) |
| `CalendarCellType` | [6.2.3](./releases/6-2-3.md) |
| `CalendarView` | [6.2.3](./releases/6-2-3.md) |
| `Carousel` | [6.2.15](./releases/6-2-15.md) |
| `Closed` | [6.2.12](./releases/6-2-12.md) |
| `CloseMotion` | [6.2.12](./releases/6-2-12.md) |
| `Col.Flex` | [6.0.6](./releases/6-0-6.md) |
| `ColorPicker` | [6.2.4](./releases/6-2-4.md) |
| `ComboBox` | [6.2.12](./releases/6-2-12.md) |
| `ControlPackageGroup` | [6.2.5](./releases/6-2-5.md) · [6.2.9](./releases/6-2-9.md) · [6.2.13](./releases/6-2-13.md) · [6.3.3](./releases/6-3-3.md) |
| `CurrentStep` | [6.1.0](./releases/6-1-0.md) |
| `CustomBackground` | [6.2.0](./releases/6-2-0.md) |
| `DataGrid` | [6.0.7](./releases/6-0-7.md) · [6.1.7](./releases/6-1-7.md) · [6.1.8](./releases/6-1-8.md) · [6.2.11](./releases/6-2-11.md) · [6.3.0](./releases/6-3-0.md) |
| `DataGridCollectionView` | [6.1.8](./releases/6-1-8.md) |
| `DataGridFieldSchema` | [6.2.11](./releases/6-2-11.md) |
| `DatePicker` | [6.0.7](./releases/6-0-7.md) |
| `DateViewer` | [6.2.3](./releases/6-2-3.md) |
| `DefaultOpenPaths` | [6.3.4](./releases/6-3-4.md) |
| `Descriptions` | [6.0.5](./releases/6-0-5.md) |
| `Dialog` | [6.0.2](./releases/6-0-2.md) · [6.0.3](./releases/6-0-3.md) · [6.0.4](./releases/6-0-4.md) · [6.1.0](./releases/6-1-0.md) · [6.1.2](./releases/6-1-2.md) · [6.1.5](./releases/6-1-5.md) |
| `DotNetPath` | [6.1.9](./releases/6-1-9.md) |
| `Drawer` | [6.1.2](./releases/6-1-2.md) · [6.1.5](./releases/6-1-5.md) |
| `EnqueueFilesAsync` | [6.3.5](./releases/6-3-5.md) |
| `FilterHighlightStrategy` | [6.0.1](./releases/6-0-1.md) |
| `FilterStrategy` | [6.0.1](./releases/6-0-1.md) |
| `Flex.Grow` | [6.3.1](./releases/6-3-1.md) |
| `FlexDirection` | [6.3.1](./releases/6-3-1.md) |
| `FlexPanel` | [6.3.1](./releases/6-3-1.md) |
| `FloatButtonGroup` | [6.2.11](./releases/6-2-11.md) |
| `Form` | [6.0.8](./releases/6-0-8.md) · [6.2.15](./releases/6-2-15.md) · [6.3.5](./releases/6-3-5.md) |
| `Grid` | [6.0.5](./releases/6-0-5.md) |
| `IFileUploadTransport` | [6.3.5](./releases/6-3-5.md) |
| `IForm` | [6.2.15](./releases/6-2-15.md) |
| `ImageCacheMode` | [6.1.8](./releases/6-1-8.md) |
| `ImageLoadSource` | [6.1.8](./releases/6-1-8.md) |
| `ImagePreviewer` | [6.0.7](./releases/6-0-7.md) · [6.0.8](./releases/6-0-8.md) · [6.1.6](./releases/6-1-6.md) |
| `ISelectionModel` | [6.1.1](./releases/6-1-1.md) |
| `IsMaskClosable` | [6.1.5](./releases/6-1-5.md) |
| `IsNeedConfirm` | [6.2.4](./releases/6-2-4.md) |
| `IsOpen` | [6.2.11](./releases/6-2-11.md) |
| `IsShowSearch` | [6.3.5](./releases/6-3-5.md) |
| `JumpNext` | [6.2.1](./releases/6-2-1.md) |
| `JumpPrevious` | [6.2.1](./releases/6-2-1.md) |
| `LanguageTag` | [6.1.3](./releases/6-1-3.md) |
| `LanguageVariant` | [6.1.3](./releases/6-1-3.md) |
| `ListBox` | [6.2.15](./releases/6-2-15.md) |
| `ListItemData` | [6.1.1](./releases/6-1-1.md) |
| `ListView` | [6.1.1](./releases/6-1-1.md) · [6.3.5](./releases/6-3-5.md) |
| `Localization` | [6.1.4](./releases/6-1-4.md) |
| `Masonry` | [6.0.5](./releases/6-0-5.md) |
| `MediaQuery` | [6.0.5](./releases/6-0-5.md) |
| `MessageBox` | [6.1.0](./releases/6-1-0.md) · [6.1.5](./releases/6-1-5.md) |
| `MotionScene` | [6.2.10](./releases/6-2-10.md) |
| `MSBuild` | [6.1.9](./releases/6-1-9.md) |
| `NativeAOT` | [6.0.3](./releases/6-0-3.md) · [6.2.2](./releases/6-2-2.md) |
| `NavMenu` | [6.0.4](./releases/6-0-4.md) · [6.3.4](./releases/6-3-4.md) |
| `NavMenuNode` | [6.3.4](./releases/6-3-4.md) |
| `NavMenuNodeSelected` | [6.3.4](./releases/6-3-4.md) |
| `NumericUpDown` | [6.0.6](./releases/6-0-6.md) |
| `OpenMotion` | [6.2.12](./releases/6-2-12.md) |
| `OtpLineEdit` | [6.0.8](./releases/6-0-8.md) · [6.1.6](./releases/6-1-6.md) · [6.2.0](./releases/6-2-0.md) · [6.3.5](./releases/6-3-5.md) |
| `PageIndex` | [6.3.5](./releases/6-3-5.md) |
| `Pagination` | [6.0.4](./releases/6-0-4.md) · [6.2.1](./releases/6-2-1.md) |
| `RegisterServices` | [6.2.6](./releases/6-2-6.md) |
| `ResourceDictionary` | [6.2.7](./releases/6-2-7.md) |
| `RTL` | [6.3.2](./releases/6-3-2.md) |
| `SDK` | [6.1.9](./releases/6-1-9.md) · [6.2.4](./releases/6-2-4.md) |
| `SearchButtonClick` | [6.1.4](./releases/6-1-4.md) |
| `SearchEdit` | [6.1.4](./releases/6-1-4.md) · [6.2.0](./releases/6-2-0.md) |
| `SearchEditButtonStyle` | [6.2.0](./releases/6-2-0.md) |
| `SearchRequested` | [6.1.4](./releases/6-1-4.md) |
| `Segmented` | [6.0.3](./releases/6-0-3.md) |
| `Select` | [6.0.7](./releases/6-0-7.md) |
| `SelectOption` | [6.1.1](./releases/6-1-1.md) |
| `SelectTriggerType` | [6.2.12](./releases/6-2-12.md) |
| `SeparatorInterval` | [6.2.0](./releases/6-2-0.md) |
| `SideNav` | [6.3.4](./releases/6-3-4.md) |
| `Slider` | [6.0.6](./releases/6-0-6.md) |
| `SourceUris` | [6.0.8](./releases/6-0-8.md) |
| `Space` | [6.2.14](./releases/6-2-14.md) |
| `SpaceItemsAlignment` | [6.2.14](./releases/6-2-14.md) |
| `Splash` | [6.2.9](./releases/6-2-9.md) |
| `Splitter` | [6.1.2](./releases/6-1-2.md) |
| `SplitView` | [6.3.5](./releases/6-3-5.md) |
| `Steps` | [6.1.0](./releases/6-1-0.md) |
| `Tag` | [6.1.3](./releases/6-1-3.md) |
| `TaskAssembly` | [6.1.9](./releases/6-1-9.md) |
| `TextBox` | [6.1.7](./releases/6-1-7.md) |
| `TextMorph` | [6.3.3](./releases/6-3-3.md) |
| `TextReveal` | [6.3.3](./releases/6-3-3.md) |
| `TextShimmer` | [6.3.3](./releases/6-3-3.md) |
| `ThemeAlgorithm` | [6.1.3](./releases/6-1-3.md) |
| `ThemePreference` | [6.1.2](./releases/6-1-2.md) |
| `ThemeSelection` | [6.3.0](./releases/6-3-0.md) |
| `Timeline` | [6.1.3](./releases/6-1-3.md) |
| `TimePicker` | [6.2.4](./releases/6-2-4.md) |
| `TopNav` | [6.3.4](./releases/6-3-4.md) |
| `Transfer` | [6.2.0](./releases/6-2-0.md) · [6.3.5](./releases/6-3-5.md) |
| `TransparencyBackgroundFallback` | [6.2.5](./releases/6-2-5.md) |
| `TreeFilterHighlightStrategy` | [6.0.1](./releases/6-0-1.md) |
| `TreeSelect` | [6.0.1](./releases/6-0-1.md) |
| `TreeView` | [6.0.1](./releases/6-0-1.md) · [6.3.5](./releases/6-3-5.md) |
| `TypeMap` | [6.2.2](./releases/6-2-2.md) · [6.2.8](./releases/6-2-8.md) · [6.2.13](./releases/6-2-13.md) |
| `Upload` | [6.0.8](./releases/6-0-8.md) · [6.1.3](./releases/6-1-3.md) · [6.3.2](./releases/6-3-2.md) · [6.3.5](./releases/6-3-5.md) |
| `UseAlibabaSansFont` | [6.3.2](./releases/6-3-2.md) |
| `UseAlibabaSansFont()` | [6.3.2](./releases/6-3-2.md) |
| `UseAntDesign` | [6.3.0](./releases/6-3-0.md) |
| `UseAtomUI` | [6.2.7](./releases/6-2-7.md) |
| `UseDesktopColorPicker` | [6.3.0](./releases/6-3-0.md) |
| `UseDesktopControls` | [6.3.0](./releases/6-3-0.md) |
| `UseDesktopDataGrid` | [6.3.0](./releases/6-3-0.md) |
| `UseSplash` | [6.2.6](./releases/6-2-6.md) |
| `WaveSpirit` | [6.3.1](./releases/6-3-1.md) |
| `Window` | [6.1.2](./releases/6-1-2.md) · [6.2.5](./releases/6-2-5.md) · [6.2.8](./releases/6-2-8.md) · [6.3.1](./releases/6-3-1.md) |
| `WindowFrameShadows` | [6.3.1](./releases/6-3-1.md) |
| `WindowMediaQueryIndicator` | [6.0.2](./releases/6-0-2.md) |
| `Windows` | [6.2.10](./releases/6-2-10.md) |
| `WindowTitleBar` | [6.1.1](./releases/6-1-1.md) |
| `WindowTokenKey` | [6.2.8](./releases/6-2-8.md) |
| `WindowTokenKind` | [6.2.8](./releases/6-2-8.md) |
| `WithAlgorithms` | [6.3.0](./releases/6-3-0.md) |
| `WithAlgorithms()` | [6.3.0](./releases/6-3-0.md) |
| `WithAlibabaSansFont` | [6.3.2](./releases/6-3-2.md) |
| 包结构 | [6.0.0](./releases/6-0-0.md) |
| 启动 | [6.0.0](./releases/6-0-0.md) |
