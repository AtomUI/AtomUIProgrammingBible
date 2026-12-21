---
title: 附录 B　控件索引
---

先按中文任务定位小节，或在页面里查找完整的 .NET 类型名。Gallery 列给出可对照的示例家族，部分用法直接参照正文。类型按 6.4.0-preview.1 的程序集分组，列中省略包名前缀。需要注册代码时请查[附录 A](./packages-and-registration.md)。

## 按业务选择

| 需求 | 从哪里开始 |
| --- | --- |
| 输入少量固定值或从大量候选中选择 | [选择控件](../controls/selection/index.md)，比较单选、多选、路径与树形数据 |
| 输入统一的标签和草稿，提交时一次校验 | [表单](../controls/forms/index.md)，再看 [31.2 字段校验](../order-workbench/order-editing.md) |
| 查找与编辑大批记录 | [列表与树](../controls/lists-and-trees/index.md)或[数据表格](../controls/data-grid/index.md) |
| 短暂反馈、用户确认、并排编辑 | [加载与反馈](../controls/loading-and-feedback/index.md)或[浮层与对话框](../controls/overlays-and-dialogs/index.md) |
| 系统标题栏、启动窗口和多窗口 | [桌面窗口](../controls/desktop-windows/index.md) |

## 旧名称与迁移入口

| 查询词 | 当前入口 |
| --- | --- |
| `BoxPanel` | [8.2 弹性布局](../controls/layout-containers/flex-panel.md) 的 `FlexPanel`，重新检查主轴与换行 |
| `NavMenu`、`NavMenuNode`、`NavMenuGroup`、`NavMenuDivider` | [10.2 导航菜单](../controls/navigation/nav-menu.md) 的 `SideNav`、`TopNav`、`NavNode`、`NavGroup`、`NavDivider` |
| `BaseNavMenuItemHeader`、`HorizontalNavMenuItemHeader`、`InlineNavMenuItemHeader` | 检查[导航模板和节点迁移](../changelog/releases/6-3-4.md)，旧模板应按目标控件重新检查 |
| `SearchButtonClick` | [11.2 搜索框](../controls/text-and-numeric-input/search-edit.md) 的 `SearchRequested` |
| `UploadFileItem`、`IFileUploadTransport` | [15.2 上传任务](../controls/file-upload/upload-tasks.md) 的 `UploadFile`、`IUploadTransport` |
| `Badge`、`Description` | [18.5 徽标](../controls/content-display/badge.md) 的计数、圆点和缎带徽标，[18.2 描述列表](../controls/content-display/descriptions.md) 的 `Descriptions` |
| `LoadingIndicator`、`InfoFlyout` | [21.1 加载与占位](../controls/loading-and-feedback/loading-and-skeleton.md) 的 `Spin` 和 `SpinIndicator`，[22.2 基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) 的 `FlyoutHost` |
| `Palette` | [25.2 品牌色](../theming-and-localization/tokens-and-scoped-theming.md) 的品牌色和令牌 |

从 6.3.5 升级时，先用[预览版迁移表](../changelog/releases/6-4-0-preview-1.md)查旧类型和属性。下表列出当前类型所在的程序集。`DateTimeRange` 在 Shared 程序集，C# 命名空间仍为 `AtomUI.Desktop.Controls`。`EntityKey` 和 `ImagePreviewItem` 也在 Shared，使用 `AtomUI.Controls`。

## 程序集缩写

- `Core` 对应 `AtomUI.Core`。
- `Shared` 对应 `AtomUI.Controls.Shared`。
- `Controls` 对应 `AtomUI.Controls`。
- `Desktop` 对应 `AtomUI.Desktop.Controls`。
- `DataGrid` 对应 `AtomUI.Desktop.Controls.DataGrid`。
- `ColorPicker` 对应 `AtomUI.Desktop.Controls.ColorPicker`。
- `Icons` 对应 `AtomUI.Icons.AntDesign`。
- `Extras` 对应 `AtomUI.Desktop.Controls.Extras`。

