# AtomUI 控件基础与进阶演示规划

初次规划曾以 AtomUI `v6.3.3@26058128e` 为盘点依据，第 8–23 章的 **90 节、154 个类型或接口**逐项有基础演示、进阶安排或随父例的说明，以及宿主结论。另列从发行源码和 Gallery 补查的 **95 个**子控件、部件及公开构造类型。独立交互和组件组合都纳入，生成的 Semantic Style 和框架内部模板节点随父控件契约核对。每轮开写时用 [BASE-03](tasks/BASE-03.md) 对账本轮框架快照，更新有变化的公开控件、宿主结论和主讲位置。

原来的 17 项作为优先制作和联验的代表例。初次规划有 **81 个控件参考及其跨章复用的 Browser 候选**，另有 `Theme_ScopedOverride` 和 `AI_ConversationStream`。6.3.5 新增 `SplitView_Toggle` 和 `OtpLineEdit_Paste` 两个 Browser 工程，已接入正文。控件数量、小节数量、案例数量分别统计。每个在线候选均须在目标 Browser/WASM 环境实测后签收。

## 参照的官方文档

| 参考 | 在 AtomUI 手册中如何应用 |
| --- | --- |
| shadcn/ui 的 Button 首屏给最小预览和 View Code，之后给安装、Usage 和各类用例。Ant Design 把颜色和变体、图标、禁用、加载、样式等分开讲。 [shadcn/ui Button](https://ui.shadcn.com/docs/components/base/button) · [Ant Design Button](https://ant.design/components/button/) | 每个有独立外观或操作的控件在主讲处有能独立看懂的基础演示，配可复制代码和可观察结果。同族控件同一案例中逐个标名。状态、可访问性或命令语义有额外教学价值时增加进阶。 |
| Ant Design Select 从基础使用拆到搜索、多选、选中值及自定义候选；shadcn/ui Combobox 分别展示基础、多选、清除、分组。 [Ant Design Select](https://ant.design/components/select/) · [shadcn/ui Combobox](https://ui.shadcn.com/docs/components/base/combobox) | 选择器、日期和自动完成把“候选可见”“实际提交”“取消或清除”分开验。静态图保留值与界面，在线例要能完整重复动作。 |
| Ant Design Table 把固定列、编辑、筛选和虚拟列表拆成可单独查看的例子。shadcn/ui Data Table 用同一组数据从基础表逐步加入分页、筛选、排序和选中。 [Ant Design Table](https://ant.design/components/table/) · [shadcn/ui Data Table](https://ui.shadcn.com/docs/components/base/data-table) | 用同一组合成订单。DataGrid 的基本表格、列、选择、编辑、行详情、远端查询与外观按任务拆开，供读者从当前问题进入。 |
| Ant Design Drawer 区分基础、位置、当前容器、表单与多级。shadcn/ui 在自己的 Web 场景里展示 Drawer 与 Dialog 的响应式组合。 [Ant Design Drawer](https://ant.design/components/drawer/) · [shadcn/ui Drawer](https://ui.shadcn.com/docs/components/base/drawer) | 抽屉先运行开关和局部覆盖，复杂业务编辑从独立示例继续。AtomUI 的实际原生窗口、模态和 OS 交互以自己的宿主契约单列。 |

## 基础案例与进阶案例如何交付

1. 基础例提供启动后可见的最小界面、样本输入、一个动作或一组可切换的外观、实际结果和代码。主要展示控件须在其主讲页被直接呈现或作为同族例的命名面板。数据源、列、项目容器和样式组件借所属控件完整给出配置与结果。
2. 进阶例解决具体问题。带确认或取消的值、焦点、异步状态、容器约束、不同宿主及发布物可见行为分别验证。同一案例可提供清楚命名的切换面板或重置操作。场景没有独立任务时接在基础例后，有独立数据和验收路径时用单独的案例 key。
3. 线上以真实单视图项目作为入口。可共享宿主、公共样本数据、复位逻辑和控件片段。每个 key 有自己能构建的入口、明确主嵌入页和公开源码白名单。其他小节链接主例，并复核所声称的面板与动作。嵌入块按已核实的 `version`、`library`、`key` 等字段引用。案例内部面板由应用自行导航。
4. 浏览器版要验证实际启动、动作、可见结果、重置与离页重进。涉及键盘、滚轮、拖放和剪贴板时使用该案例声明的真实路径，记录受限条件。浏览器路径暂不可用时，条目单独待验，作者交付相应的桌面或本地图文例。
5. 第一批仍用保存按钮接通站点链路，再验证 DataGrid 行编辑和订单编辑。其后按章制作基础例，并逐项补进阶。已有 17 项的独立动作判据见 [重点演示清单](media-plan.md#在线演示清单)。候选状态与运行证据归 [DEMO-01](tasks/DEMO-01.md)。正式图文与取图另验。 [插图覆盖表](control-media-coverage.md)

## 必须桌面运行的场景

主讲节作者交出小节草稿、操作起点、预期结果和正文拟说明的系统。下表给出示例宿主与对应的签收卡。普通桌面示例可随章稿改用其他宿主，同时更新该行的系统和卡号。涉及多个系统的结论由各自平台卡分别签收，章节及附录 C 引用卡内记录。

| 场景 | 主讲节 | 拟取证的系统与签收卡 | 读者应能观察到什么 |
| --- | --- | --- | --- |
| 窗口、标题栏与激活 | 23.1、23.3 | [Windows](tasks/PLAT-WIN.md)、[Linux](tasks/PLAT-LINUX.md)、[macOS](tasks/PLAT-MAC.md) 各验本系统，`MacStandardWindowButtons` 归 macOS | 操作真实标题栏，核对系统命令、窗口状态与焦点，以及 ReactiveWindow 的激活、关闭和订阅释放。 |
| 启动窗与主窗交接 | 23.2 | [Windows](tasks/PLAT-WIN.md)、[Linux](tasks/PLAT-LINUX.md)、[macOS](tasks/PLAT-MAC.md) 各验本系统 | 从真实桌面启动，观察进度、启动失败时的窗口状态和成功时向主窗口的交接。 |
| 原生弹层与独立预览窗 | 10.1、17.5、22.1–22.2 | macOS 示例，[PLAT-MAC](tasks/PLAT-MAC.md) | 从菜单、提示或预览的触发位置打开，核对锚点、屏幕边界、独立预览窗的置顶与所属窗口，以及关闭后焦点的去向。 |
| 独立模态窗口与跨窗口反馈 | 21.5、22.6 | macOS 示例，[PLAT-MAC](tasks/PLAT-MAC.md) | 对话框或消息框打开后核对所有者、遮罩和返回结果，关闭后焦点归还。两个窗口的 Message、Notification 各出现在预定宿主，并随其清理。 |
| 文件选择与外部拖放 | 15.1–15.2 | Windows 示例，[PLAT-WIN](tasks/PLAT-WIN.md) | 用系统文件或文件夹选择器选取样本，从文件管理器拖入并核对队列，再取消一次选择并核对队列。 |
| 桌面系统剪贴板与原生应用输入法 | 11.1、11.5、17.1、20.4 | Windows 示例，[PLAT-WIN](tasks/PLAT-WIN.md) | 用系统输入法组合并确认文本，从另一应用粘贴合成验证码。把所选文本、已知订单单元格分别复制到另一应用，核对粘贴值。 |
| 外部导航 | 9.3、17.1 | Linux 示例，[PLAT-LINUX](tasks/PLAT-LINUX.md) | 激活链接，核对系统默认浏览器收到的目标地址。 |
| 物理缩放 | 8.4 | 正文涉及实机缩放时采用 Windows 示例，[PLAT-WIN](tasks/PLAT-WIN.md) | 记录系统与缩放设置，在实际渲染中检查 PixelAlignedBorder 的边界。 |
| 订单编辑的键盘与可访问名称 | 31.2–31.3 | macOS 示例，[PLAT-MAC](tasks/PLAT-MAC.md) | 按 [CH-31](tasks/CH-31.md#验收) 操作，记录辅助功能工具读到的按钮和字段名称、保存后的行值及焦点位置。 |

宿主依据来自 `v6.3.3` 的 `src/AtomUI.Desktop.Controls/Dialog/Dialog.Lifecycle.cs`、`ImagePreviewer/AbstractImagePreviewer.cs`、`Popup/Popup.cs` 和 `Upload/IUploadStorageProviderAdapter.cs`，以及 `src/AtomUI.Controls/Splash/SplashWindow.cs`、`src/AtomUI.Desktop.Controls/Window/ReactiveWindow.cs`。Dialog 在缺少原生窗口能力时改用 Overlay。ImagePreviewer 与 Popup 也有相应的覆盖层路径。Browser Gallery 在同一个视图入口加载基础控件、Extras、ColorPicker 与 DataGrid。当前版本的本地验证结果见 [BASE-03](tasks/BASE-03.md#本轮手册适配)。

## 控件逐项清单

「在线案例」是拟使用的 Browser key。相同 key 由同一个案例提供明确的同族入口。「进阶证据」写明基础场景以外要验证的差异。若该列写「基础例即可」，把对照合在基础场景中。需要另一数据流或任务的进阶场景走独立案例，原生桌面部分单独列出。

### 8 布局容器

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 8.1 `Row` | 在固定宽度放入相同数据的两行 | 缩窄容器并观察换行和间隔 | `Layout_Responsive` |  |
| 8.1 `Col` | 设置两列不同跨度 | 跨过断点后核对跨度与顺序 | `Layout_Responsive` |  |
| 8.2 `FlexPanel` | 横向排列三个固定大小项 | 缩窄后核对换行、主轴和各项伸缩 | `Layout_Responsive` |  |
| 8.3 `Space` | 排列三个操作并修改间距 | 对照水平、垂直与换行 | `Space_Compact` |  |
| 8.3 `CompactSpace` | 连成一组输入框和操作按钮 | 核对禁用或聚焦时相邻边缘 | `Space_Compact` |  |
| 8.4 `Separator` | 在两段内容之间放水平分隔线 | 基础例即可，同屏比较带标题与无标题的位置 | `Separator_Basic` |  |
| 8.4 `VerticalSeparator` | 在一行里分隔两个操作 | 基础例即可 | `Separator_Basic` |  |
| 8.5 `Masonry` | 排列六张高低不同的卡片 | 缩窄容器并核对列数及重排 | `Masonry_Resize` |  |
| 8.6 `Splitter` | 拖动把手调整两个面板 | 验证最小尺寸、折叠和恢复 | `Splitter_Resize` |  |
| 8.7 `SplitView` | 打开和关闭侧栏 | 比较正文所用覆盖与留位模式 | `SplitView_Toggle` · 6.3.5 起 | 对照桌面工程 `LayoutSidebar`。 |
| 8.8 `ScrollViewer` | 滚动溢出内容并观察可见项 | 在固定视口验证内外边界和偏移 | `ScrollViewer_NestedScroll` |  |
| 8.8 `ScrollBar` | 用滚动条把手改变位置 | 保持条可见，核对方向和与滚轮输入的同步 | `ScrollViewer_NestedScroll` |  |
| 8.9 `MediaBreakPointIndicator` | 显示当前容器断点 | 围绕一个断点双向调整宽度并观察变化 | `Layout_Responsive` |  |

### 9 按钮与命令

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 9.1 `Button` | 在普通与主要按钮间对照并执行保存 | 观察加载、禁用或危险状态在产品契约下的差异 | `Button_SaveCommand` |  |
| 9.1 `SimpleButton` | 用共享按钮触发一次简单命令 | 对照适用范围与主要按钮的外观和绑定 | `Button_SaveCommand` |  |
| 9.2 `IconButton` | 给图标按钮加可访问名称并点击一次 | 验证键盘激活和禁用状态 | `IconButton_Toggle` |  |
| 9.2 `ToggleIconButton` | 切换选中图标和可见状态 | 双向绑定选择并用键盘切回 | `IconButton_Toggle` |  |
| 9.3 `HyperLinkButton` | 激活实例内安全链接并显示目标 | 验证键盘启动真实系统默认浏览器时走桌面 | `HyperLinkButton_Activate` | **桌面** · 由系统默认浏览器接收外部链接 |
| 9.4 `DropdownButton` | 打开下拉按钮的菜单并选择一项 | 验证关闭后选项动作只发生一次 | `SplitButton_Actions` |  |
| 9.4 `SplitButton` | 分别操作主按钮和菜单触发区 | 用键盘确认两种命令分支和焦点归还 | `SplitButton_Actions` |  |
| 9.5 `FloatButton` | 在同一视口打开单个浮动操作 | 核对内容区域变窄后的锚点 | `FloatButton_Scroll` |  |
| 9.5 `FloatButtonGroup` | 展开和关闭一组动作 | 选择组内项并复位 | `FloatButton_Scroll` |  |
| 9.5 `BackTopFloatButton` | 滚动后触发返回顶部 | 检查出现阈值与顶部偏移 | `FloatButton_Scroll` |  |

### 10 导航

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 10.1 `Menu` | 打开普通菜单并执行命令 | 展开子菜单后用键盘执行或退出 | `Menu_CommandPaths` | **桌面** · 实际原生子菜单窗口及屏幕边缘定位 |
| 10.1 `ContextMenu` | 对示例内容打开右键菜单 | 验证焦点归还。独立原生弹出窗口另验 | `Menu_CommandPaths` | **桌面** · 实际原生右键窗口的焦点归还 |
| 10.2 `SideNav`、`TopNav` | 侧栏从分组选择叶子项，顶部从弹层选择目的页 | 核对展开路径与当前选中相互独立，说明 6.3.3 `NavMenu` 迁移 | `NavMenu_Path` |  |
| 10.3 `Breadcrumb` | 点父级路径并更新当前位置 | 用固定层级数据生成路径，检查当前项的激活行为 | `Breadcrumb_Path` |  |
| 10.4 `Steps` | 切换当前步骤并显示完成项 | 显示异常步骤，核对步骤选择与实际内容 | `Steps_Status` |  |
| 10.5 `TabControl` | 在两页间切换并展示内容 | 关闭选中页并核对接替项与键盘操作 | `Tabs_Selection` |  |
| 10.5 `CardTabControl` | 使用卡片页切换内容 | 窄视口下处理标签溢出 | `Tabs_Selection` |  |
| 10.5 `TabStrip` | 用条带绑定自管内容 | 验证选择后内容由应用更新 | `Tabs_Selection` |  |
| 10.5 `CardTabStrip` | 切换卡片标签及自管内容 | 处理动态增删与有焦点的溢出菜单 | `Tabs_Selection` |  |
| 10.6 `Pagination` | 选择下一页并显示行范围 | 改页大小时核对查询和有效页码 | `Pagination_PageAndSize` |  |
| 10.6 `SimplePagination` | 用精简分页跳到指定页 | 回查越界输入及实际页码 | `Pagination_PageAndSize` |  |

### 11 文本与数值输入

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 11.1 `LineEdit` | 输入单行并显示绑定文本 | 比较提示、前后装饰与清除 | `TextEdit_Input` | **桌面** · 真实系统输入法的组合输入 |
| 11.1 `TextBox` | 编辑一段文本并读取提交值 | 验证只读、校验和回写时机 | `TextEdit_Input` | **桌面** · 真实系统输入法的确认及回写 |
| 11.1 `TextArea` | 输入多行内容 | 检查长度限制、换行和受限高度 | `TextEdit_Input` | **桌面** · 跨行的系统输入法组合输入 |
| 11.2 `SearchEdit` | 输入固定关键词并执行查询 | 清除或连续搜索时核对实际请求与结果 | `SearchEdit_Requests` |  |
| 11.3 `AutoComplete` | 输入前缀选候选 | 区分高亮、提交与取消 | `AutoComplete_Commit` |  |
| 11.3 `AutoCompleteSearchEdit` | 在搜索输入中选择候选 | 对照确认后触发搜索的时机 | `AutoComplete_Commit` |  |
| 11.3 `AutoCompleteTextArea` | 在多行输入中选择完整便签 | 确认后检查写入的整段文本和换行 | `AutoComplete_Commit` |  |
| 11.4 `Mentions` | 输入触发符并插入候选 | 在一段文本中用键盘选中或取消，验证光标位置 | `Mentions_Trigger` |  |
| 11.5 `OtpLineEdit` | 键入或粘贴合成验证码并观察分格 | 检查字符模式 IME 提交、数字模式过滤和完成事件 | `OtpLineEdit_Paste` · 6.3.5 起 | **桌面** · 跨原生应用的系统剪贴板与焦点检查 |
| 11.6 `NumericUpDown` | 输入并确认有效数值 | 检查解析失败、限值与步长 | `NumericInput_Step` |  |
| 11.6 `ButtonSpinner` | 用上、下操作分别发出步进 | 验证在限值和禁用条件下的状态 | `NumericInput_Step` |  |
| 11.7 `Slider` | 拖动把手显示当前量值 | 对照方向、刻度、键盘和范围边界 | `SliderAndRate_Value` |  |
| 11.7 `Rate` | 点击改变评分 | 检查允许步进及只读展示 | `SliderAndRate_Value` |  |

### 12 选择控件

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 12.1 `CheckBox` | 切换单个布尔值 | 显示禁用状态对输入的影响 | `CheckBox_Selection` |  |
| 12.1 `CheckBoxGroup` | 勾选部分项并观察父项半选 | 执行全选或取消并对账集合 | `CheckBox_Selection` |  |
| 12.2 `RadioButton` | 在按钮间切换所选值 | 验证键盘与禁用选项 | `RadioOption_Exclusive` |  |
| 12.2 `RadioButtonGroup` | 绑定选项组并逐项切换 | 核对同组互斥和初始选中项 | `RadioOption_Exclusive` |  |
| 12.2 `OptionButton` | 点击一个选项按钮 | 对照与普通单选的展示差异 | `RadioOption_Exclusive` |  |
| 12.2 `OptionButtonGroup` | 从同组卡片式选项选择一项 | 检查受控切换和旧值清除 | `RadioOption_Exclusive` |  |
| 12.3 `ToggleSwitch` | 切换开关并显示布尔值 | 检查处理中、禁用与可操作状态 | `ToggleSwitch_States` |  |
| 12.4 `Segmented` | 点击一个分段切换当前视图 | 用绑定重复同一切换并验证禁用项 | `Segmented_Switch` |  |
| 12.5 `ComboBox` | 选择一个候选并显示文本和值 | 过滤并验证编辑文本与确认项的区别 | `Select_FilterAndCommit` |  |
| 12.5 `Select` | 绑定显示项与值并提交选择 | 过滤、键盘确认与取消后核对实际值 | `Select_FilterAndCommit` |  |
| 12.6 `Cascader` | 从省市类固定数据选择一条路径 | 验证节点展开和最终提交的时机 | `Cascader_SelectPath` |  |
| 12.6 `CascaderView` | 嵌入层级面板并选择路径 | 比较独立面板与下拉的值变化 | `Cascader_SelectPath` |  |
| 12.7 `TreeSelect` | 展开树并选中一项 | 过滤后核对命中的节点路径及最终值 | `TreeSelect_Filter` |  |
| 12.8 `ListTransfer` | 把选中的项移到目标侧并移回 | 搜索可用工位并对账目标键 | `Transfer_MoveItems` |  |
| 12.8 `TreeTransfer` | 在树节点中选一项并移动 | 验证源侧层级、已分配节点与目标集合。6.3.4 的树源侧保留完整层级 | `Transfer_MoveItems` |  |

### 13 日期与时间

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 13.1 `DatePicker` | 打开日历并选定日期 | 用声明的确认模式核对写回和清除 | `RangeDatePicker_Confirm` |  |
| 13.1 `RangeDatePicker` | 选择范围的两个端点 | 比较未确认与确认后各自的绑定值 | `RangeDatePicker_Confirm` |  |
| 13.2 `DateViewer` | 在页面内选择一个日期 | 基础例对照弹层选择器 | `DateViewer_Inline` |  |
| 13.2 `RangeDateViewer` | 在内嵌面板选起止日期 | 验证不连续候选或有效边界 | `DateViewer_Inline` |  |
| 13.3 `TimePicker` | 选定一个时刻并按格式显示 | 调整步进后核对确认值 | `TimePicker_Intervals` |  |
| 13.3 `RangeTimePicker` | 从固定初值选择起止时间 | 验证区间及确认前后的值 | `TimePicker_Intervals` |  |
| 13.4 `Calendar` | 换月并选择日期 | 为一个单元格加入正文所用的自定义内容 | `Calendar_Month` |  |
| 13.4 `LunarCalendar` | 显示同月份的农历信息 | 对照同一日期与月份导航 | `Calendar_Month` |  |

### 14 颜色选择

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 14.1 `ColorPicker` | 选择纯色并显示实际值 | 对照输入和显示格式 | `ColorPicker_Gradient` |  |
| 14.1 `GradientColorPicker` | 编辑渐变停靠点 | 核对预览、停靠点值和复位 | `ColorPicker_Gradient` |  |
| 14.2 `ColorPickerView` | 在属性面板内选颜色 | 使用固定色板完成编辑 | `ColorPicker_Inline` |  |
| 14.2 `GradientColorPickerView` | 在同一面板改渐变 | 验证嵌入宿主中的值通知和色标 | `ColorPicker_Inline` |  |

### 15 文件上传

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 15.1 `Upload` | 选示例文件或浏览器可取得的文件并显示队列 | 原生文件和文件夹对话框、桌面外部拖放由桌面验收 | `Upload_Queue` | **桌面** · 原生文件和文件夹选择器、从操作系统文件管理器拖入及取消 |
| 15.2 `UploadFile` | 跟随队列项的可见进度和状态 | 用可控传输验证取消、失败重试及移除 | `Upload_Queue` |  |

### 16 表单

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 16.1 `Form` | 由固定字段构成一张表单 | 绑定初始数据并核对字段名与值 | `Form_Basics` |  |
| 16.1 `FormItem` | 安置一个字段并关联标签 | 检查错误提示的位置和恢复 | `Form_Basics` |  |
| 16.2 `Form` | 空名称提交一次触发校验 | 对照触发时机、修正后再提交与清理错误 | `Order_Edit` |  |
| 16.3 `SubmitButton` | 点击后显示实际提交值 | 传入非法值并观察校验未过时的结果 | `Order_Edit` |  |
| 16.3 `ResetButton` | 点击恢复初始值 | 核对取消修改后字段和错误状态 | `Order_Edit` |  |

### 17 文本与图像

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 17.1 `TextBlock` | 显示一段有模板长度约束的文字 | 基础例对照换行与对齐 | `Text_Variants` |  |
| 17.1 `SelectableTextBlock` | 选中一段文本并观察选区 | 真实系统剪贴板的写回在桌面验收 | `Text_Variants` | **桌面** · 向系统剪贴板复制并在另一应用读回 |
| 17.1 `HighlightableTextBlock` | 改变高亮词并检查命中 | 对照无命中与多处命中 | `Text_Variants` |  |
| 17.1 `HyperLinkTextBlock` | 激活文本链接并展示目标 | 系统默认浏览器接收外部链接在桌面验收 | `Text_Variants` | **桌面** · 由系统默认浏览器接收外部链接 |
| 17.2 `MarqueeLabel` | 在固定宽度显示过长文本 | 改变可用宽度并核对何时滚动 | `Text_Overflow` |  |
| 17.2 `OverflowTip` | 悬停截断文字显示提示 | 只改变宽度重放触发和关闭 | `Text_Overflow` |  |
| 17.3 `AntDesignIcon` | 显示已登记图标的一种型号 | 基础例即可，用同一图标切换尺寸和前景 | `Icon_Presentation` |  |
| 17.3 `IconPresenter` | 呈现一个已定义的图标资源 | 在同一个例子里对照换主题后的呈现 | `Icon_Presentation` |  |
| 17.4 `AsyncImage` | 从确定性数据源显示图像 | 再模拟加载失败和替换请求 | `AsyncImage_Load` |  |
| 17.5 `ImagePreviewer` | 在浏览器内打开一张图并缩放 | 独立预览窗、置顶和关闭后焦点走桌面 | `ImagePreviewer_Zoom` | **桌面** · 真实独立预览窗口、置顶与焦点归还 |
| 17.5 `ImageGroupPreviewer` | 打开固定图组并切换到下一张 | 独立预览窗与所属顶层的关系走桌面 | `ImagePreviewer_Zoom` | **桌面** · 真实独立预览窗口与所属顶层的关系 |
| 17.6 `Avatar` | 切换头像的文字、图片和回退 | 观察缺图后的占位 | `Avatar_Variants` |  |
| 17.6 `AvatarGroup` | 排列一组头像 | 检查数量上限或超出区域的展示 | `Avatar_Variants` |  |
| 17.7 `QRCode` | 更新固定文本并显示二维码 | 观察空值或数据变化后的重绘 | `QrAndWatermark_Render` |  |
| 17.7 `Watermark` | 给示例区域设置可追溯水印 | 改变局部尺寸并对照覆盖边界 | `QrAndWatermark_Render` |  |
| 17.8 `TextReveal` | 点击重放文字入场 | 验证减少动效时的表现 | `TextMotion_Preview` |  |
| 17.8 `TextMorph` | 替换一个短标签 | 重放连续切换与中断 | `TextMotion_Preview` |  |
| 17.8 `TextShimmer` | 显示进行中提示 | 停止处理后检查静态终态 | `TextMotion_Preview` |  |

### 18 内容展示

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 18.1 `Card` | 布置标题、内容与操作入口 | 增加一个卡片内的子区域或页签并复验 | `CardAndGroup_Content` |  |
| 18.1 `GroupBox` | 用标题圈定几项相关输入 | 对照模板改变后标题和正文布局 | `CardAndGroup_Content` |  |
| 18.2 `Descriptions` | 排出一组标签与值 | 缩窄宽度并观察跨度和折行 | `Descriptions_FieldLayout` |  |
| 18.3 `Expander` | 展开一个详情区 | 核对关闭后绑定值 | `ExpanderCollapse_Toggle` |  |
| 18.3 `Collapse` | 切换多个面板 | 对照单开和多开对应用状态的影响 | `ExpanderCollapse_Toggle` |  |
| 18.4 `Tag` | 展示普通标签并触发关闭 | 核对源集合发生的变化 | `Tag_Selection` |  |
| 18.4 `CheckableTag` | 切换选中状态 | 验证回写与禁用状态 | `Tag_Selection` |  |
| 18.4 `CheckableTagGroup` | 对一组标签改变选择 | 核对选项值、选中项和数据集合 | `Tag_Selection` |  |
| 18.5 `CountBadge` | 在目标内容上显示计数 | 检查零值、溢出和偏移 | `Badge_Targets` |  |
| 18.5 `DotBadge` | 给同一目标显示状态点 | 基础例即可，演示开关及锚点 | `Badge_Targets` |  |
| 18.5 `RibbonBadge` | 在卡片角标出缎带 | 缩窄卡片并检查边缘占位 | `Badge_Targets` |  |
| 18.6 `Statistic` | 设置带单位的数值 | 换一组输入并比较格式 | `Statistic_Variants` |  |
| 18.6 `StatisticCountUp` | 用固定目标演示递增 | 核对停止或改目标后的数值 | `Statistic_Variants` |  |
| 18.6 `TimerStatistic` | 启动短计时并观察切换 | 核对截止和完成状态 | `Statistic_Variants` |  |
| 18.7 `Carousel` | 手动切换两页并核对指示 | 验证自动切换条件和指针交互中的暂停 | `Carousel_Navigation` |  |
| 18.8 `Timeline` | 呈现三条有顺序的事件 | 修改节点状态或对齐并检查结果 | `Timeline_Events` |  |
| 18.9 `BorderBeam` | 在卡片边界呈现动效 | 切换可见状态和减少动效选项 | `BorderBeam_States` |  |

### 19 列表与树

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 19.1 `ListBox` | 键盘选中一个固定项 | 比较项模板、禁用项和选择回写 | `ListBox_Selection` |  |
| 19.2 `ListView` | 呈现一组列表内容并打开行详情 | 同时核对组、分页单位及选择定位 | `ListView_Groups` |  |
| 19.3 `TreeView` | 展开并选择一个节点 | 模拟异步子树加载、键盘选中和取消或重放 | `TreeView_LazySelection` |  |
| 19.4 `FloatableTreeView` | 打开树浮层并选中一项 | 验证关闭后保留的状态和触发位置 | `FloatableTreeView_Open` |  |

### 20 数据表格

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 20.1 `DataGrid` | 接入固定三行与首列 | 冻结列和编辑从相应独立案例继续 | `DataGrid_Basics` |  |
| 20.1 `DataGridLocalSource` | 用稳定行键把本地数据交给表格 | 增改后检查结果及行身份 | `DataGrid_Basics` |  |
| 20.2 `DataGridTextColumn` | 给字段添加文本列 | 比较组标题与冻结后的位置 | `DataGrid_Columns` |  |
| 20.2 `DataGridNumericColumn` | 添加数值列并显示格式 | 比较精度、空值、编辑和排序结果 | `DataGrid_Columns` |  |
| 20.2 `DataGridTemplateColumn` | 用模板列显示状态徽记 | 检查不同数据和横向滚动后的呈现 | `DataGrid_Columns` |  |
| 20.3 `DataGridQuery` | 按条件筛选后显示行 | 组合排序、过滤、分页并核对提交的查询 | `DataGrid_RangeQuery` |  |
| 20.4 `DataGrid` | 使用键盘定位当前单元格 | 比较单元格和行选择，复制到操作系统剪贴板由桌面验证 | `DataGrid_Selection` | **桌面** · 把实际选择复制到系统剪贴板并在另一应用读回 |
| 20.5 `IDataGridEditableSource` | 启动首行编辑并提交 | 取消保留旧值，失败保留可恢复状态 | `DataGrid_RowEditing` |  |
| 20.6 `DataGrid` | 展开首行详情 | 检查分组展开或拖动后稳定行键顺序 | `DataGrid_RowDetails` |  |
| 20.7 `IDataGridSource` | 用可控的数据源返回可见范围 | 过滤或滚动后核对请求范围、结果行和过期响应 | `DataGrid_RangeQuery` |  |
| 20.8 `DataGrid` | 设置表头或单元格模板 | 应用公开部件 Style 并保留焦点与输入边界 | `DataGrid_Appearance` |  |

### 21 加载与反馈

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 21.1 `Spin` | 点击切换局部加载遮罩 | 检查加载完成后的内容恢复 | `LoadingAndSkeleton_State` |  |
| 21.1 `Skeleton` | 用真实内容尺寸放置骨架 | 加载完成后对照布局与内容 | `LoadingAndSkeleton_State` |  |
| 21.2 `ProgressBar` | 改变线形进度并显示值 | 核对方向与状态文字 | `Progress_Variants` |  |
| 21.2 `StepsProgressBar` | 调整分段值 | 核对段数与更新结果 | `Progress_Variants` |  |
| 21.2 `CircleProgress` | 绑定环形进度 | 同值与线形对照 | `Progress_Variants` |  |
| 21.2 `DashboardProgress` | 绑定仪表盘值 | 对照有间隙的进度表现 | `Progress_Variants` |  |
| 21.3 `Empty` | 让固定查询结果为空并展示下一步 | 从空列表恢复到数据页 | `EmptyAndResult_States` |  |
| 21.3 `Result` | 显示操作结果并给重试入口 | 用相同任务对照成功与失败 | `EmptyAndResult_States` |  |
| 21.4 `Alert` | 显示页内警告并关闭 | 核对附带命令和关闭后的内容布局 | `Alert_Actions` |  |
| 21.5 `Message` | 在示例宿主发布一条短消息 | 连续触发并核对持续时间与清理。涉及独立桌面窗口归属时走桌面 | `MessageNotification_Display` | **桌面** · 跨两个真实独立窗口的所属关系和清理 |
| 21.5 `Notification` | 发送并关闭一条通知 | 比较带按钮的通知和自动关闭。真实跨窗口归属走桌面 | `MessageNotification_Display` | **桌面** · 跨独立窗口的所属关系、定位与关闭 |
| 21.6 `Tour` | 启动引导并切到下一目标 | 取消、结束和再次启动时核对步骤与目标 | `Tour_StepNavigation` |  |

### 22 浮层与对话框

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 22.1 `ToolTip` | 悬停并查看提示方向 | 检查键盘焦点或离开后关闭，原生弹出窗单验 | `ToolTip_Trigger` | **桌面** · 实际原生提示窗口与裁剪 |
| 22.2 `Popup` | 从锚点打开覆盖层弹层 | 原生 Popup 窗、屏幕边缘和独立窗口裁剪在桌面验证 | `Popup_AnchorAndFocus` | **桌面** · 原生 Popup 窗口、屏幕边缘和独立窗口裁剪 |
| 22.2 `FlyoutHost` | 在指定局部区域承载弹层 | 比较受限布局与焦点归还 | `Popup_AnchorAndFocus` |  |
| 22.2 `Flyout` | 用触发按钮打开并关闭内容 | 核对关闭后焦点与输入 | `Popup_AnchorAndFocus` | **桌面** · 使用原生弹出窗口时实际显示和焦点 |
| 22.3 `MenuFlyout` | 在锚点旁展开菜单并执行动作 | 比较键盘选择和关闭 | `Flyout_MenuAndTree` |  |
| 22.3 `TreeViewFlyout` | 打开树浮层并选择叶子 | 展开层级后检查选中回写 | `Flyout_MenuAndTree` |  |
| 22.4 `PopupConfirm` | 触发一次确认并分别按取消与确认 | 在固定目标边缘核对命令只在对应路径发生 | `PopupConfirm_ConfirmCancel` |  |
| 22.5 `Drawer` | 用绑定打开和关闭局部抽屉 | 验证嵌套推移、底部拖关闭与回写。表单提交、取消和业务保存共用 Order_Edit | `Drawer_OpenClose` |  |
| 22.6 `Dialog` | 打开覆盖层对话框并返回结果 | 独立 Window 宿主、模态所有者和焦点归还走桌面 | `Dialog_OverlayResult` | **桌面** · 独立 Window 宿主、模态所有者及焦点归还 |
| 22.6 `MessageBox` | 打开消息框并选择结果 | 验证异步关闭。原生独立窗按桌面步骤签收 | `Dialog_OverlayResult` | **桌面** · 原生独立消息框与结果归还 |

### 23 桌面窗口

| 小节与控件 | 基础演示 | 进阶证据 | 在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 23.1 `Window` | 启动新窗口并打开主内容 | 在实际系统操作最大化、还原及焦点变化 | **桌面** | **桌面** · 完整基础与进阶场景 |
| 23.1 `WindowTitleBar` | 在窗口内查看真实标题栏和按钮 | 验证拖动、系统命令及标题栏与内容区域关系 | **桌面** | **桌面** · 真实标题栏、按钮、拖动与系统命令 |
| 23.2 `Splash` | 内嵌显示进度、标题和消息 | 取真机启动交接时使用 SplashWindow | `Splash_Inline` | **桌面** · 真机启动时的窗口交接走 SplashWindow |
| 23.2 `SplashWindow` | 观察启动窗口进度并交接给主窗口 | 验证启动失败、关闭及范围明确的窗口关系 | **桌面** | **桌面** · 完整启动交接和失败路径 |
| 23.3 `ReactiveWindow<TViewModel>` | 创建绑定 ViewModel 的 ReactiveUI 窗口 | 记录激活、关闭和订阅释放顺序 | **桌面** | **桌面** · 完整窗口生命周期与关闭时释放 |

## 同族公开部件与数据类型

这些类型使用所属控件的基础例或专门的进阶面板，例如菜单项、DataGrid 列、表单规则和弹层内容。基础列给出它本身可观察的呈现或结果。

| 小节与类型 | 基础演示 | 进阶证据 | 所属在线案例 | 必须桌面的部分 |
| --- | --- | --- | --- | --- |
| 8.3 `CompactSpaceAddOn` | 带前缀的输入组合 | 保持聚焦边框和相邻边角 | `Space_Compact` |  |
| 8.3 `CompactSpaceFiller` | 在组合中给中间编辑区分配剩余宽度 | 缩窄后观察填充和裁剪 | `Space_Compact` |  |
| 6.2 `ContentViewport` | 展开详情时对照布局占位和内容裁剪 | 观察展开和收起时相邻内容的位置，滚动偏移另查 8.8 | `ExpanderCollapse_Toggle` |  |
| 8.8 `ScrollBarThumb` | 观察滚动条把手及位置 | 通过拖动核对偏移与命中 | `ScrollViewer_NestedScroll` |  |
| 9.5 `FloatButtonHost` | 把单个浮动操作放入宿主 | 核对位置与内容边界 | `FloatButton_Scroll` |  |
| 9.5 `FloatButtonGroupHost` | 在宿主中显示一组操作 | 展开后执行其中一个动作并收起 | `FloatButton_Scroll` |  |
| 9.5 `BackTopFloatButtonHost` | 将按钮接入可滚动容器 | 越过阈值后触发回顶 | `FloatButton_Scroll` |  |
| 10.1 `MenuItem` | 选择一条绑定命令的菜单项 | 键盘选中并展开子菜单 | `Menu_CommandPaths` |  |
| 10.1 `MenuItemGroup` | 分组呈现两类操作 | 核对组标签与可选项的焦点顺序 | `Menu_CommandPaths` |  |
| 10.1 `MenuSeparator` | 把两组动作视觉隔开 | 随菜单基础例验证不进入可执行项 | `Menu_CommandPaths` |  |
| 10.2 `NavGroup` | 为一组导航提供标题 | 对照组与普通节点在展开时的呈现 | `NavMenu_Path` |  |
| 10.2 `NavNode` | 绑定一个父节点和叶子项 | 核对选中键与展开路径 | `NavMenu_Path` |  |
| 10.2 `NavDivider` | 在导航数据中分隔组 | 随本页基础例 | `NavMenu_Path` |  |
| 10.3 `BreadcrumbItem` | 定义并激活一个父级节点 | 在路径中区分当前项和返回入口 | `Breadcrumb_Path` |  |
| 10.4 `StepsItem` | 定义一步的标题和内容 | 切换该步的当前、完成或异常状态 | `Steps_Status` |  |
| 10.5 `TabItem` | 为内容页提供标题与正文 | 验证关闭后接替选中项 | `Tabs_Selection` |  |
| 10.5 `TabStripItem` | 给自管内容的条带放一个标签 | 在溢出时检查标签仍可定位 | `Tabs_Selection` |  |
| 11.3 `CandidateList` | 在同一候选弹层显示匹配项 | 用键盘选择后核对结果 | `AutoComplete_Commit` |  |
| 11.3 `CandidateListItem` | 为一项绘制标签与高亮 | 随候选列表核对选中与提交状态 | `AutoComplete_Commit` |  |
| 11.3 `CompactSpaceAwareAutoComplete` | 在紧凑输入组合放置补全控件 | 打开候选时检查锚点与相邻边界 | `AutoComplete_Commit` |  |
| 12.4 `SegmentedItem` | 给分段项添加文字或图标 | 随本页基础例验证选中呈现 | `Segmented_Switch` |  |
| 12.5 `ComboBoxItem` | 声明一个可选项并读取实际值 | 按键提交并核对禁用项的处理 | `Select_FilterAndCommit` |  |
| 12.5 `SelectOption` | 声明带值及显示名的候选 | 按固定数据核对过滤和选中值 | `Select_FilterAndCommit` |  |
| 12.6 `BindableCascaderOption` | 为级联项绑定显示名和子数据 | 更新子数据并核对最终路径 | `Cascader_SelectPath` |  |
| 12.6 `CascaderViewItem` | 呈现层级面板中的可选节点 | 在面板内递进展开并确认叶子结果 | `Cascader_SelectPath` |  |
| 12.8 `TransferListView` | 展示穿梭列表其中一侧 | 移动前后对账所显示的键 | `Transfer_MoveItems` |  |
| 12.8 `TransferListItem` | 在穿梭列表中选中一行 | 操作后核对行身份与选中状态 | `Transfer_MoveItems` |  |
| 12.8 `TransferTreeView` | 展示穿梭树其中一侧 | 展开后选择并移动子项 | `Transfer_MoveItems` |  |
| 12.8 `TransferTreeViewItem` | 呈现要移动的树节点 | 核对禁用和父子层级状态 | `Transfer_MoveItems` |  |
| 12.8 `TransferRemoveItemButton` | 从目标侧移除一个指定项 | 核对实际移除键和来源集合 | `Transfer_MoveItems` |  |
| 13.4 `CalendarRangeBar` | 在日历中呈现一段固定日期范围 | 改月份后核对与日期单元格的对应范围 | `Calendar_Month` |  |
| 15.1 `UploadTrigger` | 通过触发器加入一个合成文件 | 桌面验证真实原生文件对话框 | `Upload_Queue` | **桌面** · 真实原生文件对话框 |
| 15.1 `UploadDropZone` | 用本地示例文件验证放置目标 | 桌面验证从操作系统文件管理器拖入及取消 | `Upload_Queue` | **桌面** · 从操作系统文件管理器拖入及取消 |
| 15.1 `UploadDefaultDropArea` | 显示默认区域及状态 | 核对拖入与离开反馈，原生来源在桌面验收 | `Upload_Queue` | **桌面** · 涉及原生文件来源时走桌面 |
| 16.1 `FormActionsItem` | 把操作按钮置于表单操作区 | 窄视口下检查标签和操作区边界 | `Form_Basics` |  |
| 16.1 `FormItemDecorator` | 展示字段装饰位置与说明 | 验证正文使用的校验反馈与布局 | `Form_Basics` |  |
| 16.2 `FormValidateFeedback` | 显示一个字段错误 | 修正后观察反馈消失与焦点 | `Order_Edit` |  |
| 16.2 `FormValidatorProvider` | 给字段配置两条验证规则 | 分别触发两条规则后修正，例如空值与长度 | `Order_Edit` |  |
| 17.3 `IconTemplate` | 为一个图标定义复用源 | 同一资源换主题后核对实际呈现 | `Icon_Presentation` |  |
| 17.3 `IconTemplatePresenter` | 在内容区显示一个模板图标 | 随资源基础例对照尺寸与前景 | `Icon_Presentation` |  |
| 17.7 `ImageGlyph` | 在水印中放置一张可分发图像 | 改变覆盖宿主尺寸并核对裁剪 | `QrAndWatermark_Render` |  |
| 17.7 `TextGlyph` | 在水印中呈现合成文字 | 切换字号与可见范围 | `QrAndWatermark_Render` |  |
| 18.1 `CardActionButton` | 在卡片操作区绑定一次命令 | 核对外观与执行时机 | `CardAndGroup_Content` |  |
| 18.1 `CardGridContent` | 在卡片内排列几项数据 | 改变列宽并核对对齐 | `CardAndGroup_Content` |  |
| 18.1 `CardGridItem` | 填充一个卡片网格项 | 随父例验证所在格和交互边界 | `CardAndGroup_Content` |  |
| 18.1 `CardMetaContent` | 显示卡片的标题与摘要 | 缩窄视口后检查长文 | `CardAndGroup_Content` |  |
| 18.1 `CardTabsContent` | 切换卡片内部一项内容 | 核对标签与所显示内容 | `CardAndGroup_Content` |  |
| 18.2 `DescriptionItem` | 为一个字段定义标签与值 | 加长字段后验证换行 | `Descriptions_FieldLayout` |  |
| 18.2 `DescriptionItems` | 按确定顺序生成字段集合 | 变更集合并核对画面 | `Descriptions_FieldLayout` |  |
| 18.3 `CollapseItem` | 展开与收起一块面板 | 核对单开设置下相邻面板状态 | `ExpanderCollapse_Toggle` |  |
| 18.7 `CarouselPage` | 把固定内容置于轮播页 | 切换后对照当前页与指示 | `Carousel_Navigation` |  |
| 18.7 `CarouselNavButton` | 从轮播导航触发一次切换 | 到达边界后检查按钮行为 | `Carousel_Navigation` |  |
| 18.8 `TimelineItem` | 给一个事件定义文字和标记 | 改变节点状态并核对视觉反馈 | `Timeline_Events` |  |
| 18.9 `BorderBeamColorStop` | 为边框动效给出两个颜色停点 | 切换主题后核对正文声明的取值 | `BorderBeam_States` |  |
| 19.1 `ListBoxItem` | 呈现一行带图标和文案的选项 | 区分禁用、选中与焦点 | `ListBox_Selection` |  |
| 19.2 `ListViewItem` | 展开一行可见内容 | 核对组内项与详情关联 | `ListView_Groups` |  |
| 19.3 `TreeViewItem` | 显示层级项并选中 | 核对展开和选择的区别 | `TreeView_LazySelection` |  |
| 19.3 `BindableTreeItemNode` | 将有稳定键的数据绑定到树 | 补载子项后核对路径和状态 | `TreeView_LazySelection` |  |
| 19.3 `TreeViewItemDecoration` | 给节点附加一项装饰 | 切换选中后验证装饰与交互区域 | `TreeView_LazySelection` |  |
| 20.2 `DataGridCheckBoxColumn` | 在一列显示布尔状态 | 切换可编辑状态与只读表现 | `DataGrid_Columns` |  |
| 20.2 `DataGridColumnGroupItem` | 为两列设置共同表头 | 核对分组表头与横滚后的列 | `DataGrid_Columns` |  |
| 20.2 `DataGridOperationColumn` | 在行上提供一个操作 | 核对命令对当前行的身份 | `DataGrid_Columns` |  |
| 20.4 `DataGridSelectionColumn` | 用选择列选择当前行 | 与键盘导航、全选和取消同步检查 | `DataGrid_Selection` |  |
| 20.6 `DataGridDetailExpanderColumn` | 打开一行的详情 | 复验关闭与原行身份 | `DataGrid_RowDetails` |  |
| 20.6 `DataGridRowReorderColumn` | 拖动把手移动一行 | 用稳定键核对顺序和选中保留 | `DataGrid_RowDetails` |  |
| 20.8 `DataGridCell` | 显示一格的模板和焦点状态 | 应用公开 Style 后回验选择及输入 | `DataGrid_Appearance` |  |
| 20.8 `DataGridRow` | 呈现行状态 | 使用行样式并复验相邻行不受影响 | `DataGrid_Appearance` |  |
| 21.1 `SkeletonAvatar` | 用头像大小形成占位 | 加载后与实际头像位置核对 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonButton` | 在操作区预留按钮空间 | 加载后核对尺寸 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonImage` | 显示图像占位 | 保留实际比例并展示装载换图 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonInput` | 在表单中显示输入占位 | 装载后由实际输入接替 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonNode` | 为任意内容显示占位 | 对照骨架和实际内容的几何 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonLine` | 给可见文段预留一行占位 | 变化长度并对齐实际文本 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonParagraph` | 在正文区显示多行占位 | 核对行数及最终段落空间 | `LoadingAndSkeleton_State` |  |
| 21.1 `SkeletonTitle` | 为标题预留一段占位 | 随骨架基础例对照终态 | `LoadingAndSkeleton_State` |  |
| 21.1 `SpinIndicator` | 显示加载指示器 | 减少动效时检查状态可辨认 | `LoadingAndSkeleton_State` |  |
| 21.5 `WindowMessageManager` | 在单顶层展示并关闭一条消息 | 多个独立桌面窗口须按各自所有者验证 | `MessageNotification_Display` | **桌面** · 多个独立桌面窗口的所属关系 |
| 21.5 `WindowNotificationManager` | 将通知呈现在示例宿主 | 多个独立桌面窗口须验定位和各自清理 | `MessageNotification_Display` | **桌面** · 多个独立桌面窗口的定位与清理 |
| 21.5 `MessageCard` | 显示一条消息内容 | 对照不同消息状态和关闭后的堆栈变化 | `MessageNotification_Display` |  |
| 21.5 `NotificationCard` | 展示通知标题、说明和按钮 | 从通知执行一次操作并关闭 | `MessageNotification_Display` |  |
| 21.6 `TourStep` | 声明一次高亮目标和说明 | 逐步走完并验证关闭后的当前步骤 | `Tour_StepNavigation` |  |
| 21.6 `TextTourIndicator` | 显示当前步骤的文本提示 | 换步后核对总数与当前位置 | `Tour_StepNavigation` |  |
| 21.6 `DefaultTourIndicator` | 展示默认的步骤提示 | 随主案例核对步骤状态 | `Tour_StepNavigation` |  |
| 22.2 `ArrowDecoratedBox` | 展示带箭头的弹层内容 | 切换方向后检查箭头和实际锚点 | `Popup_AnchorAndFocus` |  |
| 22.2 `ArrowIndicator` | 在父内容边缘显示箭头 | 随父例核对实际朝向 | `Popup_AnchorAndFocus` |  |
| 22.2 `FlyoutPresenter` | 显示浮层内容体 | 在约束下验证边界与焦点位置 | `Popup_AnchorAndFocus` |  |
| 22.3 `TreeViewFlyoutPresenter` | 6.3.5 起可在 Browser 使用默认呈现器 | 打开后验证展开器及叶子选择 | `Flyout_MenuAndTree` · 使用默认呈现器 |  |
| 22.6 `DialogButton` | 在覆盖层对话框中发出确认结果 | 异步操作后核对关闭与结果 | `Dialog_OverlayResult` |  |
| 22.6 `DialogButtonBox` | 放置具名结果按钮 | 对照取消、确认及初始焦点 | `Dialog_OverlayResult` |  |
| 23.1 `WindowTitleBarButton` | 在真实标题栏触发系统操作 | 核对禁用、窗口状态和焦点 | **桌面** | **桌面** · 完整系统操作 |
| 23.1 `WindowTitleBarToggleButton` | 在真实窗口标题栏显示开关状态 | 用窗口状态验证切换和呈现 | **桌面** | **桌面** · 完整真实窗口状态切换 |
| 23.1 `MacStandardWindowButtons` | 显示真实 macOS 标准按钮配置 | 只在 macOS 核对位置、外观与系统命令 | **桌面** | **桌面** · macOS 原生窗口按钮 |
| 23.2 `SplashProgressBar` | 在内嵌启动内容显示确定进度 | 随真机启动屏验进度到主窗交接 | `Splash_Inline` | **桌面** · 真机启动屏到主窗的进度交接 |
| 8.4 `DashedBorder` | 在一组内容周围画虚线边框 | 核对线宽、圆角与内容边界 | `Separator_Basic` |  |
| 8.4 `PixelAlignedBorder` | 在边框样例中显示细线边界 | 如正文涉及原生缩放，按实际桌面缩放检查线条清晰度 | `Separator_Basic` | **桌面** · 正文声明的真实桌面缩放效果 |

`InfoFlyout` 和 `Palette` 在该发行的 Gallery 是展示入口。信息浮层跟随 22.2 的 Flyout 示例，色板通过当前色彩资源、取值与 ColorPicker 展示。旧手册里的控件名和样例按本轮框架快照中的公开声明重新核对。

## 在线候选主入口

下表为每个控件参考 key 的唯一主嵌入页。第 25 章局部主题 `Theme_ScopedOverride` 和 AI 会话 `AI_ConversationStream` 的主入口继续在[重点演示清单](media-plan.md#在线演示清单)维护。

| 案例 key | 主嵌入页 |
| --- | --- |
| `Layout_Responsive` | [8.9](tasks/CH-08.md) |
| `RangeDatePicker_Confirm` | [13.1](tasks/CH-13.md) |
| `Order_Edit` | [31.3](tasks/CH-31.md) |
| `DataGrid_RangeQuery` | [20.7](tasks/CH-20.md) |
| `Space_Compact` | [8.3](tasks/CH-08.md) |
| `Separator_Basic` | [8.4](tasks/CH-08.md) |
| `Masonry_Resize` | [8.5](tasks/CH-08.md) |
| `Splitter_Resize` | [8.6](tasks/CH-08.md) |
| `SplitView_Toggle` | [8.7](tasks/CH-08.md) |
| `ScrollViewer_NestedScroll` | [8.8](tasks/CH-08.md) |
| `Button_SaveCommand` | [9.1](tasks/CH-09.md) |
| `IconButton_Toggle` | [9.2](tasks/CH-09.md) |
| `HyperLinkButton_Activate` | [9.3](tasks/CH-09.md) |
| `SplitButton_Actions` | [9.4](tasks/CH-09.md) |
| `FloatButton_Scroll` | [9.5](tasks/CH-09.md) |
| `Menu_CommandPaths` | [10.1](tasks/CH-10.md) |
| `NavMenu_Path` | [10.2](tasks/CH-10.md) |
| `Breadcrumb_Path` | [10.3](tasks/CH-10.md) |
| `Steps_Status` | [10.4](tasks/CH-10.md) |
| `Tabs_Selection` | [10.5](tasks/CH-10.md) |
| `Pagination_PageAndSize` | [10.6](tasks/CH-10.md) |
| `TextEdit_Input` | [11.1](tasks/CH-11.md) |
| `SearchEdit_Requests` | [11.2](tasks/CH-11.md) |
| `AutoComplete_Commit` | [11.3](tasks/CH-11.md) |
| `Mentions_Trigger` | [11.4](tasks/CH-11.md) |
| `OtpLineEdit_Paste` | [11.5](tasks/CH-11.md) |
| `NumericInput_Step` | [11.6](tasks/CH-11.md) |
| `SliderAndRate_Value` | [11.7](tasks/CH-11.md) |
| `CheckBox_Selection` | [12.1](tasks/CH-12.md) |
| `RadioOption_Exclusive` | [12.2](tasks/CH-12.md) |
| `ToggleSwitch_States` | [12.3](tasks/CH-12.md) |
| `Segmented_Switch` | [12.4](tasks/CH-12.md) |
| `Select_FilterAndCommit` | [12.5](tasks/CH-12.md) |
| `Cascader_SelectPath` | [12.6](tasks/CH-12.md) |
| `TreeSelect_Filter` | [12.7](tasks/CH-12.md) |
| `Transfer_MoveItems` | [12.8](tasks/CH-12.md) |
| `DateViewer_Inline` | [13.2](tasks/CH-13.md) |
| `TimePicker_Intervals` | [13.3](tasks/CH-13.md) |
| `Calendar_Month` | [13.4](tasks/CH-13.md) |
| `ColorPicker_Gradient` | [14.1](tasks/CH-14.md) |
| `ColorPicker_Inline` | [14.2](tasks/CH-14.md) |
| `Upload_Queue` | [15.1](tasks/CH-15.md) |
| `Form_Basics` | [16.1](tasks/CH-16.md) |
| `Text_Variants` | [17.1](tasks/CH-17.md) |
| `Text_Overflow` | [17.2](tasks/CH-17.md) |
| `Icon_Presentation` | [17.3](tasks/CH-17.md) |
| `AsyncImage_Load` | [17.4](tasks/CH-17.md) |
| `ImagePreviewer_Zoom` | [17.5](tasks/CH-17.md) |
| `Avatar_Variants` | [17.6](tasks/CH-17.md) |
| `QrAndWatermark_Render` | [17.7](tasks/CH-17.md) |
| `TextMotion_Preview` | [17.8](tasks/CH-17.md) |
| `CardAndGroup_Content` | [18.1](tasks/CH-18.md) |
| `Descriptions_FieldLayout` | [18.2](tasks/CH-18.md) |
| `ExpanderCollapse_Toggle` | [18.3](tasks/CH-18.md) |
| `Tag_Selection` | [18.4](tasks/CH-18.md) |
| `Badge_Targets` | [18.5](tasks/CH-18.md) |
| `Statistic_Variants` | [18.6](tasks/CH-18.md) |
| `Carousel_Navigation` | [18.7](tasks/CH-18.md) |
| `Timeline_Events` | [18.8](tasks/CH-18.md) |
| `BorderBeam_States` | [18.9](tasks/CH-18.md) |
| `ListBox_Selection` | [19.1](tasks/CH-19.md) |
| `ListView_Groups` | [19.2](tasks/CH-19.md) |
| `TreeView_LazySelection` | [19.3](tasks/CH-19.md) |
| `FloatableTreeView_Open` | [19.4](tasks/CH-19.md) |
| `DataGrid_Basics` | [20.1](tasks/CH-20.md) |
| `DataGrid_Columns` | [20.2](tasks/CH-20.md) |
| `DataGrid_Selection` | [20.4](tasks/CH-20.md) |
| `DataGrid_RowEditing` | [20.5](tasks/CH-20.md) |
| `DataGrid_RowDetails` | [20.6](tasks/CH-20.md) |
| `DataGrid_Appearance` | [20.8](tasks/CH-20.md) |
| `LoadingAndSkeleton_State` | [21.1](tasks/CH-21.md) |
| `Progress_Variants` | [21.2](tasks/CH-21.md) |
| `EmptyAndResult_States` | [21.3](tasks/CH-21.md) |
| `Alert_Actions` | [21.4](tasks/CH-21.md) |
| `MessageNotification_Display` | [21.5](tasks/CH-21.md) |
| `Tour_StepNavigation` | [21.6](tasks/CH-21.md) |
| `ToolTip_Trigger` | [22.1](tasks/CH-22.md) |
| `Popup_AnchorAndFocus` | [22.2](tasks/CH-22.md) |
| `Flyout_MenuAndTree` | [22.3](tasks/CH-22.md) |
| `PopupConfirm_ConfirmCancel` | [22.4](tasks/CH-22.md) |
| `Drawer_OpenClose` | [22.5](tasks/CH-22.md) |
| `Dialog_OverlayResult` | [22.6](tasks/CH-22.md) |
| `Splash_Inline` | [23.2](tasks/CH-23.md) |
