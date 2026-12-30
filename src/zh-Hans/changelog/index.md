---
title: 变更日志
---

![变更日志](./images/changelog.webp)

<!-- docskit:heading section -->

## [6.4.1](./releases/6-4-1.md)　2026-12-28

本版改进了小窗口中的弹层显示，修复了日期和时间选择器首次打开时部分样式失效的问题。

<!-- docskit:heading notice -->

### 升级须知

从 6.4.0 升级时，使用内置控件和默认模板的应用通常无需修改源码。**请重新编译应用、控件库和 AXAML**。从 6.3.5 或 6.4.0 预览版升级时，请先核对 [6.4.0 的迁移步骤](./guides/6-4-0.md)。

1. **[注册类型](./guides/6-4-1.md#生成的注册类型)**　生成的 `ControlPackageGroup_*` 类型名已更改。重新生成注册代码，重建主题包和插件。裁剪或 NativeAOT 应用需重新发布。
2. **[自定义控件](./guides/6-4-1.md#生成语义部件样式)**　每条 `SelectorRoute` 最多允许一次 `>>`，否则会触发 `ATOMUIGEN027`。直接逻辑子级用 `>`，模板父子关系用 `/template/`。
3. **[表格模板](./guides/6-4-1.md#datagrid-模板和嵌套表格)**　列头已移除 `PART_ContentFrame` 和 `PART_FocusVisual`，请改用 `DataGridHeaderCellStyle` 定制外观。行模板中的 `PART_DropBeforeIndicator` 和 `PART_DropAfterIndicator` 已合并为 `PART_DropIndicator`。
4. **[嵌套表格](./guides/6-4-1.md#datagrid-模板和嵌套表格)**　外层 DataGrid 的行、单元格和分页样式不再影响行详情中的嵌套表格。需要相同外观时，请给内层表格单独设置样式。
5. **[标签样式](./guides/6-4-1.md#标签弹层与表单标记)**　Select、TreeSelect 和 Cascader 的标签样式只匹配所属面板。替换模板时，请在普通和溢出标签面板上保留 `semantic-scope-tag-panel`。
6. **[表单标记](./guides/6-4-1.md#标签弹层与表单标记)**　FormItem 的必填和可选标记共用 `MarkText` 与 `CustomMarkPresenter`。请更新引用旧节点的选择器。
7. **[窗口断点](./guides/6-4-1.md#窗口断点)**　自定义 Window 模板中，`PART_MediaQueryIndicator` 必须是 `PART_GlobalQueryContainer` 的直接子级，才能按可用宽度更新断点。

[完整迁移指南](./guides/6-4-1.md) · [API 变更清单](./api/6-4-1.md)

<!-- docskit:heading improve -->

### 功能改进

1. 日期及范围选择器会根据输入框上方或下方的可用空间调整弹层高度。窗口较矮时，可以滚动查看日历，原有行距和底部操作按钮均保留。
2. 气泡确认框（PopupConfirm）的长标题和说明可滚动查看，确认和取消按钮保持可见。
3. DataGrid 的树形筛选列表支持纵向滚动，筛选项较多时也能查看最后一项。
4. 调整窗口大小时，自动完成框（AutoComplete）的建议列表随之调整高度，避免遮挡输入框或标题栏。[#587](https://github.com/AtomUI/AtomUI/issues/587)

<!-- docskit:heading performance -->

### 性能改进

1. 精简 DataGrid 的行和单元格模板，单元格模板由 7 个节点减至 3 个。
2. 减少语义部件样式匹配和窗口断点监听的开销。
3. 图片缓存按 `EncodedMemoryCacheEntries` 限制快照数量，及时释放空闲缓存分区的跟踪记录。

<!-- docskit:heading fix -->

### 问题修复

1. 禁用滚动条自动隐藏后，即使内容缩短至无需滚动，轨道仍保留主题指定的厚度，避免相邻控件移位。[#586](https://github.com/AtomUI/AtomUI/issues/586)
2. ComboBox 关闭下拉框时，不再将焦点移回正在卸载的编辑器。
3. 修复 DatePicker、TimePicker 及其范围选择器首次打开弹层时部分自定义样式未生效的问题。
4. 修复日期选择器的弹层内容样式误用于操作按钮内容的问题。
5. 修复在 macOS Arm64 以外的主机上发布 .NET 8 桌面 NativeAOT 应用时可能出现的 `ATOMUIREG008` 错误。

<!-- docskit:heading section -->

## [6.4.0](./releases/6-4-0.md)　2026-12-24

新增自适应布局、日期多选和批量输入选项。表格可以整页展开明细，页签支持批量关闭。本版包含两次预览版的变化。

<!-- docskit:heading notice -->

### 升级须知

**从 6.3.5 升级涉及 API 和二进制不兼容。** 请将 Avalonia 更新到 12.2.2，重新编译应用、控件扩展和 AXAML，无需安装中间预览版。使用预览版的项目可按[当前版本](./guides/6-4-0.md)选择剩余步骤。

**包、主题与扩展**

1. **[依赖](./guides/6-4-0.md#从-635-升级)**　将控件、主题、语言包和生成器统一到 6.4.0，独立字体包保持 6.3.2。自建 Gallery 的项目改用独立的 GalleryKit 包。
2. **[主题键](./guides/6-4-0.md#主题与扩展)**　将 `SharedTokenKind` 等旧枚举迁移到 `SharedTokenKey` 等资源键。保存过整数键的项目应先按旧枚举还原名称，再重新生成主题分组。
3. **[主题管理与键值](./guides/6-4-0-preview-1.md#主题与共享类型)**　自定义 `IThemeManager` 须实现 `ResolveSelection`。用 `EntityKey?` 表示缺失的键，空字符串是有效键。
4. **[生成代码](./guides/6-4-0.md#生成代码的可空标注)**　重新生成控件库、设计语言和规则包。复核资源键、注册方法和[图标目录](./guides/6-4-0.md#图标签名)的可空标注，更新自定义重写和 API 基线。

**输入、校验与上传**

1. **[上传结果](./guides/6-4-0.md#上传与校验)**　`BatchCompleted` 改为 `AdmissionCompleted`，事件结果改用 `UploadAdmissionResult`。文件获准入队后仍可能上传失败，请单独检查每次传输的结果。
2. **[目录上传](./guides/6-4-0.md#目录上传)**　`DisplayName` 可包含相对路径。只取文件名时使用 `Name`，处理拒绝原因时补充 `InvalidRelativePath` 分支。
3. **[日期与时间](./guides/6-4-0.md#输入与范围)**　将起止两端的绑定合并为 `SelectedRange` 和 `DefaultRange`。单个时刻的类型由 `TimeSpan?` 改为 `TimeOnly?`。
4. **[清空与显密](./guides/6-4-0-preview-1.md#编辑器与范围)**　文本输入框和选择器改用 `IsClearButtonEnabled`，密码显示按钮改用 `IsRevealButtonEnabled`。评分控件仍使用 `Rate.IsAllowClear`。
5. **[附加内容](./guides/6-4-0-preview-1.md#按钮与指示器)**　已移除 `IAddOnDecoratedBox` 接口。请直接在输入控件上设置附加内容，内部前后缀使用 `InnerLeftContent` 和 `InnerRightContent`。
6. **[数值与颜色](./guides/6-4-0-preview-1.md#编辑器与范围)**　NumericUpDown 通过 `StringValue` 保留编辑原文。ColorPicker 将 `ColorSpectrumComponents` 改为 `SpectrumAxes`，格式化器改用实例属性 `TextFormatter`。
7. **[表单尺寸和焦点](./guides/6-4-0.md#表单与键盘输入)**　输入控件自身设置的尺寸优先于表单设置。空白标签不再占位。清空按钮进入 Tab 顺序，请复核依赖固定焦点顺序的操作。
8. **[隐藏字段](./guides/6-4-0-preview-1.md#上传与校验)**　隐藏字段默认不参与校验。用 `ValidateScope` 和 `IsValidatedWhenHidden` 替代 `ShouldValidateHiddenItems`。将 `IsHideItemLabel` 改为 `IsLabelVisible` 时需将布尔值取反。

**选择、列表与表格**

1. **[候选与提交](./guides/6-4-0-preview-1.md#选择与树)**　自动完成框用 `ActiveItem` 表示当前候选，通过 `Committed` 和 `Canceled` 区分提交与取消。
2. **[树节点勾选](./guides/6-4-0.md#选择与树)**　TreeView 移除 `CheckedSubTree` 和 `UnCheckedSubTree`，改用 `SetSubtreeChecked(item, true)` 或 `SetSubtreeChecked(item, false)`。请为 `CheckedItems` 提供可增删的集合。
3. **[选择路径](./guides/6-4-0.md#选择路径)**　树路径先匹配同级节点的 `ItemKey`，再按值查找。取消分支中的一个子项时，级联选择器保留其他已勾选的同级项。
4. **[列表容器](./guides/6-4-0-preview-1.md#列表与表格)**　自定义 ListView 改用 `OnItemPrepared` 和 `OnItemClearing`。自定义 ListBox 改为重写 `PrepareContainerForItemOverride`，并调用基类实现。
5. **[筛选与分页](./guides/6-4-0.md#列表与表格)**　DataGrid 的 `FilterValues` 改为只读，请用 `SetFilter` 更新。分页器的 `CurrentPageChanged` 只报告后续页码变化，首次加载需由应用显式发起。
6. **[查询与定位](./guides/6-4-0.md#表格与列表)**　DataGrid 文字列的 `FieldId` 用于查询，显示文字另设 `Binding`。异步定位时，目标列被隐藏或移除会返回 `false`，用户取消时应处理 `OperationCanceledException`。

**窗口、导航与动效**

1. **[页签权限](./guides/6-4-0.md#页签关闭权限)**　TabControl 和 TabStrip 优先采用页签容器和数据项显式设置的关闭权限。需要跟随宿主时，请省略 `TabItemData.IsClosable` 赋值。
2. **[窗口与弹层](./guides/6-4-0-preview-1.md#窗口与弹层)**　将 `RequestedPlacement` 改为 `Placement`。通过所属控件的 `PopupHostMode` 选择弹层宿主。自定义窗口模板需复核标题栏和内容层的模板类型。
3. **[对话框与通知](./guides/6-4-0-preview-1.md#对话框与反馈)**　等待 `OpenAsync` 后读取 `DialogResult`。确认与取消动作改为 `Accept` 和 `Reject`。消息与通知调用 `Close()` 关闭。
4. **[按钮样式](./guides/6-4-0-preview-1.md#按钮与指示器)**　将 `UnCheckedIcon`、`IconOnyPadding` 更正为 `UncheckedIcon`、`IconOnlyPadding`。状态样式使用 `IconBrush` 设置图标颜色。
5. **[布局与导航](./guides/6-4-0-preview-1.md#布局与导航)**　将 `TabAlignmentCenter` 改为 `TabStripAlignment`，分别检查页签标题和页面内容的模板。
6. **[滚动条](./guides/6-4-0-preview-1.md#布局与导航)**　ScrollViewer 移除 `UpdateIsExpandedState` 重写入口。请使用 `AllowAutoHide` 控制滚动条自动隐藏。
7. **[内容展示](./guides/6-4-0-preview-1.md#内容与动画)**　Timeline 的待处理项使用 `PendingContent` 和 `PendingContentTemplate`，不再计入 `ItemCount`。Descriptions 可用 `LabelBinding` 和 `ContentBinding` 映射数据。
8. **[系统动效](./guides/6-4-0.md#减少动态效果)**　Windows 关闭动画或 macOS 开启“减弱动态效果”时，AtomUI 默认停止播放动画。需要保留动效时，可将 `Motion.Preference` 设为 `MotionPreference.Full`。

[完整迁移指南](./guides/6-4-0.md) · [按起始版本查 API 变更](./api/6-4-0.md)

<!-- docskit:heading feature -->

### 新增功能

1. 新增自适应布局控件 AdaptiveLayout。面板可随可用宽度切换到紧凑内容或收起，并可指定收起后的焦点位置。
2. 新增延迟加载控件 DeferredContentControl，可在需要显示时再创建内容。
3. DataGrid 支持一键展开或收起当前页的全部行明细。可通过 `IsPageToggleVisible` 显示表头开关，也可调用 `SetPageDetailsExpanded`。
4. ListView 支持固定分组标题，并可通过 `ScrollToGroup` 跳转到指定分组。
5. 分页器支持在改变每页条数时保留首个可见项。应用也可读取 `RecommendedPage` 决定跳转到哪一页。
6. DatePicker 支持多选日期。启用 `IsMultipleEnabled` 后，通过 `SelectedDates` 读取所选日期，用户可用鼠标或键盘移除单个日期。
7. Select 支持将输入或粘贴的文本拆分为多个选项。可配置分隔符或自定义解析器，通过 `TokensRejected` 获取未匹配的内容。
8. Cascader 支持独立勾选各级选项。TreeView 支持按路径查找节点并滚动到对应位置。
9. 页签支持右键菜单，可关闭其他页签、全部页签或当前页签一侧的页签。批量关闭时会保留受保护的页签。
10. Drawer 支持通过指针和键盘调整大小，并可设置最小、最大尺寸。
11. Steps 支持折叠过长的步骤列表。Splitter 可在面板收起时释放内容，Space 子项可沿行或列拉伸。
12. 上传目录时可显示文件的相对路径。上传控件分别报告文件准入结果和每次传输结果，重试后仍可查看此前的结果。
13. QRCode 新增 `QuietZone`，可设置二维码四周的空白区域。

<!-- docskit:heading improve -->

### 功能改进

1. 表格滚动到指定行时可选择顶部、居中或底部对齐。按键定位前会检查目标列是否可用，取消请求后停止滚动。
2. 编辑日期范围时可保留已确认的一端。数值输入框可分别保留输入原文和解析后的数值。
3. 自动完成框和选择器忽略过期的异步查询结果，区分键盘当前高亮的候选项与已提交的选择。
4. 改进紧凑布局下输入文字和标签的对齐，并向辅助技术提供验证码输入位置、字段标签及校验信息。
5. 窗口可缩小到比标题栏自然宽度更窄。侧栏菜单可通过 `PopupMinWidth` 设置折叠菜单和级联子菜单的最小宽度。

<!-- docskit:heading performance -->

### 性能改进

1. 树控件失去指针捕获或指针离开窗口后及时释放拖动预览。复用页签和按钮内容时释放旧宿主。
2. Windows 下窗口空闲时停止渲染回调。应用保留内容时，及时释放已移出视觉树的合成节点。

<!-- docskit:heading fix -->

### 问题修复

1. 修复运行中切换到“跟随系统”后主题未随系统外观更新的问题。[#567](https://github.com/AtomUI/AtomUI/issues/567)
2. 修复菜单打开时移除锚点控件可能导致应用崩溃的问题。[#569](https://github.com/AtomUI/AtomUI/issues/569)
3. 修复 TabControl 或 CardTabControl 的页签使用内容模板并与缓存父页面共用视图模型时可能崩溃的问题。[#573](https://github.com/AtomUI/AtomUI/issues/573)
4. 修复 SearchEdit 输入长文本后光标不可见，以及按内容定宽的输入框或可编辑 ComboBox 清空后光标消失的问题。[#571](https://github.com/AtomUI/AtomUI/issues/571) [#574](https://github.com/AtomUI/AtomUI/issues/574)
5. 修复紧凑高度下输入框、选择器和表单行文字被裁切、附加内容错位的问题。[#577](https://github.com/AtomUI/AtomUI/issues/577)
6. 修复拖动窗口左边缘时窗口向右移动的问题。在 Wayland 下还原窗口时保留原有大小。
7. 修复 macOS 上窗口所在显示器刷新率低于主屏时拖动窗口边缘出现卡顿的问题。
8. 修复 .NET 8 NativeAOT 发布时动画时钟触发 `IL2037` 的问题，并修正 .NET 11 裁剪和 NativeAOT 应用的注册模式。

<!-- docskit:heading section -->

## [6.3.5](./releases/6-3-5.md)　2026-12-12

本版支持回填已上传的文件、逐个重试或取消上传，并修复换源后旧结果覆盖新数据、浏览器输入法异常等问题。

<!-- docskit:heading notice -->

### 升级须知

从 6.3.4 升级时，请先查找对 `Upload.Files` 和 `ListView.PageIndex` 的赋值及双向绑定。这两项现已改为只读。

**上传与传输**

1. **[队列](./guides/6-3-5.md#upload)**　用 `DefaultFiles` 回填已有文件，通过 `AddFilesAsync`、`RemoveAsync` 和 `ClearAsync` 管理队列。
2. **[准入](./guides/6-3-5.md#upload)**　`InputBatchCompleted` 改为 `BatchCompleted`，只报告这批文件的准入结果。离开页面时若要停止传输，需显式调用 `CancelAsync(file)`。
3. **[文件状态](./guides/6-3-5.md#upload)**　已移除 `UploadTaskCompleted`、`UploadTaskFailed` 和 `UploadTaskCancelled` 事件。请通过 `FileStatusChanged` 区分传输结果。原 `UploadTaskRemoved` 事件由 `FileRemoved` 替代。
4. **[自定义传输](./guides/6-3-5.md#upload)**　将 `IFileUploadTransport` 迁移到 `IUploadTransport`。传输器需报告字节进度、响应取消并返回 `UploadResult`。

**列表与选择**

1. **[树节点加载](./guides/6-3-5.md#树与选择器)**　从 `TreeViewItemLoadedEventArgs.Node` 读取节点。行容器可能已被回收，此时 `Target` 可以为空。
2. **[列表分页](./guides/6-3-5.md#listview-与集合视图)**　页索引从 0 开始，无当前页时为 −1。请使用分页器或 `MoveToPage(index)` 翻页。
3. **[穿梭框](./guides/6-3-5.md#transfer)**　Transfer 移除 `IsShowSearch`、`IsShowSelectAll` 和 `TransferViewCreatedEventArgs`。搜索开关改用 `IsFilterEnabled`，请删除旧的全选开关设置。
4. **[选择结果](./guides/6-3-5.md#transfer)**　`SelectionChanged` 返回穿梭框两侧最终勾选的键集合。普通移动会包含因搜索而隐藏的勾选项，只移动当前页时请使用分页操作。
5. **[集合视图](./guides/6-3-5.md#listview-与集合视图)**　自定义 `IListCollectionView` 需补齐属性通知、资源释放、编辑和分页接口。源数量、筛选后数量和分组成员总数分别读取 `SourceCount`、`FilteredCount` 和 `TotalItemCount`。
6. **[行回收](./guides/6-3-5.md#行回收)**　ListView 和 ListBox 移除 `NotifySaveVirtualizingContext` 与 `NotifyRestoreVirtualizingContext`。在 `PrepareListViewItem` 或 `PrepareListBoxItem` 设置状态，分别在 `NotifyClearContainerForVirtualizingContext` 和 `ClearContainerForItemOverride` 清理。

**输入、构建与发布**

1. **[文本长度](./guides/6-3-5.md#表单与文本输入)**　整体赋值也会按 `MaxLength` 截断。回填历史记录前，请通过 `EffectiveMaxLength` 核对实际生效的长度限制。
2. **[表单扩展](./guides/6-3-5.md#表单与文本输入)**　直接属性的所有者改为 `AbstractForm` 和 `AbstractFormItem`。无标签的具名字段也参与校验，批量写入或重置后请读取最终值。
3. **[浏览器部署](./guides/6-3-5.md#浏览器与生成产物)**　单线程 Browser 应用需重新构建并完整发布静态资源。已手动注册输入法初始化脚本的项目，请移除重复注册。
4. **[编译与发布](./guides/6-3-5.md#浏览器与生成产物)**　重新生成注册映射，重编译主题、派生控件及引用旧枚举值的程序集。裁剪和 NativeAOT 应用需要重新发布。

[完整迁移指南](./guides/6-3-5.md)

<!-- docskit:heading feature -->

### 新增功能

1. Upload 支持回填已上传的文件。编辑已有记录时，可直接展示服务器上保存的附件。
2. 上传前可按自定义策略检查文件，拒绝不符合条件的文件，并在列表中显示拒绝原因。
3. 上传进度可按已发送字节数报告。支持对单个文件执行重试或取消，也可用键盘访问预览和文件操作。
4. 浏览器应用支持侧栏布局（SplitView）、验证码输入框（OtpLineEdit）和默认树形浮层。

<!-- docskit:heading improve -->

### 功能改进

1. ListView 在分组折叠、翻页或满页新增草稿后仍能准确识别原来的数据行。多个控件共用集合视图时保留已有配置。
2. 穿梭框（Transfer）搜索树节点时保留匹配项及其祖先，清除搜索后恢复原来的展开状态。
3. 表单批量写入或重置时只发送一次最终值通知，减少重复校验和界面刷新。
4. 改善输入框、ComboBox 和 Upload 在错误及警告状态下的颜色对比度。
5. Space 的分隔符和 CompactSpace 的布局会随内容和排列方向的变化更新。

<!-- docskit:heading fix -->

### 问题修复

1. 修复树和选择器切换数据源后，先前请求返回的结果覆盖当前数据的问题。
2. 修复列表复用行容器时，新行沿用上一条记录显示状态的问题。
3. 修复菜单、树和导航弹层创建后，更换数据源时仍显示旧列表的问题。
4. 修复异步表单校验较晚返回时，旧结果覆盖当前校验状态的问题。
5. 修复粘贴文本后光标位置和字符计数不准确的问题。密码输入框也不再向自动溢出提示传递明文。
6. 修复单线程浏览器应用中，普通输入框和验证码输入框无法正常进行输入法组合输入的问题。

<!-- docskit:heading section -->

## 历史版本

<!-- docskit:table group-by-title=1 -->

| 版本号 | 发布日期 |
| --- | ---: |
| [6.3.4](./releases/6-3-4.md "6.3") | 2026-12-09 |
| [6.3.3](./releases/6-3-3.md "6.3") | 2026-12-07 |
| [6.3.2](./releases/6-3-2.md "6.3") | 2026-12-04 |
| [6.3.1](./releases/6-3-1.md "6.3") | 2026-11-30 |
| [6.3.0](./releases/6-3-0.md "6.3") | 2026-11-24 |
| [6.2.15](./releases/6-2-15.md "6.2") | 2026-11-15 |
| [6.2.14](./releases/6-2-14.md "6.2") | 2026-11-13 |
| [6.2.13](./releases/6-2-13.md "6.2") | 2026-11-06 |
| [6.2.12](./releases/6-2-12.md "6.2") | 2026-11-04 |
| [6.2.11](./releases/6-2-11.md "6.2") | 2026-11-01 |
| [6.2.10](./releases/6-2-10.md "6.2") | 2026-10-30 |
| [6.2.9](./releases/6-2-9.md "6.2") | 2026-10-25 |
| [6.2.8](./releases/6-2-8.md "6.2") | 2026-10-21 |
| [6.2.7](./releases/6-2-7.md "6.2") | 2026-10-20 |
| [6.2.6](./releases/6-2-6.md "6.2") | 2026-10-19 |
| [6.2.5](./releases/6-2-5.md "6.2") | 2026-10-10 |
| [6.2.4](./releases/6-2-4.md "6.2") | 2026-10-07 |
| [6.2.3](./releases/6-2-3.md "6.2") | 2026-10-05 |
| [6.2.2](./releases/6-2-2.md "6.2") | 2026-09-30 |
| [6.2.1](./releases/6-2-1.md "6.2") | 2026-09-22 |
| [6.2.0](./releases/6-2-0.md "6.2") | 2026-09-18 |
| [6.1.9](./releases/6-1-9.md "6.1") | 2026-09-11 |
| [6.1.8](./releases/6-1-8.md "6.1") | 2026-09-08 |
| [6.1.7](./releases/6-1-7.md "6.1") | 2026-09-02 |
| [6.1.6](./releases/6-1-6.md "6.1") | 2026-08-29 |
| [6.1.5](./releases/6-1-5.md "6.1") | 2026-08-21 |
| [6.1.4](./releases/6-1-4.md "6.1") | 2026-08-18 |
| [6.1.3](./releases/6-1-3.md "6.1") | 2026-08-09 |
| [6.1.2](./releases/6-1-2.md "6.1") | 2026-07-27 |
| [6.1.1](./releases/6-1-1.md "6.1") | 2026-07-25 |
| [6.1.0](./releases/6-1-0.md "6.1") | 2026-07-20 |
| [6.0.8](./releases/6-0-8.md "6.0") | 2026-07-10 |
| [6.0.7](./releases/6-0-7.md "6.0") | 2026-07-03 |
| [6.0.6](./releases/6-0-6.md "6.0") | 2026-06-24 |
| [6.0.5](./releases/6-0-5.md "6.0") | 2026-06-19 |
| [6.0.4](./releases/6-0-4.md "6.0") | 2026-06-16 |
| [6.0.3](./releases/6-0-3.md "6.0") | 2026-06-11 |
| [6.0.2](./releases/6-0-2.md "6.0") | 2026-06-09 |
| [6.0.1](./releases/6-0-1.md "6.0") | 2026-06-06 |
| [6.0.0](./releases/6-0-0.md "6.0") | 2026-06-04 |
| [6.4.0-preview.2](./releases/6-4-0-preview-2.md "预览版") | 2026-12-22 |
| [6.4.0-preview.1](./releases/6-4-0-preview-1.md "预览版") | 2026-12-20 |