## 布局容器

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [8.1 行列栅格](../controls/layout-containers/grid.md) | Grid | Controls · `Row`、`Col`、`ColInfo` |
| [8.2 弹性布局](../controls/layout-containers/flex-panel.md) | FlexPanel | Controls · `FlexPanel` |
| [8.3 间距与紧凑组合](../controls/layout-containers/spacing.md) | Space | Desktop · `Space`、`CompactSpace`、`CompactSpaceAddOn`、`CompactSpaceFiller`<br>Controls · `AdaptiveSpacingDockPanel` |
| [8.4 分隔线](../controls/layout-containers/separator.md) | Separator | Desktop · `Separator`、`VerticalSeparator`<br>Controls · `SeparatorRail` |
| [8.5 瀑布流](../controls/layout-containers/masonry.md) | Masonry | Desktop · `Masonry` |
| [8.6 分割面板](../controls/layout-containers/splitter.md) | Splitter | Desktop · `Splitter`<br>Controls · `Thumb` |
| [8.7 侧栏](../controls/layout-containers/split-view.md) | 见正文 | Desktop · `SplitView` |
| [8.8 滚动区域](../controls/layout-containers/scrolling.md) | 见正文 | Desktop · `ScrollViewer`、`ScrollBar`、`ScrollBarThumb` |
| [8.9 响应式断点](../controls/layout-containers/breakpoints.md) | Grid · AdaptiveLayout | Controls · `MediaBreakPointIndicator`、`AdaptiveLayout`、`AdaptivePane`、`AdaptivePaneState`、`PaneGrowthRange` |

## 按钮与命令

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [9.1 按钮](../controls/buttons-and-commands/button.md) | Button | Controls · `SimpleButton`<br>Desktop · `Button` |
| [9.2 图标按钮](../controls/buttons-and-commands/icon-buttons.md) | Icon | Desktop · `IconButton`、`ToggleIconButton` |
| [9.3 链接按钮](../controls/buttons-and-commands/hyperlink-button.md) | Button | Desktop · `HyperLinkButton` |
| [9.4 下拉与分裂按钮](../controls/buttons-and-commands/dropdown-and-split-buttons.md) | DropdownButton · SplitButton | Desktop · `DropdownButton`、`SplitButton` |
| [9.5 悬浮按钮](../controls/buttons-and-commands/float-buttons.md) | FloatButton | Desktop · `FloatButton`、`FloatButtonGroup`、`BackTopFloatButton`、`BackTopFloatButtonHost`、`FloatButtonGroupHost`、`FloatButtonHost` |

## 导航

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [10.1 菜单](../controls/navigation/menu.md) | Menu | Desktop · `Menu`、`ContextMenu`、`MenuItem`、`MenuItemGroup`、`MenuSeparator` |
| [10.2 导航菜单](../controls/navigation/nav-menu.md) | Nav | Desktop · `SideNav`、`TopNav`、`NavNode`、`NavGroup`、`NavDivider`、`NavFlyoutPresenter`、`INavNode`、`INavEntry`、`NavNodeSelectedEventArgs`、`NavItemClickEventArgs`<br>Shared · `EntityKey` |
| [10.3 面包屑](../controls/navigation/breadcrumb.md) | Breadcrumb | Desktop · `Breadcrumb`、`BreadcrumbItem` |
| [10.4 步骤条](../controls/navigation/steps.md) | Steps | Desktop · `Steps`、`StepsItem` |
| [10.5 标签页与标签栏](../controls/navigation/tabs.md) | TabControl · TabStrip | Desktop · `TabControl`、`CardTabControl`、`TabStrip`、`CardTabStrip`、`TabItem`、`TabStripItem`、`BaseTabControl` |
| [10.6 分页](../controls/navigation/pagination.md) | Pagination | Desktop · `Pagination`、`SimplePagination` |

