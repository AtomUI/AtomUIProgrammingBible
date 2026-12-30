---
title: 变更索引
---

用页内查找输入旧属性、事件、包名或错误号。先看[常见迁移](#常见迁移)里同一控件先后发生的变化，再按自己的目标版本选用对应写法。只想查现行控件用法，直接打开[附录 B](../appendices/control-index.md)。按安装版本查阅请看[发布记录](./release-notes.md)。

## 从 6.3.5 起的正式版

<!-- docskit:table stack -->

| 查找内容 | 变更版本与迁移入口 |
| --- | --- |
| `ATOMUIGEN027`、`SelectorRoute` | [6.4.1 语义部件样式](./guides/6-4-1.md#生成语义部件样式)说明如何按实际父子关系替换多余的 `>>`。 |
| `ControlPackageGroup_*` | [6.4.1 注册类型对照](./api/6-4-1.md#生成的注册类型)可按程序集名查找新旧标识。 |
| `PART_DropIndicator`、`PART_MediaQueryIndicator` | [6.4.1 模板调整](./guides/6-4-1.md)列出行模板、列头和窗口断点的变化。 |
| `BatchCompleted`、`AutoUpload`、`SharedTokenKind`、`IsAllowClear` | [6.4.0 变更清单](./api/6-4-0.md)按起点提供重命名和需核对项。 |
| `TabItemData.IsClosable`、`Motion.Preference`、`SelectedRange` | 见 [6.4.0 迁移指南](./guides/6-4-0.md)，按项目当前版本核对权限、动效和范围绑定。 |

## 从 6.3.5 迁到预览版

本节的目标版本均为 [6.4.0-preview.1](./releases/6-4-0-preview-1.md)。按领域打开对应的小节，或在下方搜索旧成员。

### [主题、主键与异步结果](./releases/6-4-0-preview-1.md#主题主键与异步结果)

- `SharedTokenKind`、`*TokenKind`、`IThemeManager` → 迁到 `SharedTokenKey` 和 `*TokenKey`，含回调的选择交给 `ResolveSelection`。
- `IsInteractionEffectEnabled`、`RepeatOnViewportEntry` → 交互开关改 `IsVisualFeedbackEnabled`，文本重播改 `IsViewportReplayEnabled`。

### [上传与表单](./releases/6-4-0-preview-1.md#上传与表单)

- `BatchCompleted`、`UploadBatchCompletedEventArgs`、`AutoUpload` → 改为 `AdmissionCompleted`、`UploadAdmissionResult` 和 `IsAutoUploadEnabled`，另查每次传输结果。
- `IsHideItemLabel` → 换成 `IsLabelVisible` 时取反，旧 True 对应新 False。
- `ShouldValidateHiddenItems`、`WarningOnly` → 用 `ValidateScope` 和 `IsValidatedWhenHidden` 区分表单与单项，警告改 `IsWarningOnly`。

### [文本、数字、颜色和时间](./releases/6-4-0-preview-1.md#文本数字颜色和时间)

- `IsAllowClear`、`IsEnableRevealButton`、`IsClearEnabled` → 输入用 `IsClearButtonEnabled`、`IsRevealButtonEnabled`。颜色控件也迁移清除开关，Rate 保留 `IsAllowClear`。
- `Lines`、`SearchButtonText`、`ContentLeftAddOn`、`ContentRightAddOn` → 分别改为 `PreferredLines`、`SearchButtonContent`、`InnerLeftContent` 和 `InnerRightContent`。
- `ClosePickerFlyout`、`RangeMarginToAnchor` → 使用 `ClosePicker` 和 `PopupMarginToAnchor`。
- `RangeStartSelectedDate`、`RangeEndSelectedDate`、`TimeSpan` → 使用 `SelectedRange`，日期端点可空。单个时刻用 `TimeOnly?`。
- `ColorSpectrumComponents`、`Formatter` → 颜色光谱改 `SpectrumAxes`。验证码的片段处理和整段转换分用 `InputFormatter`、`TextFormatter`。

### [候选、选择和树](./releases/6-4-0-preview-1.md#候选选择和树)

- `AsyncLoadDebounce`、`CandidateSelectedItem`、`CandidateSelectedIndex` → 用 `QueryDelay` 控制延时，`ActiveItem`、`ActiveIndex` 只表示当前高亮。
- `CheckedSubTree`、`UnCheckedSubTree`、`UpdateParentNode` → 树的勾选改为 `SetSubtreeChecked`，父级由 `SetParentNode` 更新。
- `IsShowTreeLine`、`TreeDefaultExpandedPaths`、`OptionCheckedChanged` → 改 `IsShowLine`、`DefaultExpandedPaths`、`OptionChecked`。清空另监听 `SelectionChanged`。

### [表格、列表和分页](./releases/6-4-0-preview-1.md#表格列表和分页)

- `AutoGenerateColumns`、`CanUserSortColumns`、`CanUserSort` → 表格用 `IsColumnAutoGenerationEnabled`、`IsUserColumnSortingEnabled`。列上用 `IsUserSortingEnabled`。
- `OnFilter`、`FilterValues` → 用 `FilterEvaluator` 计算，用 `SetFilter` 改筛选值。
- `ListView.IsSelectable`、`PrepareListBoxItem` → 用 `SelectionAccess`，ListBox 的准备逻辑移到 `PrepareContainerForItemOverride`。
- `IsShowTotalInfo`、`CurrentPageChanged` → 改 `IsTotalInfoVisible`。首次查询显式触发，页码变化事件只处理后续动作。

### [窗口、弹层和操作结果](./releases/6-4-0-preview-1.md#窗口弹层和操作结果)

- `ShouldUseOverlayPopup`、`RequestedPlacement` → 宿主由 `PopupHostMode` 选择，Popup 的方位用 `Placement`。
- `PushOffsetPercent`、`IsShowMask` → 抽屉改 `PushDistance`、`IsMaskVisible`，旧 0.18 对应 `18%`。
- `DialogStandardButtons`、`MessageBoxStyle`、`IsPauseOnHover` → 分别使用 `DialogStandardButton` 标志、`Type = MessageBoxKind.Confirm`、`HoverPauseMode`。
- `IsDisabledInteraction`、`IsScrollIntoView` → 引导改用 `IsInteractive` 并对原值取反。滚动开关改为 `IsAutoScrollEnabled`。

### [模板与展示控件](./releases/6-4-0-preview-1.md#模板与展示控件)

- `DisabledHandles`、`IsDraggableTrack` → 滑块改 `DisabledHandleIndices`、`IsRangeDragEnabled`，提交时机由 `DragValueUpdateMode` 决定。
- `TrailColor`、`ChunkHeight`、`StepsStrokeBrush` → 进度条改用 `RailBrush`、`StrokeThickness`、`StepBrushes`。
- `UnCheckedIcon`、`IconOnyPadding`、`CompactSpaceSize` → 拼写修正为 `UncheckedIcon`、`IconOnlyPadding`。紧凑组合使用 `GridLength`。
- `NavNodeKey`、`NavNode.Children.Add` → 键换成 `EntityKey`，缺失时使用可空值，子项写入 `Entries`。
- `TabAlignmentCenter`、`IsBorderless`、`IsGhostStyle` → 标签对齐改 `TabStripAlignment`。折叠区域通过 `StyleVariant` 选 Borderless 或 Ghost。
- `MoveSpeed`、`CycleSpace`、`HighlightWords`、`HighlightStrategy` → 滚动速度改用每秒 DIP 的 `ScrollSpeed`，间隔用 `RepeatSpacing`，高亮用 `HighlightText` 与 `HighlightMode`。
- `IconBgColor`、`RefreshDuration`、`IsActive` → 二维码图标底色改 `IconBackground`，计时器改 `RefreshInterval`（毫秒），骨架用 `IsShimmerEnabled`。

## 常见迁移

### 从故障找修复版本

<!-- docskit:table stack -->

| 现场症状 | 从哪里查 |
| --- | --- |
| 空表点表头崩溃，或 Tags 改了调用方的选项集合 | [6.0.7](./releases/6-0-7.md) |
| 点击一次没有切换 DataGrid 单选行，排序后复用的单元格显示旧状态 | [6.1.9](./releases/6-1-9.md) [#461](https://github.com/AtomUI/AtomUI/issues/461)、[#462](https://github.com/AtomUI/AtomUI/issues/462) |
| 表格拖动后滚动位置改变，收起行详情后偏移错误 | [6.2.11](./releases/6-2-11.md) [#519](https://github.com/AtomUI/AtomUI/issues/519)–[#522](https://github.com/AtomUI/AtomUI/issues/522) |
| 多选过滤丢值，瀑布流在测量与排列宽度不同时反复布局 | [6.2.13](./releases/6-2-13.md) |
| 输入框整段回填后比原始字符串短，树加载完成时容器为空 | [6.3.5](./releases/6-3-5.md) 的长度限制和行回收 |
| 从固定外观改为跟随系统仍不更新，菜单锚点移除或缓存页签重开时崩溃 | [6.4.0-preview.1](./releases/6-4-0-preview-1.md) [#567](https://github.com/AtomUI/AtomUI/issues/567)、[#569](https://github.com/AtomUI/AtomUI/issues/569)、[#573](https://github.com/AtomUI/AtomUI/issues/573) |

### 同一控件跨过多次变更

<!-- docskit:table stack -->

| 控件或模块 | 先后关系 |
| --- | --- |
| 上传 | [6.0.8](./releases/6-0-8.md) 分拆选择和拖放 → [6.1.3](./releases/6-1-3.md) 统一输入 → [6.3.5](./releases/6-3-5.md) 使用只读队列 → [预览版](./releases/6-4-0-preview-1.md) 区分准入与单次传输 |
| 图片和头像 | [6.0.8](./releases/6-0-8.md) 替换 URI 属性 → [6.1.6](./releases/6-1-6.md) 使用图片项 → [6.1.8](./releases/6-1-8.md) 构造强类型图片源 |
| DataGrid | [6.1.8](./releases/6-1-8.md) 按范围读取 → [6.2.11](./releases/6-2-11.md) 字段写回 → [6.2.12](./releases/6-2-12.md) 区分指示器与单元格 → [6.2.13](./releases/6-2-13.md) 可点击整行 → [6.3.0](./releases/6-3-0.md) 增加独立取值包 |
| 搜索框 | [6.1.4](./releases/6-1-4.md) 合并按钮与回车事件 → [6.2.0](./releases/6-2-0.md) 改按钮样式枚举 → [预览版](./releases/6-4-0-preview-1.md) 改搜索按钮内容 |
| 启动与主题 | [6.2.6](./releases/6-2-6.md) 改为 AppBuilder → [6.2.7](./releases/6-2-7.md) 配置延后执行 → [6.3.0](./releases/6-3-0.md) 显式选语言 → [6.3.2](./releases/6-3-2.md) 更新启动清单与隐式资源键 |
| 编译通过，裁剪后加载失败 | [6.2.2](./releases/6-2-2.md) 查看 TypeMap → [6.2.4](./releases/6-2-4.md) 核对 .NET 8 的工具与平台范围 → [裁剪诊断](../appendices/troubleshooting.md) |

## 名称与版本

下面按使用场景分组，同组内按版本从早到晚排列。对照项目里的名称和症状，点击对应的版本号查看改动原因、迁移代码与验证方法。

### 启动、包与构建

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.0.0](./releases/6-0-0.md) | `包结构`、`启动`、`UseDesktopControls`<br>在 Application 中登记主包，可选包分别登记。 |
| [6.0.3](./releases/6-0-3.md) | `NativeAOT`、`Segmented`<br>从实际发布目录复查图标与语言提供器。 |
| [6.1.9](./releases/6-1-9.md) | `SDK`、`MSBuild`、`TaskAssembly`、`DotNetPath`<br>构建机用 .NET 10 SDK。程序集路径必填，宿主路径可选。 |
| [6.2.2](./releases/6-2-2.md) | `TypeMap`、`AotTrimRegistration`、`Sidecar`、`NativeAOT`、`Browser`<br>应用改用 .NET 10，控件包改用生成式登记。 |
| [6.2.4](./releases/6-2-4.md) | `SDK`、`net8.0`、`AtomUI.Toolchain`<br>恢复 .NET 8 运行库，构建工具仍用 .NET 10。 |
| [6.2.5](./releases/6-2-5.md) | `ControlPackageGroup`<br>更新指向旧注册组的预编译引用。 |
| [6.2.6](./releases/6-2-6.md) | `Application.UseAtomUI`、`AppBuilder`、`RegisterServices`<br>移到构建器，采用生成或手写的挂接方式。 |
| [6.2.6](./releases/6-2-6.md) | `UseSplash`、`UseMainWindow`<br>将启动屏和主窗口交接交给框架。 |
| [6.2.7](./releases/6-2-7.md) | `AppBuilder`、`UseAtomUI`、`ResourceDictionary`<br>捕获生命周期启动异常，显式全局覆盖放入 Application.Resources。 |
| [6.2.8](./releases/6-2-8.md) | `TypeMap`<br>核对真实链接器和目标框架，删除旧补丁号限制。 |
| [6.2.9](./releases/6-2-9.md) | `ControlPackageGroup`<br>重建使用预计算登记的消费方。 |
| [6.2.13](./releases/6-2-13.md) | `Avalonia`、`TypeMap`、`ControlPackageGroup`<br>升级 12.1.5，生成匹配的注册数据。 |
| [6.2.14](./releases/6-2-14.md) | `Avalonia`、`net11.0`<br>对齐 12.1.6，可选 .NET 11 目标。 |
| [6.3.0](./releases/6-3-0.md) | `UseDesktopControls`、`UseDesktopDataGrid`、`UseDesktopColorPicker`、`UseAntDesign`<br>显式启用设计语言并为各包注册取值。 |
| [6.3.1](./releases/6-3-1.md) | `Avalonia`、`AtomUIEnableScopedControlThemes`<br>对齐 12.2.0，检查实际引用的 Avalonia.Base.dll。 |
| [6.3.3](./releases/6-3-3.md) | `Avalonia`、`ATOMUITHEME001`、`ControlPackageGroup`<br>升级 12.2.1，核实诊断指出的成员和登记类型。 |

### 主题、字体、语言与动效

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.1.2](./releases/6-1-2.md) | `ThemePreference`<br>保存 Light、Dark 或 System 选择。 |
| [6.1.3](./releases/6-1-3.md) | `LanguageVariant`、`LanguageTag`、`ThemeAlgorithm`<br>生成语言目录，主题算法改用枚举。 |
| [6.1.4](./releases/6-1-4.md) | `Localization`、`ContractVersion`<br>移除手工版本参数，改按源文本与稳定键匹配。 |
| [6.1.8](./releases/6-1-8.md) | `ControlDesignToken`<br>密封终端令牌类，将公共声明放在抽象层。 |
| [6.2.0](./releases/6-2-0.md) | `IThemeManager`、`SemanticParts`<br>自定义管理器公开语义部件注册表。 |
| [6.2.8](./releases/6-2-8.md) | `WindowTokenKey`、`WindowTokenKind`、`TitleBarHeight`<br>按原枚举将整数转换成名称，两个序列分开处理。 |
| [6.2.9](./releases/6-2-9.md) | `AlibabaPuHuiTi`、`UseAlibabaPuHuiTiFont`<br>显式添加普惠体包并注册，再选择字族。 |
| [6.2.10](./releases/6-2-10.md) | `MotionScene`、`Animations`、`AbstractMotion`、`RunAsync`<br>派生类实现 Build，在动效实例上调用 PlayAsync。 |
| [6.3.0](./releases/6-3-0.md) | `ThemeSelection`、`WithAlgorithms`、`AvailableThemes`<br>分别设置语言、明暗和密度，用 Themes 读取目录。 |
| [6.3.0](./releases/6-3-0.md) | `ATMTHM1004`、`ATMTHM1005`、`ConvertAtomUIThemeDefinitions`<br>备份后转换 XML v1 到 v2，应用选择初始主题。 |
| [6.3.0](./releases/6-3-0.md) | `CalculateTokenValues`、`SharedTokenResourceValue`<br>拆分声明与取值，更新模板中的令牌读取。 |
| [6.3.1](./releases/6-3-1.md) | `WaveSpirit`、`IsWaveSpiritEnabled`、`EnableWaveSpirit`<br>迁到 InteractionEffect 开关与种子，旧数字先解码。 |
| [6.3.1](./releases/6-3-1.md) | `BoxShadowsSecondary`、`WindowFrameShadows`<br>窗口外框与弹层阴影分开设置。 |
| [6.3.2](./releases/6-3-2.md) | `UseAlibabaSansFont`、`WithAlibabaSansFont`、`WithAlibabaPuHuiTiFont`<br>显式引用字体，在 AppBuilder 调用 WithFontAlibabaSans 或 WithFontAlibabaPuHuiTi。 |
| [6.3.2](./releases/6-3-2.md) | `ATOMUIREG016`、`RTL`<br>隐式主题使用类型键，重建 v5 清单，检查反向布局。 |
| [6.3.3](./releases/6-3-3.md) | `TextReveal`、`TextMorph`、`TextShimmer`、`RepeatOnViewportEntry`<br>分别用于标题入场、短文字切换和持续工作提示。 |
| [6.3.4](./releases/6-3-4.md) | `ColorFit`、`ButtonTokenKey.TextHoverBg`<br>需要原色时选 Preserve。迁移按钮和引导的整数键。 |

### 布局、窗口与浮层

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.0.2](./releases/6-0-2.md) | `Browser`、`WindowMediaQueryIndicator`、`Dialog`<br>替换为共享断点指示器，单视图用覆盖层。 |
| [6.0.3](./releases/6-0-3.md) | `Dialog`<br>清理放到实际关闭之后。 |
| [6.0.4](./releases/6-0-4.md) | `Dialog`<br>避免会话未退出即重开，检查菜单命令触发顺序。 |
| [6.0.5](./releases/6-0-5.md) | `Grid`、`Descriptions`、`Masonry`、`MediaQuery`、`DescriptionsMediaBreakInfo`<br>使用 AtomUI.Controls 下的响应式类型。 |
| [6.0.6](./releases/6-0-6.md) | `Col.Flex`<br>固定区与弹性区交给栅格分配。 |
| [6.1.0](./releases/6-1-0.md) | `Dialog`、`MessageBox`、`ShowDialog`、`ShowDialogModal`、`ShowMessageBox`<br>等待异步结果，删除旧关闭回调。 |
| [6.1.1](./releases/6-1-1.md) | `WindowTitleBar`<br>设置 TitleAlignment，核对自绘标题栏。 |
| [6.1.2](./releases/6-1-2.md) | `Window`、`Dialog`、`Drawer`、`Splitter`<br>移除手工遮罩补偿，检查无限约束下的测量。 |
| [6.1.5](./releases/6-1-5.md) | `Dialog`、`IsMaskClosable`、`MessageBox`、`Drawer`<br>明确遮罩关闭策略，保留子层点击边界。 |
| [6.1.5](./releases/6-1-5.md) | `Popup.SurfaceBackground`、`ToolTip`<br>检查弹层底色、换行和裁切。 |
| [6.2.5](./releases/6-2-5.md) | `Window`、`TransparencyBackgroundFallback`<br>切换主题时复查内容区，保留显式背景。 |
| [6.2.8](./releases/6-2-8.md) | `Window`、`DashedBorder`<br>检查 Windows 顶边和缩放后的裁剪。 |
| [6.2.9](./releases/6-2-9.md) | `Splash`<br>验证卡片阴影与内容裁剪。 |
| [6.2.10](./releases/6-2-10.md) | `Windows`、`WinUIComposition`、`Mica`<br>需要窗口材质时显式选择合成顺序。 |
| [6.2.11](./releases/6-2-11.md) | `FloatButtonGroup`、`IsOpen`<br>移除事件中的二次取反，使用双向绑定。 |
| [6.2.12](./releases/6-2-12.md) | `CloseMotion`、`OpenMotion`、`Closed`<br>等实际关闭再重开，显式 null 可禁用某个方向。 |
| [6.2.13](./releases/6-2-13.md) | `Masonry`<br>检查测量与排列宽度不同时的布局。 |
| [6.2.14](./releases/6-2-14.md) | `Space`、`SpaceItemsAlignment`、`AbstractSkeleton`<br>迁到共享层，用 IsShimmerBlock 标记微光。 |
| [6.3.1](./releases/6-3-1.md) | `FlexPanel`、`FlexDirection`、`Flex.Grow`<br>面板保留，枚举和附加属性改用 Avalonia。 |
| [6.3.2](./releases/6-3-2.md) | `Drawer`、`IsDragToCloseEnabled`<br>为底部抽屉启用拖动关闭。 |
| [6.3.5](./releases/6-3-5.md) | `Browser`、`SplitView`、`OtpLineEdit`<br>整体更新静态目录，核对输入法只提交一次。 |

### 导航、按钮与内容展示

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.0.4](./releases/6-0-4.md) | `NavMenu`、`Pagination`、`PageSizeOptions`<br>清空菜单的 SelectedItem，分页选项使用正整数。 |
| [6.0.6](./releases/6-0-6.md) | `Button`、`ButtonSizeType`、`NumericUpDown`、`Slider`<br>使用 CustomizableSizeType，桌面新增滑块。 |
| [6.0.7](./releases/6-0-7.md) | `ImagePreviewer`、`ImageSourceUri`、`PreviewTitleIcon`<br>加载本地或网络图片并定制预览标题。 |
| [6.0.8](./releases/6-0-8.md) | `ImagePreviewer`、`SourceUri`、`SourceUris`、`FallbackSourceUri`<br>使用图片来源对象，整组失败时才回退。 |
| [6.1.0](./releases/6-1-0.md) | `Steps`、`CurrentStep`、`InitialStep`、`CurrentStepStatus`<br>改用 Current、Initial、Status，处理导航请求。 |
| [6.1.3](./releases/6-1-3.md) | `Tag`、`Tag.IsBordered`、`Timeline`、`TimelineMode.Left`<br>改用 Variant 和逻辑方向 Start、End。 |
| [6.1.6](./releases/6-1-6.md) | `Avatar`、`Src`、`BitmapSrc`、`ImagePreviewer`<br>头像迁入共享层，预览集合改为图片项。 |
| [6.1.7](./releases/6-1-7.md) | `Browser`、`Button`<br>更新共享按钮主题，检查旧的独立覆盖。 |
| [6.1.8](./releases/6-1-8.md) | `ImageLoadSource`、`ImageCacheMode`<br>按来源选具体类型，缓存读取与存储分开。 |
| [6.2.0](./releases/6-2-0.md) | `CustomBackground`<br>使用 Background，边框使用 BorderBrush。 |
| [6.2.1](./releases/6-2-1.md) | `Pagination`、`JumpNext`、`JumpPrevious`<br>按行为定位快跳项，默认跳五页。 |
| [6.2.8](./releases/6-2-8.md) | `ImagePreviewer`<br>连续旋转时检查角度保持同向。 |
| [6.2.14](./releases/6-2-14.md) | `Empty.Description`、`Result.Icon`<br>读取对象时判别类型，更新描述部件样式。 |
| [6.2.15](./releases/6-2-15.md) | `AbstractRate`、`Carousel`<br>评分提示移至桌面 Rate，不用轮播时钟计业务时间。 |
| [6.3.4](./releases/6-3-4.md) | `NavMenu`、`SideNav`、`TopNav`、`DefaultOpenPaths`<br>按模式拆分宿主，初始展开改用 DefaultExpandedPaths。 |
| [6.3.4](./releases/6-3-4.md) | `NavMenuNode`、`NavMenuGroup`、`NavMenuDivider`、`INavMenuNode`<br>节点、组、分隔项迁到 NavNode、NavGroup、NavDivider。 |
| [6.3.4](./releases/6-3-4.md) | `NavMenuNodeSelected`、`NavMenuItemClick`<br>用 NodeSelected 与 ItemClick，从 e.Node 读节点。 |

### 输入、日期、表单与上传

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.0.7](./releases/6-0-7.md) | `DatePicker`、`Select`、`OptionsSource`<br>按粒度选日期，Tags 新建词由应用决定是否保存。 |
| [6.0.8](./releases/6-0-8.md) | `Form`、`OtpLineEdit`<br>用 ValidateTrigger 控制验证时机，验证码完成时读 Text。 |
| [6.0.8](./releases/6-0-8.md) | `Upload`、`IsUploadDirectoryEnabled`、`IsShowUploadTrigger`、`DefaultTaskList`<br>控件负责队列，触发器负责文件输入。 |
| [6.1.3](./releases/6-1-3.md) | `Upload`、`Accepts`、`Upload.IsOpenFileDialogOnClick`<br>文件类型改用 AllowedFileTypes，点击策略移至放置区。 |
| [6.1.4](./releases/6-1-4.md) | `SearchEdit`、`SearchButtonClick`、`SearchRequested`<br>使用请求快照，避免回车重复提交。 |
| [6.1.6](./releases/6-1-6.md) | `AbstractTextInput`、`OtpLineEdit`<br>检查基类选择器与单格模板。 |
| [6.1.7](./releases/6-1-7.md) | `TextBox`<br>移除针对小号输入框的高度补偿。 |
| [6.2.0](./releases/6-2-0.md) | `SearchEdit`、`SearchEditButtonStyle`、`OtpLineEdit`、`SeparatorInterval`<br>样式枚举改为 SearchButtonType，验证码按相邻格分隔。 |
| [6.2.3](./releases/6-2-3.md) | `Calendar`、`CalendarView`、`CalendarCellType`、`CalendarCellContext`、`DateViewer`<br>更新日期面板、单元格上下文和模板部件。 |
| [6.2.4](./releases/6-2-4.md) | `TimePicker`、`IsNeedConfirm`、`IsChangeOnScroll`、`ColorPicker`<br>区分滚动、关闭与确认三种动作。 |
| [6.2.12](./releases/6-2-12.md) | `ComboBox`、`IsShowEmptyIndicator`<br>按需隐藏空态。 |
| [6.2.15](./releases/6-2-15.md) | `Form`、`IForm`、`ValidateAsync`<br>实现带校验选项的重载，按字段读取报告。 |
| [6.3.2](./releases/6-3-2.md) | `Upload`、`Retry`<br>给完整的静态翻译补充重试文案。 |
| [6.3.5](./releases/6-3-5.md) | `Form`、`AbstractForm`、`AbstractFormItem`、`EffectiveMaxLength`<br>更新属性所有者，回填前按有效长度检查旧数据。 |
| [6.3.5](./releases/6-3-5.md) | `Upload`、`UploadFileItem`、`EnqueueFilesAsync`、`IFileUploadTransport`<br>改用只读队列、AddFilesAsync 和 IUploadTransport。 |
| [6.3.5](./releases/6-3-5.md) | `InputBatchCompleted`、`UploadTaskAboutToScheduling`<br>用 BatchCompleted 和 AdmissionPolicy，按最终目标选择事件名。 |

### 列表、树与表格

<!-- docskit:table stack -->

| 版本 | 搜索旧名称，查看替换方式 |
| --- | --- |
| [6.0.1](./releases/6-0-1.md) | `TreeView`、`TreeSelect`、`FilterHighlightStrategy`、`TreeFilterHighlightStrategy`、`FilterStrategy`<br>属性改 FilterStrategy，枚举改 TreeFilterStrategy。 |
| [6.0.7](./releases/6-0-7.md) | `DataGrid`<br>修复空表点击表头崩溃，检查行详情和自动完成焦点。 |
| [6.1.1](./releases/6-1-1.md) | `ListView`、`SelectedItems`、`ISelectionModel`、`ListItemData`、`SelectOption`<br>通过选择快照同步业务值，派生 record 改为 class。 |
| [6.1.7](./releases/6-1-7.md) | `DataGrid`<br>核对冻结列与行表头交界处的分隔线。 |
| [6.1.8](./releases/6-1-8.md) | `DataGrid`、`DataGridCollectionView`、`IDataGridSource`<br>本地集合包装成范围源，用稳定键保存选择。 |
| [6.2.0](./releases/6-2-0.md) | `Transfer`、`BuildSourcePanelSource`、`BuildTargetPanelSource`<br>修改派生方法的返回类型。 |
| [6.2.11](./releases/6-2-11.md) | `DataGrid`、`DataGridFieldSchema`、`DataGridLocalField`<br>提供写入函数和可编辑字段，重编译旧签名调用方。 |
| [6.2.12](./releases/6-2-12.md) | `DataGrid`、`SelectTriggerType`<br>需要点击单元格选中时设为 Cell。 |
| [6.2.13](./releases/6-2-13.md) | `DataGrid`、`DataGridSelectTriggerType.Row`<br>选择范围扩展到整行，旧默认值不变。 |
| [6.2.15](./releases/6-2-15.md) | `ListBox`、`ListView`、`TreeView`<br>按实际条目核对焦点与跨视口状态。 |
| [6.3.0](./releases/6-3-0.md) | `DataGrid`<br>安装对应语言的表格取值包。 |
| [6.3.3](./releases/6-3-3.md) | `Transfer`<br>核对 Browser Mono AOT 下的控件初始化。 |
| [6.3.5](./releases/6-3-5.md) | `ListView`、`PageIndex`、`PrepareListBoxItem`<br>通过视图请求翻页，及时清理回收行。 |
| [6.3.5](./releases/6-3-5.md) | `TreeView`、`Transfer`、`IsShowSearch`<br>加载结果从 Node 取，搜索改用 IsFilterEnabled。 |
