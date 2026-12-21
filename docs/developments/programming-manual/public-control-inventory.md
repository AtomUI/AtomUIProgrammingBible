# AtomUI 公开控件与用法归属

适用于 [BASE-01](tasks/BASE-01.md) 的框架快照 `59522218987fe677789e324a05945b19e792b6c7`。下表以 `net10.0` 的公开程序集类型为依据，按主讲节与 [控件插图和演示覆盖表](control-media-coverage.md) 对账。
宿主范围从 Gallery 项目和场景入口核对。实际浏览器运行、原生操作及发布产物按对应章卡和平台卡签收。6.3.5 变更按 [BASE-03](tasks/BASE-03.md#本轮手册适配) 更新，15.2 的上传文件类型已迁至共享包。原快照的导航类型用于旧名检索，6.3.5 的现行名称与程序集查[附录 B](../../../src/zh-Hans/appendices/control-index.md)。

2026-12-21 更新。下文保留首轮取材快照。6.4.0-preview.1 的当前类型、旧名与主讲位置见[附录 B](../../../src/zh-Hans/appendices/control-index.md)，核对结果见[离线版交付](deliverables.md#全书检查)。

## 包与验证入口

| 缩写 | 实际包 | 宿主与源码验证入口 |
| --- | --- | --- |
| Core | `AtomUI.Core` | 共享主题、宿主范围与作用域。核对 `src/AtomUI.Core` 和 Gallery 的 CustomizeTheme。 |
| Shared | `AtomUI.Controls.Shared` | 共享契约。按消费控件所属章节验证。 |
| Controls | `AtomUI.Controls` | 跨端基础控件。桌面和 Browser 的对应 Gallery 示例按实际场景取证。移动端用法见 AtomUI.Mobile。 |
| Desktop | `AtomUI.Desktop.Controls` | 桌面主包。Browser 仅验证对应的单视图案例。原生窗口、焦点和系统服务使用目标桌面。 |
| DataGrid | `AtomUI.Desktop.Controls.DataGrid` | 桌面可选包。Gallery `DataDisplay/DataGrid/Views/DataGridShowCase.axaml` 验列、查询、编辑和外观。键盘及原生确认按平台卡。 |
| ColorPicker | `AtomUI.Desktop.Controls.ColorPicker` | 桌面可选包。Gallery `DataEntry/ColorPicker/Views/ColorPickerShowCase.axaml` 对照弹出与内嵌入口。 |
| Extras | `AtomUI.Desktop.Controls.Extras` | 本快照公开应用入口为 `UseDesktopExtras()`，注册依赖桌面主包。两个 Gallery 宿主均调用，包内没有独立的公开可视控件。主讲 4.3。 |
| Icons | `AtomUI.Icons.AntDesign` | 图标类型和提供器。Gallery `General/Icon/Views/IconShowCase.axaml` 验图标呈现。具体字形共用 17.3 的入口。 |

Gallery 路径相对 `controlgallery/AtomUIGallery/ShowCases/`。各节所需宿主及案例入口按[桌面场景表](control-demo-plan.md#必须桌面运行的场景)和下表的演示键取用。

## 定稿控件的主讲节

同一类型首次系统介绍在下列主讲节。16.2 引用 16.1 的 `Form`。20.4、20.6、20.8 引用 20.1 的 `DataGrid`；这些节仍保留各自的场景证据。

| 主讲节 | 类型与实际包 | 验证入口 |
| --- | --- | --- |
| [8.1](tasks/CH-08.md) | Controls · `Row`、`Col` | 共用 `Layout_Responsive`（主入口 8.9） |
| [8.2](tasks/CH-08.md) | Controls · `FlexPanel` | 共用 `Layout_Responsive`（主入口 8.9） |
| [8.3](tasks/CH-08.md) | Desktop · `Space`、`CompactSpace` | 在线候选 `Space_Compact` |
| [8.4](tasks/CH-08.md) | Desktop · `Separator`、`VerticalSeparator` | 在线候选 `Separator_Basic`。有单列桌面场景 |
| [8.5](tasks/CH-08.md) | Desktop · `Masonry` | 在线候选 `Masonry_Resize` |
| [8.6](tasks/CH-08.md) | Desktop · `Splitter` | 在线候选 `Splitter_Resize` |
| [8.7](tasks/CH-08.md) | Desktop · `SplitView` | 在线示例 `SplitView_Toggle` |
| [8.8](tasks/CH-08.md) | Desktop · `ScrollViewer`、`ScrollBar` | 在线候选 `ScrollViewer_NestedScroll` |
| [8.9](tasks/CH-08.md) | Controls · `MediaBreakPointIndicator` | 在线候选 `Layout_Responsive` |
| [9.1](tasks/CH-09.md) | Controls · `SimpleButton`<br>Desktop · `Button` | 在线候选 `Button_SaveCommand` |
| [9.2](tasks/CH-09.md) | Desktop · `IconButton`、`ToggleIconButton` | 在线候选 `IconButton_Toggle` |
| [9.3](tasks/CH-09.md) | Desktop · `HyperLinkButton` | 在线候选 `HyperLinkButton_Activate`。有单列桌面场景 |
| [9.4](tasks/CH-09.md) | Desktop · `DropdownButton`、`SplitButton` | 在线候选 `SplitButton_Actions` |
| [9.5](tasks/CH-09.md) | Desktop · `FloatButton`、`FloatButtonGroup`、`BackTopFloatButton` | 在线候选 `FloatButton_Scroll` |
| [10.1](tasks/CH-10.md) | Desktop · `Menu`、`ContextMenu` | 在线候选 `Menu_CommandPaths`。有单列桌面场景 |
| [10.2](tasks/CH-10.md) | Desktop · `NavMenu` | 在线候选 `NavMenu_Path` |
| [10.3](tasks/CH-10.md) | Desktop · `Breadcrumb` | 在线候选 `Breadcrumb_Path` |
| [10.4](tasks/CH-10.md) | Desktop · `Steps` | 在线候选 `Steps_Status` |
| [10.5](tasks/CH-10.md) | Desktop · `TabControl`、`CardTabControl`、`TabStrip`、`CardTabStrip` | 在线候选 `Tabs_Selection` |
| [10.6](tasks/CH-10.md) | Desktop · `Pagination`、`SimplePagination` | 在线候选 `Pagination_PageAndSize` |
| [11.1](tasks/CH-11.md) | Desktop · `LineEdit`、`TextBox`、`TextArea` | 在线候选 `TextEdit_Input`。有单列桌面场景 |
| [11.2](tasks/CH-11.md) | Desktop · `SearchEdit` | 在线候选 `SearchEdit_Requests` |
| [11.3](tasks/CH-11.md) | Desktop · `AutoComplete`、`AutoCompleteSearchEdit`、`AutoCompleteTextArea` | 在线候选 `AutoComplete_Commit` |
| [11.4](tasks/CH-11.md) | Desktop · `Mentions` | 在线候选 `Mentions_Trigger` |
| [11.5](tasks/CH-11.md) | Desktop · `OtpLineEdit` | 在线示例 `OtpLineEdit_Paste`。有单列桌面场景 |
| [11.6](tasks/CH-11.md) | Desktop · `NumericUpDown`、`ButtonSpinner` | 在线候选 `NumericInput_Step` |
| [11.7](tasks/CH-11.md) | Desktop · `Slider`、`Rate` | 在线候选 `SliderAndRate_Value` |
| [12.1](tasks/CH-12.md) | Desktop · `CheckBox`、`CheckBoxGroup` | 在线候选 `CheckBox_Selection` |
| [12.2](tasks/CH-12.md) | Desktop · `RadioButton`、`RadioButtonGroup`、`OptionButton`、`OptionButtonGroup` | 在线候选 `RadioOption_Exclusive` |
| [12.3](tasks/CH-12.md) | Desktop · `ToggleSwitch` | 在线候选 `ToggleSwitch_States` |
| [12.4](tasks/CH-12.md) | Desktop · `Segmented` | 在线候选 `Segmented_Switch` |
| [12.5](tasks/CH-12.md) | Desktop · `ComboBox`、`Select` | 在线候选 `Select_FilterAndCommit` |
| [12.6](tasks/CH-12.md) | Desktop · `Cascader`、`CascaderView` | 在线候选 `Cascader_SelectPath` |
| [12.7](tasks/CH-12.md) | Desktop · `TreeSelect` | 在线候选 `TreeSelect_Filter` |
| [12.8](tasks/CH-12.md) | Desktop · `ListTransfer`、`TreeTransfer` | 在线候选 `Transfer_MoveItems` |
| [13.1](tasks/CH-13.md) | Desktop · `DatePicker`、`RangeDatePicker` | 在线候选 `RangeDatePicker_Confirm` |
| [13.2](tasks/CH-13.md) | Desktop · `DateViewer`、`RangeDateViewer` | 在线候选 `DateViewer_Inline` |
| [13.3](tasks/CH-13.md) | Desktop · `TimePicker`、`RangeTimePicker` | 在线候选 `TimePicker_Intervals` |
| [13.4](tasks/CH-13.md) | Desktop · `Calendar`、`LunarCalendar` | 在线候选 `Calendar_Month` |
| [14.1](tasks/CH-14.md) | ColorPicker · `ColorPicker`、`GradientColorPicker` | 在线候选 `ColorPicker_Gradient` |
| [14.2](tasks/CH-14.md) | ColorPicker · `ColorPickerView`、`GradientColorPickerView` | 在线候选 `ColorPicker_Inline` |
| [15.1](tasks/CH-15.md) | Desktop · `Upload` | 在线候选 `Upload_Queue`。有单列桌面场景 |
| [15.2](tasks/CH-15.md) | Shared · `UploadFile` | 共用 `Upload_Queue`（主入口 15.1） |
| [16.1](tasks/CH-16.md) | Desktop · `Form`、`FormItem` | 在线候选 `Form_Basics` |
| [16.2](tasks/CH-16.md) | 见主讲节回链 | 共用 `Order_Edit`（主入口 31.3） |
| [16.3](tasks/CH-16.md) | Desktop · `SubmitButton`、`ResetButton` | 共用 `Order_Edit`（主入口 31.3） |
| [17.1](tasks/CH-17.md) | Desktop · `TextBlock`、`SelectableTextBlock`、`HighlightableTextBlock`、`HyperLinkTextBlock` | 在线候选 `Text_Variants`。有单列桌面场景 |
| [17.2](tasks/CH-17.md) | Desktop · `MarqueeLabel`、`OverflowTip` | 在线候选 `Text_Overflow` |
| [17.3](tasks/CH-17.md) | Controls · `IconPresenter`<br>Icons · `AntDesignIcon` | 在线候选 `Icon_Presentation` |
| [17.4](tasks/CH-17.md) | Controls · `AsyncImage` | 在线候选 `AsyncImage_Load` |
| [17.5](tasks/CH-17.md) | Desktop · `ImagePreviewer`、`ImageGroupPreviewer` | 在线候选 `ImagePreviewer_Zoom`。有单列桌面场景 |
| [17.6](tasks/CH-17.md) | Controls · `Avatar`<br>Desktop · `AvatarGroup` | 在线候选 `Avatar_Variants` |
| [17.7](tasks/CH-17.md) | Controls · `Watermark`<br>Desktop · `QRCode` | 在线候选 `QrAndWatermark_Render` |
| [17.8](tasks/CH-17.md) | Controls · `TextReveal`、`TextMorph`、`TextShimmer` | 在线候选 `TextMotion_Preview` |
| [18.1](tasks/CH-18.md) | Desktop · `Card`、`GroupBox` | 在线候选 `CardAndGroup_Content` |
| [18.2](tasks/CH-18.md) | Desktop · `Descriptions` | 在线候选 `Descriptions_FieldLayout` |
| [18.3](tasks/CH-18.md) | Desktop · `Expander`、`Collapse` | 在线候选 `ExpanderCollapse_Toggle` |
| [18.4](tasks/CH-18.md) | Desktop · `Tag`、`CheckableTag`、`CheckableTagGroup` | 在线候选 `Tag_Selection` |
| [18.5](tasks/CH-18.md) | Desktop · `CountBadge`、`DotBadge`、`RibbonBadge` | 在线候选 `Badge_Targets` |
| [18.6](tasks/CH-18.md) | Desktop · `Statistic`、`StatisticCountUp`、`TimerStatistic` | 在线候选 `Statistic_Variants` |
| [18.7](tasks/CH-18.md) | Desktop · `Carousel` | 在线候选 `Carousel_Navigation` |
| [18.8](tasks/CH-18.md) | Desktop · `Timeline` | 在线候选 `Timeline_Events` |
| [18.9](tasks/CH-18.md) | Desktop · `BorderBeam` | 在线候选 `BorderBeam_States` |
| [19.1](tasks/CH-19.md) | Desktop · `ListBox` | 在线候选 `ListBox_Selection` |
| [19.2](tasks/CH-19.md) | Desktop · `ListView` | 在线候选 `ListView_Groups` |
| [19.3](tasks/CH-19.md) | Desktop · `TreeView` | 在线候选 `TreeView_LazySelection` |
| [19.4](tasks/CH-19.md) | Desktop · `FloatableTreeView` | 在线候选 `FloatableTreeView_Open` |
| [20.1](tasks/CH-20.md) | DataGrid · `DataGrid`、`DataGridLocalSource`、`DataGridLocalSource<T>` | 在线候选 `DataGrid_Basics` |
| [20.2](tasks/CH-20.md) | DataGrid · `DataGridTextColumn`、`DataGridNumericColumn`、`DataGridTemplateColumn` | 在线候选 `DataGrid_Columns` |
| [20.3](tasks/CH-20.md) | DataGrid · `DataGridQuery` | 共用 `DataGrid_RangeQuery`（主入口 20.7） |
| [20.4](tasks/CH-20.md) | 见主讲节回链 | 在线候选 `DataGrid_Selection`。有单列桌面场景 |
| [20.5](tasks/CH-20.md) | DataGrid · `IDataGridEditableSource` | 在线候选 `DataGrid_RowEditing` |
| [20.6](tasks/CH-20.md) | 见主讲节回链 | 在线候选 `DataGrid_RowDetails` |
| [20.7](tasks/CH-20.md) | DataGrid · `IDataGridSource` | 在线候选 `DataGrid_RangeQuery` |
| [20.8](tasks/CH-20.md) | 见主讲节回链 | 在线候选 `DataGrid_Appearance` |
| [21.1](tasks/CH-21.md) | Desktop · `Spin`、`Skeleton` | 在线候选 `LoadingAndSkeleton_State` |
| [21.2](tasks/CH-21.md) | Desktop · `ProgressBar`、`StepsProgressBar`、`CircleProgress`、`DashboardProgress` | 在线候选 `Progress_Variants` |
| [21.3](tasks/CH-21.md) | Desktop · `Empty`、`Result` | 在线候选 `EmptyAndResult_States` |
| [21.4](tasks/CH-21.md) | Desktop · `Alert` | 在线候选 `Alert_Actions` |
| [21.5](tasks/CH-21.md) | Desktop · `Message`、`Notification` | 在线候选 `MessageNotification_Display`。有单列桌面场景 |
| [21.6](tasks/CH-21.md) | Desktop · `Tour` | 在线候选 `Tour_StepNavigation` |
| [22.1](tasks/CH-22.md) | Desktop · `ToolTip` | 在线候选 `ToolTip_Trigger`。有单列桌面场景 |
| [22.2](tasks/CH-22.md) | Desktop · `Popup`、`FlyoutHost`、`Flyout` | 在线候选 `Popup_AnchorAndFocus`。有单列桌面场景 |
| [22.3](tasks/CH-22.md) | Desktop · `MenuFlyout`、`TreeViewFlyout` | 在线候选 `Flyout_MenuAndTree` |
| [22.4](tasks/CH-22.md) | Desktop · `PopupConfirm` | 在线候选 `PopupConfirm_ConfirmCancel` |
| [22.5](tasks/CH-22.md) | Desktop · `Drawer` | 在线候选 `Drawer_OpenClose` |
| [22.6](tasks/CH-22.md) | Desktop · `Dialog`、`MessageBox` | 在线候选 `Dialog_OverlayResult`。有单列桌面场景 |
| [23.1](tasks/CH-23.md) | Desktop · `Window`、`WindowTitleBar` | **桌面运行** |
| [23.2](tasks/CH-23.md) | Controls · `Splash`、`SplashWindow` | 在线候选 `Splash_Inline`。有单列桌面场景 |
| [23.3](tasks/CH-23.md) | Desktop · `ReactiveWindow<TViewModel>` | **桌面运行** |

## 随控件介绍的公开类型

这些类型进入同一节的最小例、对照区或扩展示例。应用直接声明的可视类型按[补充配图判据](control-media-coverage.md#本轮快照补充判据)取证，模型和注册 API 按正文用法复现。

| 主讲节 | 类型与实际包 | 验证入口 |
| --- | --- | --- |
| [4.3](tasks/CH-04.md) | Extras · `ExtrasThemeManagerBuilderExtensions` | Desktop、Browser 的 Gallery Configure 调用 |
| [8.1](tasks/CH-08.md) | Controls · `ColInfo` | 共用 `Layout_Responsive`（主入口 8.9） |
| [8.3](tasks/CH-08.md) | Desktop · `CompactSpaceAddOn`、`CompactSpaceFiller` | 在线候选 `Space_Compact` |
| [9.5](tasks/CH-09.md) | Desktop · `BackTopFloatButtonHost`、`FloatButtonGroupHost`、`FloatButtonHost` | 在线候选 `FloatButton_Scroll` |
| [10.1](tasks/CH-10.md) | Desktop · `MenuItem`、`MenuItemGroup`、`MenuSeparator` | 在线候选 `Menu_CommandPaths`。有单列桌面场景 |
| [10.2](tasks/CH-10.md) | Desktop · `NavMenuDivider`、`NavMenuGroup`、`NavMenuNode` | 在线候选 `NavMenu_Path` |
| [10.3](tasks/CH-10.md) | Desktop · `BreadcrumbItem` | 在线候选 `Breadcrumb_Path` |
| [10.4](tasks/CH-10.md) | Desktop · `StepsItem` | 在线候选 `Steps_Status` |
| [10.5](tasks/CH-10.md) | Desktop · `TabItem`、`TabStripItem` | 在线候选 `Tabs_Selection` |
| [12.4](tasks/CH-12.md) | Desktop · `SegmentedItem` | 在线候选 `Segmented_Switch` |
| [12.5](tasks/CH-12.md) | Desktop · `ComboBoxItem`、`SelectOption` | 在线候选 `Select_FilterAndCommit` |
| [13.4](tasks/CH-13.md) | Desktop · `CalendarRangeBar` | 在线候选 `Calendar_Month` |
| [15.1](tasks/CH-15.md) | Desktop · `UploadDefaultDropArea`、`UploadDropZone`、`UploadTrigger` | 在线候选 `Upload_Queue`。有单列桌面场景 |
| [16.1](tasks/CH-16.md) | Desktop · `FormActionsItem`、`FormItemDecorator` | 在线候选 `Form_Basics` |
| [16.2](tasks/CH-16.md) | Controls · `FormAssertValidator`、`FormNotNullValidator`、`FormStringLengthValidator`、`FormStringNotEmptyValidator`、`FormUrlValidator`、`FormValidatorProvider` | 共用 `Order_Edit`（主入口 31.3） |
| [17.3](tasks/CH-17.md) | Controls · `IconTemplatePresenter`<br>Icons · `AntDesignIconProvider` | 在线候选 `Icon_Presentation` |
| [17.7](tasks/CH-17.md) | Controls · `ImageGlyph`、`TextGlyph` | 在线候选 `QrAndWatermark_Render` |
| [18.1](tasks/CH-18.md) | Desktop · `CardActionButton`、`CardGridContent`、`CardGridItem`、`CardMetaContent`、`CardTabsContent` | 在线候选 `CardAndGroup_Content` |
| [18.2](tasks/CH-18.md) | Desktop · `DescriptionItem` | 在线候选 `Descriptions_FieldLayout` |
| [18.3](tasks/CH-18.md) | Desktop · `CollapseItem` | 在线候选 `ExpanderCollapse_Toggle` |
| [18.7](tasks/CH-18.md) | Desktop · `CarouselPage` | 在线候选 `Carousel_Navigation` |
| [18.8](tasks/CH-18.md) | Desktop · `TimelineItem` | 在线候选 `Timeline_Events` |
| [18.9](tasks/CH-18.md) | Controls · `DashedBorder`、`PixelAlignedBorder` | 在线候选 `BorderBeam_States` |
| [19.1](tasks/CH-19.md) | Desktop · `ListBoxItem` | 在线候选 `ListBox_Selection` |
| [19.2](tasks/CH-19.md) | Desktop · `ListViewItem` | 在线候选 `ListView_Groups` |
| [19.3](tasks/CH-19.md) | Desktop · `TreeViewItem` | 在线候选 `TreeView_LazySelection` |
| [20.2](tasks/CH-20.md) | DataGrid · `DataGridCheckBoxColumn`、`DataGridColumnGroupItem`、`DataGridOperationColumn` | 在线候选 `DataGrid_Columns` |
| [20.4](tasks/CH-20.md) | DataGrid · `DataGridSelectionColumn` | 在线候选 `DataGrid_Selection`。有单列桌面场景 |
| [20.6](tasks/CH-20.md) | DataGrid · `DataGridDetailExpanderColumn`、`DataGridRowReorderColumn` | 在线候选 `DataGrid_RowDetails` |
| [21.1](tasks/CH-21.md) | Desktop · `SkeletonAvatar`、`SkeletonButton`、`SkeletonImage`、`SkeletonInput`、`SkeletonLine`、`SkeletonNode`、`SkeletonParagraph`、`SkeletonTitle`、`SpinIndicator` | 在线候选 `LoadingAndSkeleton_State` |
| [21.5](tasks/CH-21.md) | Desktop · `IMessage`、`INotification`、`WindowMessageManager`、`WindowNotificationManager`、`MessageCard`、`NotificationCard` | 在线候选 `MessageNotification_Display`。有单列桌面场景 |
| [21.6](tasks/CH-21.md) | Desktop · `DefaultTourIndicator`、`TextTourIndicator`、`TourStep` | 在线候选 `Tour_StepNavigation` |
| [22.6](tasks/CH-22.md) | Desktop · `DialogButton` | 在线候选 `Dialog_OverlayResult`。有单列桌面场景 |
| [23.1](tasks/CH-23.md) | Desktop · `WindowTitleBarButton`、`WindowTitleBarToggleButton` | **桌面运行** |
| [23.2](tasks/CH-23.md) | Controls · `SplashDefaultTheme` | 在线候选 `Splash_Inline`。有单列桌面场景 |
| [25.3](tasks/CH-25.md) | Core · `ThemeConfigProvider` | CustomizeTheme Gallery 的局部取值对照 |
| [27.1](tasks/CH-27.md) | Core · `FadeInMotion`、`FadeOutMotion` | DatePicker Gallery 的入场与退出设置 |

## 模板与宿主使用的公开构件

这些类型在组件树、宿主或模板中出现。主讲节用父控件场景验证构件承担的职责；应用自定义的样式入口按第 26 章的公开语义部件契约介绍。

| 主讲节 | 所属构件 |
| --- | --- |
| [6.2](tasks/CH-06.md) | Controls · `ContentViewport` |
| [7.4](tasks/CH-07.md) | Controls · `ScopeAwareAdornerLayer`、`ScopeAwareOverlayLayer`、`ScopeAwareOverlayLayerPanel` |
| [8.3](tasks/CH-08.md) | Controls · `AdaptiveSpacingDockPanel` |
| [8.4](tasks/CH-08.md) | Controls · `SeparatorRail` |
| [8.6](tasks/CH-08.md) | Controls · `Thumb` |
| [8.8](tasks/CH-08.md) | Desktop · `ScrollBarThumb` |
| [10.2](tasks/CH-10.md) | Desktop · `BaseNavMenuItemHeader`、`HorizontalNavMenuItemHeader`、`InlineNavMenuItemHeader` |
| [10.5](tasks/CH-10.md) | Desktop · `BaseTabControl` |
| [11.3](tasks/CH-11.md) | Desktop · `CompactSpaceAwareAutoComplete`、`CandidateList`、`CandidateListItem` |
| [11.7](tasks/CH-11.md) | Desktop · `SliderThumb`、`SliderTrack` |
| [12.2](tasks/CH-12.md) | Controls · `OptionButtonGroupChrome` |
| [12.3](tasks/CH-12.md) | Controls · `SwitchKnob`、`SwitchTrack`、`ToggleSwitchContentPanel` |
| [12.4](tasks/CH-12.md) | Controls · `SegmentedThumb` |
| [12.6](tasks/CH-12.md) | Desktop · `CascaderViewItem` |
| [12.8](tasks/CH-12.md) | Desktop · `TransferListItem`、`TransferListView`、`TransferRemoveItemButton`、`TransferTreeView`、`TransferTreeViewItem` |
| [13.3](tasks/CH-13.md) | Desktop · `TimeViewCell` |
| [16.2](tasks/CH-16.md) | Controls · `FormValidateFeedback` |
| [18.7](tasks/CH-18.md) | Desktop · `CarouselNavButton` |
| [19.3](tasks/CH-19.md) | Desktop · `TreeViewItemDecoration` |
| [20.8](tasks/CH-20.md) | DataGrid · `DataGridCell`、`DataGridCellsPresenter`、`DataGridColumnHeadersPresenter`、`DataGridDetailsPresenter`、`DataGridGroupColumnHeadersPresenter`、`DataGridRow`、`DataGridRowGroupHeader`、`DataGridRowHeader`、`DataGridRowsPresenter`、`DataGridFrozenGrid` |
| [22.2](tasks/CH-22.md) | Controls · `ArrowIndicator`<br>Desktop · `ArrowDecoratedBox`、`FlyoutPresenter` |
| [22.3](tasks/CH-22.md) | Desktop · `MenuFlyoutPresenter`、`TreeViewFlyoutPresenter`（默认树呈现器自 6.3.5 起支持 Browser） |
| [22.6](tasks/CH-22.md) | Desktop · `DialogButtonBox` |
| [23.2](tasks/CH-23.md) | Controls · `SplashProgressBar` |

## 旧名称检索入口

| 旧手册所用词 | 对应现行入口 |
| --- | --- |
| BoxPanel（旧布局示例） | 8.2 的 `FlexPanel`。按示例重新核对轴向、伸缩和换行。 |
| Badge | 18.5 的 `CountBadge`、`DotBadge` 和 `RibbonBadge`。 |
| Description | 18.2 的 `Descriptions` 和 `DescriptionItem`。 |
| LoadingIndicator | 21.1 的 `Spin` 和 `SpinIndicator`。 |
| InfoFlyout | 22.2 的 `FlyoutHost`。核对触发和浮层锚点。 |
| Palette | 25.1、25.2 的令牌与品牌色；旧 Gallery 色板用于观察颜色。 |
| LineEdit 中的搜索 | 11.2 的 `SearchEdit`。普通文本输入见 11.1。 |