## 文本与数值输入

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [11.1 文本框](../controls/text-and-numeric-input/text-input.md) | LineEdit | Desktop · `LineEdit`、`TextBox`、`TextArea` |
| [11.2 搜索框](../controls/text-and-numeric-input/search-edit.md) | LineEdit | Desktop · `SearchEdit` |
| [11.3 自动完成](../controls/text-and-numeric-input/auto-complete.md) | AutoComplete | Desktop · `AutoComplete`、`AutoCompleteSearchEdit`、`AutoCompleteTextArea`、`CompactSpaceAwareAutoComplete`、`CandidateList`、`CandidateListItem` |
| [11.4 提及输入](../controls/text-and-numeric-input/mentions.md) | Mentions | Desktop · `Mentions` |
| [11.5 验证码输入](../controls/text-and-numeric-input/otp-line-edit.md) | LineEdit | Desktop · `OtpLineEdit` |
| [11.6 数值输入与步进](../controls/text-and-numeric-input/numeric-input.md) | NumberUpDown · ButtonSpinner | Desktop · `NumericUpDown`、`ButtonSpinner` |
| [11.7 滑块与评分](../controls/text-and-numeric-input/slider-and-rating.md) | Slider · Rate | Desktop · `Slider`、`Rate`、`SliderThumb`、`SliderTrack`、`DragValueUpdateMode` |

## 选择控件

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [12.1 复选框](../controls/selection/check-box.md) | CheckBox | Desktop · `CheckBox`、`CheckBoxGroup` |
| [12.2 单选与选项按钮](../controls/selection/radio-and-option-buttons.md) | RadioButton | Desktop · `RadioButton`、`RadioButtonGroup`、`OptionButton`、`OptionButtonGroup`<br>Controls · `OptionButtonGroupChrome` |
| [12.3 开关](../controls/selection/toggle-switch.md) | ToggleSwitch | Desktop · `ToggleSwitch`<br>Controls · `SwitchKnob`、`SwitchTrack`、`ToggleSwitchContentPanel` |
| [12.4 分段选择](../controls/selection/segmented.md) | Segmented | Desktop · `Segmented`、`SegmentedItem`<br>Controls · `SegmentedThumb` |
| [12.5 组合框与选择器](../controls/selection/combo-box-and-select.md) | ComboBox · Select | Desktop · `ComboBox`、`Select`、`ComboBoxItem`、`SelectOption` |
| [12.6 级联选择](../controls/selection/cascader.md) | Cascader | Desktop · `Cascader`、`CascaderView`、`CascaderViewItem`、`CascaderOption`、`BindableCascaderOption` |
| [12.7 树选择](../controls/selection/tree-select.md) | TreeSelect | Desktop · `TreeSelect` |
| [12.8 穿梭选择](../controls/selection/transfer.md) | Transfer | Desktop · `ListTransfer`、`TreeTransfer`、`TransferListItem`、`TransferListView`、`TransferRemoveItemButton`、`TransferTreeView`、`TransferTreeViewItem`、`TransferSelectionChangedEventArgs` |

## 日期与时间

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [13.1 日期选择器](../controls/date-and-time/date-picker.md) | DatePicker | Desktop · `DatePicker`、`RangeDatePicker`<br>Shared · `DateTimeRange` |
| [13.2 内嵌日期面板](../controls/date-and-time/date-viewer.md) | DateViewer | Desktop · `DateViewer`、`RangeDateViewer` |
| [13.3 时间选择器](../controls/date-and-time/time-picker.md) | TimePicker | Desktop · `TimePicker`、`RangeTimePicker`、`TimeViewCell`、`TimeRange` |
| [13.4 日历](../controls/date-and-time/calendar.md) | Calendar | Desktop · `Calendar`、`LunarCalendar`、`CalendarRangeBar` |

