# AtomUI 控件参考插图与演示覆盖表

本表覆盖第 8–23 章的 90 节及定稿列出的 154 个类型或接口标识。每节指定基础外观或使用结果、需要说明的状态和读者可用的演示方式。原全书 44 张截图计划中只有 26 张服务于控件参考，主要覆盖若干控件样例。首轮逐节拆开后，控件参考安排 **108 张新截图**，其中 88 节有自己的图，2 节引用能说明该节的同场景图。本轮控件范围以 [BASE-03](tasks/BASE-03.md) 对框架快照的盘点为准。

- 每个面向应用且具有独立外观的公开控件，在主讲节有一张图或清楚标注的对照分区。共享一张图时，读者应能认出每个控件及有意义的差异，并能在阅读器正文宽度下读清。
- 状态回写、确认、取消、焦点、溢出、滚动或宿主差异会影响用法时，补关键状态的截图、对照或本地操作记录。图给可见结果，脚本检验实际行为。接口、数据源、事件和工具类用可观察效果、代码或输出说明。
- 下表文件在主讲页的 `images/` 中各交付一次。跨页优先链接主讲页和其图。发现本轮框架快照还有适用控件未归属时，将它分配到主讲节和相应取图场景，再验该项覆盖。
- 演示列标记拟嵌入的 Browser key、共用主入口及桌面场景。每个控件的基础动作、进阶安排和必须桌面运行的部分，在 [逐控件演示规划](control-demo-plan.md) 单独登记。

2026-12-21 修订保留原计划图，新增 8.9 自适应布局、12.6 配送路线切换、13.4 跨月盘点、18.1 网格与页签、18.2 承运商字段、21.1 标签加载完成态。现行控件参考共 114 张 WebP。23.3 引用 23.1 的窗口。交付结果见[全书记录](deliverables.md)。

## 本轮快照补充判据

