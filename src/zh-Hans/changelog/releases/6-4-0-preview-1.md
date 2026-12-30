---
title: AtomUI 6.4.0-preview.1 · 自适应布局与控件 API 迁移
---

从 [6.3.5](./6-3-5.md) 升级 · 2026-12-20（北京时间） · Avalonia `12.2.2`

预览版 · 运行库提供 `net8.0`、`net10.0` 和 `net11.0` 资产

[迁移指南](../guides/6-4-0-preview-1.md) · [API 变更清单](../api/6-4-0-preview-1.md) · [程序集与兼容性对照](../api/assemblies.md) · [English](https://github.com/AtomUI/AtomUI/blob/v6.4.1/docs/releases/6.4.0-preview.1-api-changes.md)

## 先确定升级范围

**这是预览版。** 从 6.3.5 升级时，最先影响已有应用的是控件成员、编译主题与旧插件的二进制兼容性。可以按旧名称查找，也可以直接进入[上传与表单](#上传与表单)、[表格与分页](#表格列表和分页)或[弹层与对话框](#窗口弹层和操作结果)。

> [!IMPORTANT]
> 本版与 6.3.5 存在二进制不兼容。先确认自建控件、模板、静态语言包和插件都能取得对应源码或兼容版本。只替换运行库可能在加载旧程序集或编译型 AXAML 时失败。[逐程序集变化](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api/overview.md)

### 新特性与功能改进

- **自适应布局**　`AdaptiveLayout` 按宿主宽度分配空间。`AdaptivePane` 可先切换紧凑内容再收起。`RestoreDelta` 为恢复留出余量，`FocusFallback` 把焦点交给仍可用的控件。[720、504、400 DIP 宽度对照](../../controls/layout-containers/breakpoints.md)
- **表单和上传**　文件进入队列与传输结束分开报告，每次重试有自己的结果。日期可以保留已确认的一端，数字编辑器能分开保存输入原文和数值。
- **查询和选择**　迟到的查询结果不再替换当前候选。树节点重挂后更新父子关系与勾选快照。DataGrid 同步筛选值和列状态，列表换源、穿梭移动时更稳定地保留选择。
- **结构与布局**　`Descriptions.ItemsSource` 接收 `IEnumerable`，字段通过 `LabelBinding` 和 `ContentBinding` 映射。瀑布流的 `LayoutChanged` 可能合并多轮变化，在回调里读取最新快照。
- **布局与资源释放**　macOS 实时缩放时标题栏按钮保持对齐，Windows 10 顶部边框得到修正。树失去指针捕获或离开窗口后释放拖动预览。复用页签和按钮内容时释放旧宿主，Windows 空闲时停止渲染回调。

### 旧故障是否已修复

<!-- docskit:table stack -->

| 6.3.5 应用里观察到的现象 | 本版可以复验的结果 |
| --- | --- |
| 从固定亮色切为跟随系统，再切系统外观，窗口仍是亮色 | 主题跟随新外观变化，无需重启（[#567](https://github.com/AtomUI/AtomUI/issues/567)） |
| 菜单打开时移除锚点可能崩溃，锚定弹层可能遮挡标题栏 | 在当前窗口移除锚点后界面仍可操作（[#569](https://github.com/AtomUI/AtomUI/issues/569)） |
| 长查询末端光标不可见，尾部按钮紧挨输入文字 | SearchEdit 保持光标可见，TextBox 留出尾部间距（[#571](https://github.com/AtomUI/AtomUI/issues/571)、[#572](https://github.com/AtomUI/AtomUI/issues/572)） |
| 使用内容模板的页签与缓存父页面共用视图模型时可能崩溃 | `TabControl` 与 `CardTabControl` 切回缓存页仍能呈现内容（[#573](https://github.com/AtomUI/AtomUI/issues/573)） |

此外，Ant Design 的滑块轨道和把手、PrimeNG Aura 的面板间距及展开内容对齐得到修正。Gallery 恢复桌面任务栏标题并采用共享图标（[#559](https://github.com/AtomUI/AtomUI/issues/559)、[#560](https://github.com/AtomUI/AtomUI/issues/560)）。

## 按现有代码定位改动

### 主题、主键与异步结果

<!-- docskit:table stack -->

| 在 6.3.5 中查找 | 迁到预览版 |
| --- | --- |
| `SharedTokenKind`、`*TokenKind` | 改为 `SharedTokenKey`、控件的 `*TokenKey`。重新生成主题资源。含种子回调的选择通过 `IThemeManager.ResolveSelection` 解析，自定义管理器也要实现该方法。[局部主题](../../theming-and-localization/tokens-and-scoped-theming.md) |
| `Dimension` 的比值 | 同单位尺寸相除返回 double。先换算单位，避免把非有限值传给尺寸属性 |
| `NavNodeKey`、`NavNode.Children.Add` | 键改用 `EntityKey`。没有键用 `EntityKey?` 的 null 表达，空字符串仍是有效键。修改 `Entries`，自定义节点用 `SetParentNode` 处理挂接和移除。[导航菜单](../../controls/navigation/nav-menu.md) |
| `AsyncLoadOutcome` 对象初始化器 | 分别调用 `Successful`、`Fault`、`Cancel`、`Timeout` 或 `Skip`。只把当前请求的成功结果应用到视图 |
| `IsInteractionEffectEnabled` | 改为 `IsVisualFeedbackEnabled`。文本重播从 `RepeatOnViewportEntry` 改为 `IsViewportReplayEnabled`。若从 6.3.0 直升，旧 `IsWaveSpiritEnabled` 可直接迁到该属性 |

### 上传与表单

以前的 `BatchCompleted`、`UploadBatchCompletedEventArgs` 改为 `AdmissionCompleted`、`UploadAdmissionResult`。`AutoUpload` 改为 `IsAutoUploadEnabled`。从关闭切回开启不会自动调度已经加入的文件。

以下是手动上传处理器的主体。`upload` 为已挂载且设置了传输器的 `Upload`，`files` 是非空的 `IEnumerable<UploadFileInfo>`。在 UI 线程的 `async Task<bool>` 方法中使用，导入 `AtomUI.Controls`、`AtomUI.Desktop.Controls` 和 `System.Collections.Generic`。

```csharp
upload.IsAutoUploadEnabled = false;
var admission = await upload.AddFilesAsync(files);
if (admission.Status != UploadBatchStatus.Completed ||
    admission.RejectedItems.Count > 0 || admission.AcceptedFiles.Count == 0)
    return false;

foreach (var file in admission.AcceptedFiles)
{
    var attempt = await upload.UploadAsync(file);
    if (attempt.Status != UploadAttemptStatus.Succeeded)
        return false;
}
return true;
```

这是“全部准入才开始，首个失败即停”的策略。已成功的文件不会自动回滚。重试时传入原文件，分别保留两次 `UploadAttemptResult`。若同时订阅准入事件，不要再把返回值累加到同一份计数。[上传任务](../../controls/file-upload/upload-tasks.md)

表单的 `ShouldValidateHiddenItems` 改用 `ValidateScope`。默认 `VisibleOnly`，单项用 `IsValidatedWhenHidden` 覆盖。迁移 `IsHideItemLabel` 时必须反转布尔值，旧 True 对应 `IsLabelVisible="False"`。纯说明行用 `IsValueItem="False"`，警告规则将 `WarningOnly` 改为 `IsWarningOnly`。用隐藏地址字段分别验证报告和实际提交的值。[字段校验](../../controls/forms/validation.md)

### 文本、数字、颜色和时间

<!-- docskit:table stack -->

| 旧用法 | 修改及需要保留的行为 |
| --- | --- |
| `IsAllowClear`、`IsEnableRevealButton` | 编辑器用 `IsClearButtonEnabled` 和 `IsRevealButtonEnabled`，同步改属性字段和样式。`Rate.IsAllowClear` 保留。颜色控件的 `IsClearEnabled` 也迁到 `IsClearButtonEnabled`。[输入框](../../controls/text-and-numeric-input/text-input.md) |
| `ContentLeftAddOn`、`ContentRightAddOn`、`Lines`、`SearchButtonText` | 分别用 `InnerLeftContent`、`InnerRightContent`、`PreferredLines`、`SearchButtonContent`。验证码先设 Length，再给 Text。`Formatter` 拆成 `InputFormatter` 和 `TextFormatter` |
| `NumericUpDown` 编辑时保存中间文字 | 原文绑定 `StringValue`，数值绑定 `Value`。旧 `IsShowHandle` 和 `IsHandleFloatable` 改为 `IsButtonSpinnerVisible` 和 `IsButtonSpinnerFloatable` |
| `ColorSpectrumComponents` 和附加格式化器 | 光谱配置用 `SpectrumAxes`，格式化器改用实例属性 `TextFormatter`。只读渐变展示显式绑定 OneWay |
| `RangeStartSelectedDate`、`RangeEndSelectedDate`、两端默认值 | 已选与默认区间分别绑定 `SelectedRange` 和 `DefaultRange`。日期为 `DateTimeRange?`，任一端可空。时间为 `TimeRange?`，只有两端都存在才有值。单个时刻从 `TimeSpan?` 改成 `TimeOnly?`。[日期](../../controls/date-and-time/date-picker.md) · [时间](../../controls/date-and-time/time-picker.md) |

在查询视图中把原先两条日期绑定合成一条。`Dates` 是已有的 `RangeDatePicker`。在同一个回调中读取一次范围，分别处理空起点和空终点。下例允许开放区间。

```csharp
var range = Dates.SelectedRange;
var start = range?.Start;
var end = range?.End;
```

面板关闭入口从 `ClosePickerFlyout` 改为 `ClosePicker`，锚点间距从 `RangeMarginToAnchor` 改为选择器的 `PopupMarginToAnchor`。只清除一个端点用 `ClearEndpoint`，整段清除用 `Clear`。若业务必须两端齐全，在调用查询前检查 `start` 与 `end`，不要将缺省日期写成当天。

### 候选、选择和树

- `AutoComplete.DefaultValue` 改为 `Value`，`AsyncLoadDebounce` 改为 `QueryDelay`。用 `MinQueryLength` 和 `QueryTimeout` 控制请求。`CandidateSelectedItem`、`CandidateSelectedIndex` 对应 `ActiveItem`、`ActiveIndex`，高亮不等于提交。`Select` 用 `IsSearchClearedOnSelect`。`Mentions` 在 `Populating` 中调用 `SetOptions`。[候选提交](../../controls/text-and-numeric-input/auto-complete.md)
- `TreeSelect` 的 `IsShowTreeLine`、`TreeDefaultExpandedPaths` 改为 `IsShowLine`、`DefaultExpandedPaths`。级联选择绑定 `IEnumerable<ICascaderOption>`，节点脱离时 `SetParentNode` 要接受 null。
- `TreeView` 的 `CheckedSubTree`、`UnCheckedSubTree` 改为 `SetSubtreeChecked(node, true)`、`SetSubtreeChecked(node, false)`。`CheckedItems` 交给可增删集合。`ITreeItemNode.UpdateParentNode` 改为 `SetParentNode`。自定义穿梭视图按需实现 `IPagedTransferView` 和 `IRemovableTransferView`，修改选项用 `SelectedKeys`。
- `ComboBox` 区分 `SelectionCommitted` 与 `SelectionChanged`。`CheckBoxGroup` 使用 `PART_ItemsPresenter`，将 `CheckedItems` 设为 null 会清空选择。单选组绑定 `CheckedItem`。选项按钮组把 `OptionCheckedChanged` 与 `CheckedOption` 替换为 `OptionChecked` 和 `OptionCheckedEventArgs.Option`。

### 表格、列表和分页

<!-- docskit:table stack -->

| 旧入口 | 预览版写法 |
| --- | --- |
| `AutoGenerateColumns`、`CanUserSortColumns`、列的 `CanUserSort` | 表格改用 `IsColumnAutoGenerationEnabled`、`IsUserColumnSortingEnabled`，列改用 `IsUserSortingEnabled` |
| `OnFilter`、直接更改 `FilterValues` | 改为 `FilterEvaluator` 和 `SetFilter`，事件参数用 `DataGridColumnFilterEventArgs`。冻结数量在表格上设 `LeftFrozenColumnCount` 和 `RightFrozenColumnCount`，列上读 `FrozenPosition`。[表格查询](../../controls/data-grid/query.md) |
| `ListView.IsSelectable`、`PrepareListBoxItem` | 用 `SelectionAccess` 选择权限。ListView 在 `OnItemPrepared` 和 `OnItemClearing` 维护行状态。ListBox 重写 `PrepareContainerForItemOverride` 并调用基类。索引换算用 `TryGetSourceIndex` 和 `TryGetViewIndex`。[内容列表](../../controls/lists-and-trees/list-view.md) |
| `IsShowTotalInfo`、靠初始化事件查第一页 | 改为 `IsTotalInfoVisible`。先显式执行一次查询，`CurrentPageChanged` 只处理后续变化。显示范围 `RangeStart` 从 1 开始。[分页](../../controls/navigation/pagination.md) |

### 窗口、弹层和操作结果

- `ShouldUseOverlayPopup` 改为在所属控件上选择 `PopupHostMode`，`Popup.RequestedPlacement` 改为 `Placement`。需要箭头避让和翻转通知时用 `PopupPlacementStrategy.Enhanced`。窗口框架层模板使用 `IDataTemplate`，保留实际层数据。[弹层](../../controls/overlays-and-dialogs/popups-and-flyouts.md)
- `PushOffsetPercent` 改为 `PushDistance`，例如 0.18 写作 `18%`。`IsShowMask` 改为 `IsMaskVisible`，遮罩关闭和关闭按钮分别由 `IsMaskDismissEnabled`、`IsCloseButtonVisible` 控制。`FlyoutHost.Trigger` 改为 `TriggerType`，等 `Closed` 后再开新会话。气泡确认的 `ConfirmContent` 改为 `Description`。[抽屉](../../controls/overlays-and-dialogs/drawer.md)
- `DialogStandardButtons` 改成组合 `DialogStandardButton` 标志，以 `DefaultStandardButton`、`EscapeStandardButton` 选择按键动作。`MessageBoxStyle` 的使用处从 `Style` 改为 `Type`，类型为 `MessageBoxKind`。区分 `Accept`、`Reject` 与关闭结果。[对话框](../../controls/overlays-and-dialogs/dialog-and-message-box.md)
- `IsPauseOnHover` 迁到 `HoverPauseMode`，调用 `Close()` 关闭通知。`Tour.IsDisabledInteraction` 改为 `IsInteractive` 时 **取反**，旧 True 对应新 False。`IsScrollIntoView` 改为 `IsAutoScrollEnabled`。完成业务用 `Finished`，清理用 `Closed`。[通知](../../controls/loading-and-feedback/message-and-notification.md)

下面的例子保留“确定”和“取消”两个动作，并使引导期间的目标不可交互。在视图代码中导入 `AtomUI.Desktop.Controls`，将 `options` 传给消息框的打开方法，并在 `tour` 中添加关联目标的引导步骤。

```csharp
var options = new MessageBoxOptions
{
    Type = MessageBoxKind.Confirm,
    StandardButtons = DialogStandardButton.Ok | DialogStandardButton.Cancel
};
var tour = new Tour { IsInteractive = false };
```

### 模板与展示控件

<!-- docskit:table stack -->

| 领域 | 迁移动作 |
| --- | --- |
| 按钮与徽标 | `UnCheckedIcon`、`IconOnyPadding` 改为 `UncheckedIcon`、`IconOnlyPadding`。虚线按钮用 `Variant="Dashed"`。徽标设置 `IsBadgeVisible`，实际显示读取 `IsEffectiveBadgeVisible`。悬浮链接的 `Href` 改为 `NavigateUri` |
| 滑块、进度和评分 | `DisabledHandles`、`IsDraggableTrack` 改为 `DisabledHandleIndices`、`IsRangeDragEnabled`。`DragValueUpdateMode` 的 Continuous 在拖动时更新，OnRelease 仅正常松开才提交，Manual 只报告候选值。`TrailColor`、`ChunkHeight`、`StepsStrokeBrush` 改为 `RailBrush`、`StrokeThickness`、`StepBrushes`。评分 null 表示未选，0 表示零分。[进度](../../controls/loading-and-feedback/progress.md) |
| 开关、标签和空态 | `OnContentOffset`、`OffContentOffset` 只读。`Tag` 用 `IsClosable` 与 `CloseIconTemplate`。Empty 纯文本模式清空 `PresetImage`，Result 需留白时配置 `ExtraMargin` |
| 卡片与容器 | 卡片网格用 `Grid.Row`、`Grid.Column` 及跨度附加属性。`CompactSpaceSize` 改为 `GridLength`。折叠控件用 `StyleVariant` 代替 `IsBorderless` 与 `IsGhostStyle`，分隔线用 `TitleEdgeDistance` 代替 `OrientationMargin`，`VerticalMarginBlock` 拆为 `TopInset` 和 `BottomInset` |
| 页签与导航 | `TabAlignmentCenter` 改为 `TabStripAlignment`。`ItemTemplate` 渲染标题，`ContentTemplate` 渲染内容。滚动条用 `AllowAutoHide`，从局部模板定位 `PART_Track` 和 `PART_Thumb` |
| 文本与图像 | `HighlightWords`、`HighlightStrategy` 改为 `HighlightText`、`HighlightMode`。`MoveSpeed` 改为每秒 DIP 的 `ScrollSpeed`，`CycleSpace` 改为 `RepeatSpacing`。链接文字改用 `HyperLinkTextBlock.Content`。`ImagePreviewItem` 与 `ImageSwitchMode` 位于 `AtomUI.Controls`。二维码用 `CodeBrush`、`IconBackground` 代替 `Color`、`IconBgColor`。[长文本](../../controls/text-and-images/long-text.md) |
| 选择指示和展开状态 | `Segmented` 用 `IndicatorBackground`、`IndicatorBorderBrush` 和 `IndicatorCornerRadius` 定制滑块。`IsExpandIconVisible` 决定折叠控件的图标可见性 |
| 表现层与滚动 | GroupBox 的 `PART_HeaderContent` 改用 Border，`PART_Frame` 改用 DockPanel。移除对 `UpdateIsExpandedState` 的重写，检查滚动条自动隐藏与键盘焦点 |
| 时间线、统计和轮播 | `Pending` 改为 `PendingContent`，待处理项不计入 `ItemCount`。`RefreshDuration` 改为毫秒单位的 `RefreshInterval`。轮播模板保留 `PART_ItemsPresenter`，骨架用 `IsShimmerEnabled` 替换 `IsActive`，行宽改用 `IReadOnlyList<Dimension>` |

## 重建与发布

统一项目和集中版本文件中的 Avalonia 12.2.2、AtomUI 控件、设计语言取值包、翻译包和生成器。独立字体仍为 6.3.2。自建 Gallery 的 `AtomUI.Toolkits.GalleryBase` 与生成器需迁到 `AtomUI.GalleryKit.Desktop` 和 `AtomUI.GalleryKit.Desktop.Generator`，先向独立包源核对可用性，普通应用不用引入。已有语言包项目手动更新生成器。`dotnet new atomui-language-pack` 使用 `AtomUI.LanguagePack.Template` 的包版本作为默认生成器版本，明确指定其他版本用 `--atomUIVersion`。[安装与注册](../../appendices/packages-and-registration.md)

重新生成登记数据、编译主题和 AXAML，再重编译插件和应用。Browser 整套重新发布静态资源，确认 `AtomUI.Native.lib.module.js` 与 WASM 来自同一构建。裁剪或 NativeAOT 要重新发布到实际 RID。保留旧发布目录和原格式数据。[转换与回退](../../extensions-and-deployment/migration-and-compatibility.md)

## 在应用中回验

1. 把[自适应布局](../../controls/layout-containers/breakpoints.md)从 720 缩到 504、400，再恢复。紧凑入口应出现、收起、恢复，主区编辑状态不丢。
2. 在[订单查询](../../order-workbench/order-query.md)只填写开始日，清空后翻页。确认初始查询只有一次，行键与订单一致。打开编辑抽屉，先取消、再保存。最后分别试一次取消删除和确认删除。
3. 让一份已获准文件上传失败，重试后核对两次传输结果。隐藏一个必填字段，分别验证默认校验和显式参与校验。
4. 打开共享视图模型的缓存页签，切换后返回。另在菜单打开时移除锚点。两个场景都应能继续操作。最后从固定亮色切到跟随系统，再改变系统明暗。

## 版本依据

[发行日志](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/CHANGELOG.zh-CN.md#640-preview1) · [框架迁移原文](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md) · [桌面控件包](https://www.nuget.org/packages/AtomUI.Desktop.Controls/6.4.0-preview.1) · [包内提交 30eb16d1b](https://github.com/AtomUI/AtomUI/commit/30eb16d1bfcbda37ad285b98356d87fb1c86ced3) · [Upload.cs](https://github.com/AtomUI/AtomUI/blob/30eb16d1bfcbda37ad285b98356d87fb1c86ced3/src/AtomUI.Desktop.Controls/Upload/Upload.cs)

上一个正式版 [6.3.5](./6-3-5.md) · [变更日志](../index.md) · 下一预览版 [6.4.0-preview.2](./6-4-0-preview-2.md)