## 颜色选择

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [14.1 纯色与渐变](../controls/color-selection/color-picker.md) | ColorPicker | ColorPicker · `ColorPicker`、`GradientColorPicker` |
| [14.2 内嵌面板与色板](../controls/color-selection/color-picker-view.md) | ColorPicker | ColorPicker · `ColorPickerView`、`GradientColorPickerView` |

## 文件上传

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [15.1 文件选择与拖放](../controls/file-upload/file-selection-and-drop.md) | Upload | Desktop · `Upload`、`UploadDefaultDropArea`、`UploadDropZone`、`UploadTrigger`、`IUploadAdmissionPolicy`、`UploadAdmissionResult`<br>Shared · `UploadFileInfo`、`IUploadFileSource` |
| [15.2 上传任务](../controls/file-upload/upload-tasks.md) | Upload | Shared · `UploadFile`、`IUploadTransport`、`UploadRequest`、`UploadProgress`、`UploadResult`、`UploadFileStatus`、`UploadAttemptResult`、`UploadAttemptStatus` |

## 表单

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [16.1 字段与布局](../controls/forms/fields-and-layout.md) | Form | Desktop · `Form`、`FormItem`、`FormActionsItem`、`FormItemDecorator`<br>Controls · `AbstractForm`、`AbstractFormItem` |
| [16.2 字段校验](../controls/forms/validation.md) | Form | Controls · `FormAssertValidator`、`FormNotNullValidator`、`FormStringLengthValidator`、`FormStringNotEmptyValidator`、`FormUrlValidator`、`FormValidatorProvider`、`FormValidateFeedback`、`FormValidateScope` |
| [16.3 提交与重置](../controls/forms/submit-and-reset.md) | Form | Desktop · `SubmitButton`、`ResetButton` |

## 文本与图像

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [17.1 文本](../controls/text-and-images/text.md) | 见正文 | Desktop · `TextBlock`、`SelectableTextBlock`、`HighlightableTextBlock`、`HyperLinkTextBlock` |
| [17.2 长文本](../controls/text-and-images/long-text.md) | 见正文 | Desktop · `MarqueeLabel`、`OverflowTip` |
| [17.3 图标](../controls/text-and-images/icons.md) | Icon | Controls · `IconPresenter`、`IconTemplate`、`IconTemplatePresenter`<br>Icons · `AntDesignIcon`、`AntDesignIconProvider` |
| [17.4 异步图像](../controls/text-and-images/async-image.md) | ImagePreviewer | Controls · `AsyncImage` |
| [17.5 图片预览](../controls/text-and-images/image-preview.md) | ImagePreviewer | Desktop · `ImagePreviewer`、`ImageGroupPreviewer`<br>Shared · `ImagePreviewItem`、`ImageSwitchMode` |
| [17.6 头像](../controls/text-and-images/avatar.md) | Avatar | Controls · `Avatar`<br>Desktop · `AvatarGroup` |
| [17.7 二维码与水印](../controls/text-and-images/qr-and-watermark.md) | QRCode · Watermark | Controls · `Watermark`、`ImageGlyph`、`TextGlyph`<br>Desktop · `QRCode` |
| [17.8 文本动效](../controls/text-and-images/text-motion.md) | TextEffects | Controls · `TextReveal`、`TextMorph`、`TextShimmer` |