按[公开控件与用法归属](public-control-inventory.md#随控件介绍的公开类型)核对下列取景。先复用列出的图和案例，可读性不足时在该节增加同场景截图。应用直接声明的可视类型要能从图、标注或图注逐项辨认，模型、注册器和校验器由正文用法和实际结果覆盖。

| 主讲节 | 复用取图与验证要求 |
| --- | --- |
| 8.3、9.5 | 紧凑组合图标明附加内容和填充区域。悬浮按钮图标明普通、成组和回到顶部按钮的承载位置，操作后观察目标滚动区。 |
| 10.1、10.3–10.5 | 菜单图看清普通项、分组与分隔线。面包屑、步骤、标签页和标签栏分别标明项及当前状态。 |
| 12.4、12.5、13.4 | 分段与组合框图保留声明的数据项和被选项。日历图保留范围标注及使用该标注的日期。 |
| 15.1、16.1 | 上传图标明默认拖放区，并给出自定义触发区对照。表单图标明字段装饰和动作区。 |
| 17.3、17.7 | 图标图保留模板呈现例。水印区并置文字与图像字形，标明生成内容的差别。 |
| 18.1、18.3、18.7–18.9 | 卡片示例标明元信息、操作、网格项及卡片标签内容，展开例与轮播、时间线分别辨认其声明项。边框图标明动效、虚线和像素对齐边框的对照。 |
| 19.1–19.3 | 取景保留声明的列表项、内容列表项及树节点，核对各自的选择或展开状态。 |
| 20.2、20.4、20.6 | 使用同组订单显示选择列、详情展开列、拖动与操作列的入口。列组和复选框列在实际列头与单元格中辨认。 |
| 21.1、21.5、21.6 | 同一加载例对照骨架各形态与自定义指示。消息与通知图标明各自管理器所呈现的卡片。引导图保留不同指示方式与目标步骤。 |
| 22.6、23.1 | 对话框图保留声明的操作按钮。窗口截图标明普通和切换型标题栏按钮。 |
| 25.3 | 局部主题图复用 `scoped-theme.webp`，标明 `ThemeConfigProvider` 作用域及相邻参照。 |

## 8 布局容器

本章计划 12 张新截图。正文文件与负责方见 [CH-08](tasks/CH-08.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 8.1 行列栅格<br>`Row`、`Col` | `responsive-grid-narrow.webp`、`responsive-grid-wide.webp` | 同一组 Row 和 Col 在断点两侧的位置与跨度。画面带当前容器宽度。 | 共用 `Layout_Responsive`（主入口 8.9） |
| 8.2 弹性布局<br>`FlexPanel` | `flex-wrap-wide.webp`、`flex-wrap-narrow.webp` | 同一项目的主轴、伸缩和换行，调整宽度时显示行数。 | 共用 `Layout_Responsive`（主入口 8.9） |
| 8.3 间距与紧凑组合<br>`Space`、`CompactSpace` | `space-and-compact.webp` | 同屏标出分隔操作的间距和紧邻输入框的边角。 | 在线候选 `Space_Compact` |
| 8.4 分隔线<br>`Separator`、`VerticalSeparator` | `separator-orientations.webp` | 显示有标题的水平分隔与垂直分隔。 | 在线候选 `Separator_Basic`。有单列桌面场景 |
| 8.5 瀑布流<br>`Masonry` | `masonry-columns.webp` | 用不同高度卡片呈现列数和分配结果。 | 在线候选 `Masonry_Resize` |
| 8.6 分割面板<br>`Splitter` | `splitter-before.webp`、`splitter-after.webp` | 拖动把手前后保留两面板、尺寸和最小边界。 | 在线候选 `Splitter_Resize` |
| 8.7 侧栏<br>`SplitView` | `split-view-open.webp` | 展示侧栏已打开时的覆盖或留位范围。正文用状态表区分显示模式。 | `SplitView_Toggle` |
| 8.8 滚动区域<br>`ScrollViewer`、`ScrollBar` | `nested-scroll-boundary.webp`、`nested-scroll-chained.webp` | 保留内外视口、滚动条和偏移读数。先看内层边界，再看继续滚动后的位置。 | 在线候选 `ScrollViewer_NestedScroll` |
| 8.9 响应式断点<br>`MediaBreakPointIndicator` | `adaptive-compact.webp` | 联读 8.1 的同一组图，把 MediaBreakPointIndicator 放入示例并显示断点名称，代码注明容器宽度来源。 | 在线候选 `Layout_Responsive` |

## 9 按钮与命令

本章计划 6 张新截图。正文文件与负责方见 [CH-09](tasks/CH-09.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 9.1 按钮<br>`Button`、`SimpleButton` | `button-variants.webp`、`button-save-after.webp` | 标出 Button 常用变体及 SimpleButton。第二张显示点击后计数，加载态随代码验证。 | 在线候选 `Button_SaveCommand` |
| 9.2 图标按钮<br>`IconButton`、`ToggleIconButton` | `icon-button-states.webp` | 区别普通图标按钮与切换按钮的选中状态。 | 在线候选 `IconButton_Toggle` |
| 9.3 链接按钮<br>`HyperLinkButton` | `hyperlink-button.webp` | 保留链接文字、焦点和目标说明。 | 在线候选 `HyperLinkButton_Activate`。有单列桌面场景 |
| 9.4 下拉与分裂按钮<br>`DropdownButton`、`SplitButton` | `dropdown-and-split-action.webp` | 同屏区分打开菜单的触发区与执行默认命令的主按钮。 | 在线候选 `SplitButton_Actions` |
| 9.5 悬浮按钮<br>`FloatButton`、`FloatButtonGroup`、`BackTopFloatButton` | `float-button-group.webp` | 显示单个、成组及返回顶部按钮的位置与可见条件。 | 在线候选 `FloatButton_Scroll` |

## 10 导航

本章计划 7 张新截图。正文文件与负责方见 [CH-10](tasks/CH-10.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 10.1 菜单<br>`Menu`、`ContextMenu` | `menu-and-context-menu.webp` | 普通菜单与上下文菜单成对展示，保留触发目标及子菜单。需要独立原生 Popup 的例子使用声明的桌面宿主。 | 在线候选 `Menu_CommandPaths`。有单列桌面场景 |
| 10.2 导航菜单<br>`SideNav`、`TopNav` | `nav-menu-expanded.webp` | 显示父子层级、展开路径和当前选中项。 | 在线候选 `NavMenu_Path` |
| 10.3 面包屑<br>`Breadcrumb` | `breadcrumb-path.webp` | 标出父级路径和不可继续返回的当前位置。 | 在线候选 `Breadcrumb_Path` |
| 10.4 步骤条<br>`Steps` | `steps-status.webp` | 同屏显示当前、完成及异常步骤。 | 在线候选 `Steps_Status` |
| 10.5 标签页与标签栏<br>`TabControl`、`CardTabControl`、`TabStrip`、`CardTabStrip` | `tab-overflow.webp`、`tab-strip-and-host.webp` | 保留溢出操作与选中页。另图比较 TabControl 系列托管内容与 TabStrip 系列的条带。 | 在线候选 `Tabs_Selection` |
| 10.6 分页<br>`Pagination`、`SimplePagination` | `pagination-modes.webp` | 标出两种分页控件的页码、页大小和结果计数。 | 在线候选 `Pagination_PageAndSize` |

## 11 文本与数值输入

本章计划 8 张新截图。正文文件与负责方见 [CH-11](tasks/CH-11.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 11.1 文本框<br>`LineEdit`、`TextBox`、`TextArea` | `text-input-variants.webp` | 同屏标出 LineEdit、TextBox、TextArea 使用的单行、多行及装饰差异。 | 在线候选 `TextEdit_Input`。有单列桌面场景 |
| 11.2 搜索框<br>`SearchEdit` | `search-edit-cleared.webp` | 显示输入触发查询后与清除后的状态或结果，正文明确触发时机。 | 在线候选 `SearchEdit_Requests` |
| 11.3 自动完成<br>`AutoComplete`、`AutoCompleteSearchEdit`、`AutoCompleteTextArea` | `auto-complete-candidates.webp`、`auto-complete-committed.webp` | 标出三种使用位置。给出键盘高亮候选与提交后写入的文本对照。 | 在线候选 `AutoComplete_Commit` |
| 11.4 提及输入<br>`Mentions` | `mentions-suggestion.webp` | 输入触发符后记录候选及其所在文本光标位置。 | 在线候选 `Mentions_Trigger` |
| 11.5 验证码输入<br>`OtpLineEdit` | `otp-line-edit-paste.webp` | 展示粘贴后的分格、焦点和已输入位数，使用合成验证码。 | `OtpLineEdit_Paste`，另有桌面工程 `OtpEntryWorkbench` |
| 11.6 数值输入与步进<br>`NumericUpDown`、`ButtonSpinner` | `numeric-step-and-range.webp` | 同屏标出当前数值、步进按钮及达到限值时的状态。 | 在线候选 `NumericInput_Step` |
| 11.7 滑块与评分<br>`Slider`、`Rate` | `slider-and-rating-steps.webp` | 同时显示滑块的刻度和评分的步进或只读状态，给出当前值。 | 在线候选 `SliderAndRate_Value` |

## 12 选择控件

本章计划 10 张新截图。正文文件与负责方见 [CH-12](tasks/CH-12.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 12.1 复选框<br>`CheckBox`、`CheckBoxGroup` | `checkbox-indeterminate.webp` | 展示独立复选框与复选框组，父项半选与部分子项选中同框。 | 在线候选 `CheckBox_Selection` |
| 12.2 单选与选项按钮<br>`RadioButton`、`RadioButtonGroup`、`OptionButton`、`OptionButtonGroup` | `radio-and-option-groups.webp` | 在同一数据上对照 RadioButton 与 OptionButton 两组互斥表现。 | 在线候选 `RadioOption_Exclusive` |
| 12.3 开关<br>`ToggleSwitch` | `toggle-switch-states.webp` | 展示关闭、开启与处理中或禁用时的差异。 | 在线候选 `ToggleSwitch_States` |
| 12.4 分段选择<br>`Segmented` | `segmented-view-selection.webp` | 同框展示当前分段及已切换的内容。 | 在线候选 `Segmented_Switch` |
| 12.5 组合框与选择器<br>`ComboBox`、`Select` | `combo-box-and-select-open.webp`、`select-filtered-result.webp` | 对照两种控件的显示文本和候选，下图保留过滤条件与已选择值。 | 在线候选 `Select_FilterAndCommit` |
| 12.6 级联选择<br>`Cascader`、`CascaderView` | `cascader-path-and-inline.webp`、`cascader-updated-route.webp` | 保留 Cascader 的层级路径，并标明 CascaderView 的内嵌方式。 | 在线候选 `Cascader_SelectPath` |
| 12.7 树选择<br>`TreeSelect` | `tree-select-filter.webp` | 留下命中过滤条件的节点、父级路径和已提交值。 | 在线候选 `TreeSelect_Filter` |
| 12.8 穿梭选择<br>`ListTransfer`、`TreeTransfer` | `list-and-tree-transfer-before.webp`、`list-and-tree-transfer-after.webp` | 选同一批数据并显示移动前后两边的列表与树结构，验证目标项的稳定键。 | 在线候选 `Transfer_MoveItems` |

## 13 日期与时间

本章计划 5 张新截图。正文文件与负责方见 [CH-13](tasks/CH-13.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 13.1 日期选择器<br>`DatePicker`、`RangeDatePicker` | `range-date-pending.webp`、`range-date-confirmed.webp` | 同一确认模式和起止日期，分别显示未确认候选、确认值及单日选择器的入口。 | 在线候选 `RangeDatePicker_Confirm` |
| 13.2 内嵌日期面板<br>`DateViewer`、`RangeDateViewer` | `embedded-date-viewers.webp` | 标出单日和范围面板及其初始选择，同页说明无需弹层的使用方式。 | 在线候选 `DateViewer_Inline` |
| 13.3 时间选择器<br>`TimePicker`、`RangeTimePicker` | `time-picker-intervals.webp` | 并列展示单时刻与范围选择，保留步进设置与显示格式。 | 在线候选 `TimePicker_Intervals` |
| 13.4 日历<br>`Calendar`、`LunarCalendar` | `calendar-and-lunar-cells.webp`、`calendar-march-stocktake.webp` | 在同一月份比较日期单元格与农历文字，两者都标出当前选中日。 | 在线候选 `Calendar_Month` |

## 14 颜色选择

本章计划 3 张新截图。正文文件与负责方见 [CH-14](tasks/CH-14.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 14.1 纯色与渐变<br>`ColorPicker`、`GradientColorPicker` | `solid-color-picker.webp`、`gradient-color-picker.webp` | 显式对照纯色和含多个停靠点的渐变，显示实际选中值。 | 在线候选 `ColorPicker_Gradient` |
| 14.2 内嵌面板与色板<br>`ColorPickerView`、`GradientColorPickerView` | `embedded-color-editors.webp` | 在同一属性区标出两种内嵌编辑器及色板。 | 在线候选 `ColorPicker_Inline` |

## 15 文件上传

本章计划 2 张新截图。正文文件与负责方见 [CH-15](tasks/CH-15.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 15.1 文件选择与拖放<br>`Upload` | `upload-drop-target.webp` | 取本地文件加入前的拖放区及选择按钮，保留限制说明。原生选择框按桌面环境验证。 | 在线候选 `Upload_Queue`。有单列桌面场景 |
| 15.2 上传任务<br>`UploadFile` | `upload-queue-states.webp` | 用合成文件和可控传输展示进度及可重试失败。 | 共用 `Upload_Queue`（主入口 15.1） |

## 16 表单

本章计划 3 张新截图。正文文件与负责方见 [CH-16](tasks/CH-16.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 16.1 字段与布局<br>`Form`、`FormItem` | `form-fields-and-labels.webp` | 标出标签、初始值、字段和操作区。 | 在线候选 `Form_Basics` |
| 16.2 字段校验<br>`Form` | `form-validation-error.webp` | 空名称提交触发实际字段错误，保留提交入口和原输入。 | 共用 `Order_Edit`（主入口 31.3） |
| 16.3 提交与重置<br>`SubmitButton`、`ResetButton` | `form-submit-and-reset.webp` | 提交或重置后显示初始值及操作结果，脚本核对两条路径。 | 共用 `Order_Edit`（主入口 31.3） |

## 17 文本与图像

本章计划 10 张新截图。正文文件与负责方见 [CH-17](tasks/CH-17.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 17.1 文本<br>`TextBlock`、`SelectableTextBlock`、`HighlightableTextBlock`、`HyperLinkTextBlock` | `text-control-variants.webp` | 分别标注普通、可选择、可高亮和可点击的文本行为。 | 在线候选 `Text_Variants`。有单列桌面场景 |
| 17.2 长文本<br>`MarqueeLabel`、`OverflowTip` | `long-text-overflow.webp` | 保持文本与容器宽度，使滚动显示及溢出提示可辨认。 | 在线候选 `Text_Overflow` |
| 17.3 图标<br>`AntDesignIcon`、`IconPresenter` | `icon-rendering.webp` | 对照图标类型与 presenter，在相同尺寸标注具体资源。 | 在线候选 `Icon_Presentation` |
| 17.4 异步图像<br>`AsyncImage` | `async-image-loading.webp`、`async-image-failed.webp` | 真实加载和错误态取两张，成功或切换图源由本地操作复验。 | 在线候选 `AsyncImage_Load` |
| 17.5 图片预览<br>`ImagePreviewer`、`ImageGroupPreviewer` | `image-preview-zoom.webp`、`image-preview-group.webp` | 展示放大状态及多图切换入口，取样图版权与焦点范围明确。 | 在线候选 `ImagePreviewer_Zoom`。有单列桌面场景 |
| 17.6 头像<br>`Avatar`、`AvatarGroup` | `avatar-types-and-group.webp` | 标出文字、图片、缺图回退和成组组合。 | 在线候选 `Avatar_Variants` |
| 17.7 二维码与水印<br>`QRCode`、`Watermark` | `qr-and-watermark.webp` | 用固定内容展示二维码与水印的不同覆盖范围。 | 在线候选 `QrAndWatermark_Render` |
| 17.8 文本动效<br>`TextReveal`、`TextMorph`、`TextShimmer` | `text-motion-phases.webp` | 取已验证的入场、切换和持续提示阶段，图注写明时间位置，正文给重放步骤。 | 在线候选 `TextMotion_Preview` |

## 18 内容展示

本章计划 10 张新截图。正文文件与负责方见 [CH-18](tasks/CH-18.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 18.1 卡片与分组框<br>`Card`、`GroupBox` | `card-header-and-actions.webp`、`card-grid-and-tabs.webp`、`group-box-content.webp` | 保留 Card 标题与操作区，并单独给 GroupBox 的标签和内容边界。 | 在线候选 `CardAndGroup_Content` |
| 18.2 描述列表<br>`Descriptions` | `descriptions-field-layout.webp`、`descriptions-carrier.webp` | 给出相同字段的排列和标签对齐，保留值较长时的边界。 | 在线候选 `Descriptions_FieldLayout` |
| 18.3 展开与折叠<br>`Expander`、`Collapse` | `expander-and-collapse.webp` | 在同一数据上显示单个区域展开与分组面板的展开位置。 | 在线候选 `ExpanderCollapse_Toggle` |
| 18.4 标签<br>`Tag`、`CheckableTag`、`CheckableTagGroup` | `tag-selected-removable.webp` | 区别普通标签、可选标签组和可关闭标签的状态。 | 在线候选 `Tag_Selection` |
| 18.5 徽标<br>`CountBadge`、`DotBadge`、`RibbonBadge` | `badge-count-dot-ribbon.webp` | 同屏标记计数、状态点和缎带的锚定目标。 | 在线候选 `Badge_Targets` |
| 18.6 统计值<br>`Statistic`、`StatisticCountUp`、`TimerStatistic` | `statistic-variants.webp` | 在代表时刻显示数值、动画结束值和计时显示。 | 在线候选 `Statistic_Variants` |
| 18.7 轮播<br>`Carousel` | `carousel-active-slide.webp` | 保留当前页、相邻页或导航指示和手动切换入口。 | 在线候选 `Carousel_Navigation` |
| 18.8 时间线<br>`Timeline` | `timeline-event-states.webp` | 显示事件先后顺序和不同节点状态。 | 在线候选 `Timeline_Events` |
| 18.9 边框动效<br>`BorderBeam` | `border-beam-active.webp` | 按已验证的帧时刻标记边框效果范围，正文给出重放动作。 | 在线候选 `BorderBeam_States` |

## 19 列表与树

本章计划 5 张新截图。正文文件与负责方见 [CH-19](tasks/CH-19.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 19.1 选择列表<br>`ListBox` | `list-box-focus-and-selection.webp` | 区分焦点、选中与禁用项，保留有意义的项模板。 | 在线候选 `ListBox_Selection` |
| 19.2 内容列表<br>`ListView` | `list-view-group-and-details.webp` | 在同一页呈现列表分组、一行已展开的内容和分页位置。 | 在线候选 `ListView_Groups` |
| 19.3 树视图<br>`TreeView` | `tree-expanded-selection.webp`、`tree-loading-children.webp` | 展示展开和选中及异步装载时的反馈。 | 在线候选 `TreeView_LazySelection` |
| 19.4 树与浮层<br>`FloatableTreeView` | `floatable-tree-view-open.webp` | 保留树浮层的锚点、打开边界和当前值。 | `FloatableTreeView_Open`；默认呈现器自 6.3.5 起支持 Browser |

## 20 数据表格

本章计划 10 张新截图。正文文件与负责方见 [CH-20](tasks/CH-20.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 20.1 基础表格<br>`DataGrid`、`DataGridLocalSource` | `datagrid-first-rows.webp` | 显示首批固定行、`ORD-1001` 与约定列，数据源与首行匹配。 | 在线候选 `DataGrid_Basics` |
| 20.2 列与表头<br>`DataGridTextColumn`、`DataGridNumericColumn`、`DataGridTemplateColumn` | `datagrid-frozen-columns.webp`、`datagrid-grouped-headers.webp` | 横滚后同时显示冻结列和目标右侧列，另图明确列模板及分组表头的关系。 | 在线候选 `DataGrid_Columns` |
| 20.3 查询<br>`DataGridQuery` | `datagrid-query-result.webp` | 同时可见查询条件、排序或分组标志和实际结果行。 | 共用 `DataGrid_RangeQuery`（主入口 20.7） |
| 20.4 选择与导航<br>`DataGrid` | `datagrid-cell-focus.webp` | 区分当前单元格与行选择，保留键盘导航起点。 | 在线候选 `DataGrid_Selection`。有单列桌面场景 |
| 20.5 行编辑<br>`IDataGridEditableSource` | `datagrid-row-edit.webp`、`datagrid-row-edit-error.webp` | 分别保留编辑中的行和未能提交时的输入及恢复入口。 | 在线候选 `DataGrid_RowEditing` |
| 20.6 行详情与顺序<br>`DataGrid` | `datagrid-row-details.webp` | 显示已展开详情与父行，正文记录拖动后的稳定行键顺序。 | 在线候选 `DataGrid_RowDetails` |
| 20.7 远端数据源<br>`IDataGridSource` | `datagrid-range-fetch.webp` | 联动显示滚动位置、可见行及实际模拟请求范围，说明远端适配的观察结果。 | 在线候选 `DataGrid_RangeQuery` |
| 20.8 表格外观<br>`DataGrid` | `datagrid-semantic-style.webp` | 用同一组数据标出模板列、表头与已覆盖的公开部件。 | 在线候选 `DataGrid_Appearance` |

## 21 加载与反馈

本章计划 7 张新截图。正文文件与负责方见 [CH-21](tasks/CH-21.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 21.1 加载与占位<br>`Spin`、`Skeleton` | `loading-and-skeleton.webp`、`loading-confirmed.webp` | 同屏呈现加载遮罩或指示和骨架占位的适用区域。 | 在线候选 `LoadingAndSkeleton_State` |
| 21.2 进度<br>`ProgressBar`、`StepsProgressBar`、`CircleProgress`、`DashboardProgress` | `progress-variants.webp` | 用同一值标出线性、分段、环形和仪表盘的区别。 | 在线候选 `Progress_Variants` |
| 21.3 空状态与结果<br>`Empty`、`Result` | `query-empty-state.webp`、`operation-result.webp` | 分别显示有恢复入口的空结果与操作反馈控件。 | 在线候选 `EmptyAndResult_States` |
| 21.4 页内警告<br>`Alert` | `alert-action-and-dismiss.webp` | 显示页内警告的动作、说明及关闭入口。 | 在线候选 `Alert_Actions` |
| 21.5 即时消息与通知<br>`Message`、`Notification` | `message-and-notification-hosts.webp` | 比较两者在声明宿主中的显示位置、内容和关闭入口。 | 在线候选 `MessageNotification_Display`。有单列桌面场景 |
| 21.6 操作引导<br>`Tour` | `tour-target-and-navigation.webp` | 高亮目标、当前步骤与下一步控件可见，保留相关页面区域。 | 在线候选 `Tour_StepNavigation` |

## 22 浮层与对话框

本章计划 8 张新截图。正文文件与负责方见 [CH-22](tasks/CH-22.md)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 22.1 工具提示<br>`ToolTip` | `tooltip-anchor.webp` | 捕捉已触发的提示，保留锚点和位置。 | 在线候选 `ToolTip_Trigger`。有单列桌面场景 |
| 22.2 基础弹层<br>`Popup`、`FlyoutHost`、`Flyout` | `popup-host-and-focus.webp` | 对照 Popup、FlyoutHost、Flyout 的角色，截取锚点、实际边界与当前焦点所在区域。 | 在线候选 `Popup_AnchorAndFocus`。有单列桌面场景 |
| 22.3 菜单与树浮层<br>`MenuFlyout`、`TreeViewFlyout` | `menu-and-tree-flyout.webp` | 标出菜单与树型内容的触发目标和已高亮选项。 | 在线候选 `Flyout_MenuAndTree` |
| 22.4 气泡确认<br>`PopupConfirm` | `popup-confirm-actions.webp` | 打开气泡，保留触发位置、确认和取消动作。 | 在线候选 `PopupConfirm_ConfirmCancel` |
| 22.5 抽屉<br>`Drawer` | `drawer-local-open.webp`、`drawer-bottom-drag.webp` | 前者同屏见左侧列表和详情区内抽屉，后者取脚本真实拖动中达到指定位置的一帧。底部拖动按正文声明的宿主另验。 | 在线候选 `Drawer_OpenClose` |
| 22.6 对话框与消息框<br>`Dialog`、`MessageBox` | `dialog-overlay.webp`、`dialog-native.webp` | 以同一任务分别呈现覆盖层与真实独立窗口，保留控件、遮罩和窗口关系。 | 在线候选 `Dialog_OverlayResult`。有单列桌面场景 |

## 23 桌面窗口

本章两张窗口图已入稿，捕获范围与实测记录见 [CH-23](tasks/CH-23.md#证据)。

| 节与公开标识 | 新图或引用 | 读者要看清什么 | 演示方式 |
| --- | --- | --- | --- |
| 23.1 窗口与标题栏<br>`Window`、`WindowTitleBar` | `window-title-bar.webp` | 在真实桌面环境保留窗口装饰、拖动区和系统按钮，图注标实际系统。 | **桌面运行** |
| 23.2 启动屏<br>`Splash`、`SplashWindow` | `splash-progress.webp` | 取实际启动进度，主窗口交接用脚本证据记录。 | `Splash_Inline` 已本地验证。主窗口交接走桌面 |
| 23.3 ReactiveUI 窗口<br>`ReactiveWindow<TViewModel>` | 引用 23.1 | 引用窗口外观图。ReactiveWindow 的激活、关闭与清理由事件轨迹和同一示例的本地运行结果说明。 | **桌面运行** |