## 内容展示

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [18.1 卡片与分组框](../controls/content-display/card-and-group-box.md) | Card · GroupBox | Desktop · `Card`、`GroupBox`、`CardActionButton`、`CardGridContent`、`CardGridItem`、`CardMetaContent`、`CardTabsContent` |
| [18.2 描述列表](../controls/content-display/descriptions.md) | Descriptions | Desktop · `Descriptions`、`DescriptionItem`、`DescriptionItems` |
| [18.3 展开与折叠](../controls/content-display/expand-and-collapse.md) | Expander · Collapse | Desktop · `Expander`、`Collapse`、`CollapseItem` |
| [18.4 标签](../controls/content-display/tag.md) | Tag | Desktop · `Tag`、`CheckableTag`、`CheckableTagGroup` |
| [18.5 徽标](../controls/content-display/badge.md) | Badge | Desktop · `CountBadge`、`DotBadge`、`RibbonBadge` |
| [18.6 统计值](../controls/content-display/statistic.md) | Statistic | Desktop · `Statistic`、`StatisticCountUp`、`TimerStatistic` |
| [18.7 轮播](../controls/content-display/carousel.md) | Carousel | Desktop · `Carousel`、`CarouselPage`、`CarouselNavButton` |
| [18.8 时间线](../controls/content-display/timeline.md) | Timeline | Desktop · `Timeline`、`TimelineItem` |
| [18.9 边框动效](../controls/content-display/border-beam.md) | BorderBeam | Desktop · `BorderBeam`、`BorderBeamColorStop`<br>Controls · `DashedBorder`、`PixelAlignedBorder` |

## 列表与树

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [19.1 选择列表](../controls/lists-and-trees/list-box.md) | List | Desktop · `ListBox`、`ListBoxItem` |
| [19.2 内容列表](../controls/lists-and-trees/list-view.md) | List | Desktop · `ListView`、`ListViewItem`<br>Shared · `IListCollectionView`、`IEditableListCollectionView`、`IPagedListCollectionView` |
| [19.3 树视图](../controls/lists-and-trees/tree-view.md) | TreeView | Desktop · `TreeView`、`BindableTreeItemNode`、`TreeViewItem`、`TreeViewItemDecoration`、`TreeViewItemLoadedEventArgs` |
| [19.4 树与浮层](../controls/lists-and-trees/floatable-tree-view.md) | TreeView | Desktop · `FloatableTreeView` |

## 数据表格

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [20.1 基础表格](../controls/data-grid/basic.md) | DataGrid | DataGrid · `DataGrid`、`DataGridLocalSource`、`DataGridLocalSource<T>` |
| [20.2 列与表头](../controls/data-grid/columns-and-headers.md) | DataGrid | DataGrid · `DataGridTextColumn`、`DataGridNumericColumn`、`DataGridTemplateColumn`、`DataGridCheckBoxColumn`、`DataGridColumnGroupItem`、`DataGridOperationColumn` |
| [20.3 查询](../controls/data-grid/query.md) | DataGrid | DataGrid · `DataGridQuery` |
| [20.4 选择与导航](../controls/data-grid/selection-and-navigation.md) | DataGrid | DataGrid · `DataGridSelectionColumn` |
| [20.5 行编辑](../controls/data-grid/row-editing.md) | DataGrid | DataGrid · `IDataGridEditableSource` |
| [20.6 行详情与顺序](../controls/data-grid/row-details-and-order.md) | DataGrid | DataGrid · `DataGridDetailExpanderColumn`、`DataGridRowReorderColumn` |
| [20.7 远端数据源](../controls/data-grid/remote-source.md) | DataGrid | DataGrid · `IDataGridSource` |
| [20.8 表格外观](../controls/data-grid/appearance.md) | DataGrid | DataGrid · `DataGridCell`、`DataGridCellsPresenter`、`DataGridColumnHeadersPresenter`、`DataGridDetailsPresenter`、`DataGridGroupColumnHeadersPresenter`、`DataGridRow`、`DataGridRowGroupHeader`、`DataGridRowHeader`、`DataGridRowsPresenter`、`DataGridFrozenGrid` |

## 加载与反馈

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [21.1 加载与占位](../controls/loading-and-feedback/loading-and-skeleton.md) | Spin · Skeleton | Desktop · `Spin`、`Skeleton`、`SkeletonAvatar`、`SkeletonButton`、`SkeletonImage`、`SkeletonInput`、`SkeletonLine`、`SkeletonNode`、`SkeletonParagraph`、`SkeletonTitle`、`SpinIndicator` |
| [21.2 进度](../controls/loading-and-feedback/progress.md) | ProgressBar | Desktop · `ProgressBar`、`StepsProgressBar`、`CircleProgress`、`DashboardProgress` |
| [21.3 空状态与结果](../controls/loading-and-feedback/empty-and-result.md) | Empty · Result | Desktop · `Empty`、`Result` |
| [21.4 页内警告](../controls/loading-and-feedback/alert.md) | Alert | Desktop · `Alert` |
| [21.5 即时消息与通知](../controls/loading-and-feedback/message-and-notification.md) | Message · Notification | Desktop · `Message`、`Notification`、`IMessage`、`INotification`、`WindowMessageManager`、`WindowNotificationManager`、`MessageCard`、`NotificationCard` |
| [21.6 操作引导](../controls/loading-and-feedback/tour.md) | Tour | Desktop · `Tour`、`DefaultTourIndicator`、`TextTourIndicator`、`TourStep` |

## 浮层与对话框

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [22.1 工具提示](../controls/overlays-and-dialogs/tooltip.md) | Tooltip | Desktop · `ToolTip` |
| [22.2 基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) | InfoFlyout | Desktop · `Popup`、`FlyoutHost`、`Flyout`、`ArrowDecoratedBox`、`FlyoutPresenter`<br>Controls · `ArrowIndicator` |
| [22.3 菜单与树浮层](../controls/overlays-and-dialogs/menu-and-tree-flyouts.md) | Menu · TreeView | Desktop · `MenuFlyout`、`TreeViewFlyout`、`MenuFlyoutPresenter`、`TreeViewFlyoutPresenter` |
| [22.4 气泡确认](../controls/overlays-and-dialogs/popup-confirm.md) | PopupConfirm | Desktop · `PopupConfirm` |
| [22.5 抽屉](../controls/overlays-and-dialogs/drawer.md) | Drawer | Desktop · `Drawer` |
| [22.6 对话框与消息框](../controls/overlays-and-dialogs/dialog-and-message-box.md) | Modal | Desktop · `Dialog`、`MessageBox`、`DialogButton`、`DialogButtonBox`、`DialogResult`、`DialogStandardButton`、`MessageBoxKind` |

## 桌面窗口

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [23.1 窗口与标题栏](../controls/desktop-windows/window-and-title-bar.md) | Window | Desktop · `Window`、`WindowTitleBar`、`WindowTitleBarButton`、`WindowTitleBarToggleButton`、`MacStandardWindowButtons` |
| [23.2 启动屏](../controls/desktop-windows/splash.md) | Splash | Controls · `Splash`、`SplashWindow`、`SplashDefaultTheme`、`SplashProgressBar` |
| [23.3 ReactiveUI 窗口](../controls/desktop-windows/reactive-window.md) | Window | Desktop · `ReactiveWindow<TViewModel>` |

## 启动与注册

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [4.3 包注册](../fundamentals/startup-and-registration.md) | 见正文 | Extras · `ExtrasThemeManagerBuilderExtensions` |

## 布局与输入

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [6.2 视口与偏移](../fundamentals/layout-and-input.md#62-视口与偏移) | 见正文 | Controls · `ContentViewport` |

## 控件树与宿主

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [7.4 挂载与卸载](../fundamentals/control-tree-and-hosts.md) | 见正文 | Controls · `ScopeAwareAdornerLayer`、`ScopeAwareOverlayLayer`、`ScopeAwareOverlayLayerPanel` |

## 令牌与局部主题

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [25.3 局部主题](../theming-and-localization/tokens-and-scoped-theming.md) | 见正文 | Core · `ThemeConfigProvider` |

## 动效与过渡

| 主讲节 | Gallery | 类型与程序集 |
| --- | --- | --- |
| [27.1 状态过渡](../theming-and-localization/motion-and-transitions.md) | 见正文 | Core · `FadeInMotion`、`FadeOutMotion` |
