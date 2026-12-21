# DEMO-01 按需交付在线演示

| 字段 | 值 |
| --- | --- |
| 类型与负责方 | 共享。示例作者与 Showcase 维护者。 |
| 状态 | 进行中 |
| 离线交付 | [已完成](../deliverables.md#离线版交付)。本卡的进行中状态仅指站点工作。 |
| 需求 | [R07](../requirements.md) |
| 前置产物 | [BASE-01](BASE-01.md) |

## 交付

按[逐控件演示规划](../control-demo-plan.md)推进在线候选，基础例、进阶场景和桌面专属用法各有归属。先用保存按钮跑通 Browser、Showcase 与手册嵌入，再按章推进可复用的基础例。案例在对应本地路径验证通过后可独立推进，按 key 固定案例 ref、提交及实际快照。正文继续按本地步骤交付。

## 验收

目标环境快照可解析且允许启动，候选阅读器内实际完成案例表中的操作、重置、离页与返回。复核明暗封面、源码白名单、下载内容和运行状态。正式使用前记录站点和案例发布授权。案例链路未签收时保留对应读者步骤与图文。

## 证据

示例库和正文各有 91 个独立案例，按 key 一一对应。前批证据见 [BASE-03](BASE-03.md#本轮手册适配)，增量交互及目录核对见[本轮技术核对](BOOK-02.md#本轮技术核对)。本轮随手册交付本地运行文件和源码。下表保留站点候选的状态。

下表登记[优先案例](../media-plan.md#在线演示清单)。其余基础候选从[唯一主入口清单](../control-demo-plan.md#在线候选主入口)领取。开始制作时按 key 增记本表一行，登记实际制品和验收结果。

| 案例 key | 批次 | 主嵌入页 | 状态 | 运行证据 |
| --- | --- | --- | --- | --- |
| `Button_SaveCommand` | 首批纵切 | [9.1](CH-09.md) | 本地已验，待候选发布 | [CH-09](CH-09.md#证据) |
| `IconButton_Toggle` | 第 9 章 | [9.2](CH-09.md) | 本地已验，待候选发布 | [CH-09](CH-09.md#证据) |
| `HyperLinkButton_Activate` | 第 9 章 | [9.3](CH-09.md) | 本地已验，待候选发布 | [CH-09](CH-09.md#证据) |
| `SplitButton_Actions` | 第 9 章 | [9.4](CH-09.md) | 本地已验，待候选发布 | [CH-09](CH-09.md#证据) |
| `FloatButton_Scroll` | 第 9 章 | [9.5](CH-09.md) | 本地已验，待候选发布 | [CH-09](CH-09.md#证据) |
| `DataGrid_RowEditing` | 首批纵切 | [20.5](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `Order_Edit` | 首批纵切 | [31.3](CH-31.md) | 本地已验，待候选发布 | [CH-31](CH-31.md#在线例与截图复验) |
| `RangeDatePicker_Confirm` | 基础交互 | [13.1](CH-13.md) | 本地已验，待候选发布 | [CH-13](CH-13.md#证据) |
| `DateViewer_Inline` | 第 13 章 | [13.2](CH-13.md) | 本地已验，待候选发布 | [CH-13](CH-13.md#证据) |
| `TimePicker_Intervals` | 第 13 章 | [13.3](CH-13.md) | 本地已验，待候选发布 | [CH-13](CH-13.md#证据) |
| `Calendar_Month` | 第 13 章 | [13.4](CH-13.md) | 本地已验，待候选发布 | [CH-13](CH-13.md#证据) |
| `SplitView_Toggle` | 第 8 章 | [8.7](CH-08.md) | 6.3.5 本地已验，待候选发布 | [平台核对](BASE-03.md#本轮手册适配) |
| `ScrollViewer_NestedScroll` | 基础交互 | [8.8](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Layout_Responsive` | 基础交互 | [8.9](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Space_Compact` | 第 8 章 | [8.3](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Separator_Basic` | 第 8 章 | [8.4](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Masonry_Resize` | 第 8 章 | [8.5](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Splitter_Resize` | 第 8 章 | [8.6](CH-08.md) | 本地已验，待候选发布 | [CH-08](CH-08.md#证据) |
| `Tabs_Selection` | 基础交互 | [10.5](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `Menu_CommandPaths` | 第 10 章 | [10.1](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `NavMenu_Path` | 第 10 章 | [10.2](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `Breadcrumb_Path` | 第 10 章 | [10.3](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `Steps_Status` | 第 10 章 | [10.4](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `Pagination_PageAndSize` | 第 10 章 | [10.6](CH-10.md) | 本地已验，待候选发布 | [CH-10](CH-10.md#证据) |
| `TextEdit_Input` | 第 11 章 | [11.1](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `SearchEdit_Requests` | 第 11 章 | [11.2](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `AutoComplete_Commit` | 基础交互 | [11.3](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `Mentions_Trigger` | 第 11 章 | [11.4](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `OtpLineEdit_Paste` | 第 11 章 | [11.5](CH-11.md) | 6.3.5 键入、粘贴和输入法提交本地已验，待候选发布 | [平台核对](BASE-03.md#本轮手册适配) |
| `NumericInput_Step` | 第 11 章 | [11.6](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `SliderAndRate_Value` | 第 11 章 | [11.7](CH-11.md) | 本地已验，待候选发布 | [CH-11](CH-11.md#证据) |
| `CheckBox_Selection` | 第 12 章 | [12.1](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `RadioOption_Exclusive` | 第 12 章 | [12.2](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `ToggleSwitch_States` | 第 12 章 | [12.3](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `Segmented_Switch` | 第 12 章 | [12.4](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `Select_FilterAndCommit` | 基础交互 | [12.5](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `Cascader_SelectPath` | 第 12 章 | [12.6](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `TreeSelect_Filter` | 第 12 章 | [12.7](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `Transfer_MoveItems` | 基础交互 | [12.8](CH-12.md) | 本地已验，待候选发布 | [CH-12](CH-12.md#证据) |
| `ColorPicker_Gradient` | 基础交互 | [14.1](CH-14.md) | 本地已验，待候选发布 | [CH-14](CH-14.md#证据) |
| `ColorPicker_Inline` | 第 14 章 | [14.2](CH-14.md) | 本地已验，待候选发布 | [CH-14](CH-14.md#证据) |
| `Upload_Queue` | 第 15 章 | [15.1](CH-15.md) | 本地已验，待候选发布 | [CH-15](CH-15.md#证据) |
| `Form_Basics` | 第 16 章 | [16.1](CH-16.md) | 本地已验，待候选发布 | [CH-16](CH-16.md#证据) |
| `Text_Variants` | 第 17 章 | [17.1](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `Text_Overflow` | 第 17 章 | [17.2](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `Icon_Presentation` | 第 17 章 | [17.3](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `AsyncImage_Load` | 第 17 章 | [17.4](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `ImagePreviewer_Zoom` | 第 17 章 | [17.5](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `Avatar_Variants` | 第 17 章 | [17.6](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `QrAndWatermark_Render` | 第 17 章 | [17.7](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `TextMotion_Preview` | 第 17 章 | [17.8](CH-17.md) | 本地已验，待候选发布 | [CH-17](CH-17.md#证据) |
| `CardAndGroup_Content` | 第 18 章 | [18.1](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Descriptions_FieldLayout` | 第 18 章 | [18.2](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `ExpanderCollapse_Toggle` | 第 18 章 | [18.3](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Tag_Selection` | 第 18 章 | [18.4](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Badge_Targets` | 第 18 章 | [18.5](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Statistic_Variants` | 第 18 章 | [18.6](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Carousel_Navigation` | 第 18 章 | [18.7](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `Timeline_Events` | 第 18 章 | [18.8](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `BorderBeam_States` | 第 18 章 | [18.9](CH-18.md) | 本地已验，待候选发布 | [CH-18](CH-18.md#证据) |
| `ListBox_Selection` | 第 19 章 | [19.1](CH-19.md) | 本地已验，待候选发布 | [CH-19](CH-19.md#证据) |
| `ListView_Groups` | 第 19 章 | [19.2](CH-19.md) | 本地已验，待候选发布 | [CH-19](CH-19.md#证据) |
| `TreeView_LazySelection` | 专题 | [19.3](CH-19.md) | 本地已验，待候选发布 | [CH-19](CH-19.md#证据) |
| `FloatableTreeView_Open` | 第 19 章 | [19.4](CH-19.md) | 本地已验，待候选发布 | [CH-19](CH-19.md#证据) |
| `DataGrid_Basics` | 第 20 章 | [20.1](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `DataGrid_Columns` | 第 20 章 | [20.2](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `DataGrid_Selection` | 第 20 章 | [20.4](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `DataGrid_RowDetails` | 第 20 章 | [20.6](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `DataGrid_RangeQuery` | 专题 | [20.7](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `DataGrid_Appearance` | 第 20 章 | [20.8](CH-20.md) | 本地已验，待候选发布 | [CH-20](CH-20.md#证据) |
| `LoadingAndSkeleton_State` | 第 21 章 | [21.1](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `Progress_Variants` | 第 21 章 | [21.2](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `EmptyAndResult_States` | 第 21 章 | [21.3](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `Alert_Actions` | 第 21 章 | [21.4](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `MessageNotification_Display` | 第 21 章 | [21.5](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `Tour_StepNavigation` | 专题 | [21.6](CH-21.md) | 本地已验，待候选发布 | [CH-21](CH-21.md#证据) |
| `ToolTip_Trigger` | 第 22 章 | [22.1](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `Popup_AnchorAndFocus` | 专题 | [22.2](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `Flyout_MenuAndTree` | 第 22 章 | [22.3](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `PopupConfirm_ConfirmCancel` | 第 22 章 | [22.4](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `Drawer_OpenClose` | 第 22 章 | [22.5](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `Dialog_OverlayResult` | 第 22 章 | [22.6](CH-22.md) | 本地已验，待候选发布 | [CH-22](CH-22.md#证据) |
| `Splash_Inline` | 第 23 章 | [23.2](CH-23.md) | 本地已验，待候选发布 | [CH-23](CH-23.md#证据) |
| `Theme_DesignLanguages` | 第 24 章 | [24.3](CH-24.md) | 本地已验，待候选发布 | [CH-24](CH-24.md#证据) |
| `Theme_ScopedOverride` | 专题 | [25.3](CH-25.md) | 本地已验，待候选发布 | [CH-25](CH-25.md#证据) |
| `Theme_SemanticParts` | 第 26 章 | [26.3](CH-26.md) | 本地已验，待候选发布 | [CH-26](CH-26.md#证据) |
| `Theme_MotionLifecycle` | 第 27 章 | [27.1](CH-27.md) | 本地已验，待候选发布 | [CH-27](CH-27.md#证据) |
| `Theme_FontsAndIcons` | 第 28 章 | [28.2](CH-28.md) | 本地已验，待候选发布 | [CH-28](CH-28.md#证据) |
| `Localization_OrderLayout` | 第 29 章 | [29.2](CH-29.md) | 本地已验，待候选发布 | [CH-29](CH-29.md#证据) |
| `OrderWorkbench_Query` | 第 30 章 | [30.2](CH-30.md) | 本地已验，待候选发布 | [CH-30](CH-30.md#在线例与截图复验) |
| `AI_ConversationStream` | 专题 | [38.3](CH-38.md) | 本地已验 | [验收](BOOK-02.md#本轮技术核对) |


### 6.3.5 适配前的发布记录

第 8 章的六项已推送至 `AtomUIManualExamples` 的 `release/6.0`，远端读回为 [50333724d840e0aa4340bd307fe2ef2bf30f7f29](https://github.com/AtomUI/AtomUI.ManualExamples/commit/50333724d840e0aa4340bd307fe2ef2bf30f7f29)。目标环境的活动快照、封面和公开解析、启动与离页读回仍待登记。原计划的 `SplitView_Toggle` 依据 6.3.3 平台声明转为桌面例，详情见 [CH-08](CH-08.md#证据)。


第 9 章五项已推送至 `AtomUIManualExamples` 的 `release/6.0`，远端读回为 [c468d446d831209c26e5d3e343d67be654c824d1](https://github.com/AtomUI/AtomUI.ManualExamples/commit/c468d446d831209c26e5d3e343d67be654c824d1)。单项目构建、独立 Browser 启动及代表动作已验证。Showcase 活动快照、公开预览及文章内读回待登记。 [CH-09](CH-09.md#证据)


第 10 章六项与示例库的英文字体修正已推送至 `AtomUIManualExamples` 的 `release/6.0`，远端读回为 [a1b176c53e5406ca119f82ae09fe31396ec222f8](https://github.com/AtomUI/AtomUI.ManualExamples/commit/a1b176c53e5406ca119f82ae09fe31396ec222f8)。第 10 章使用已发布的 AtomUI 6.3.4，沿用原有案例 key。项目锁文件、独立 Browser 启动和代表动作已验证。Showcase 活动快照及公开启动读回待登记。 [CH-10](CH-10.md#证据)

第 11 章六个 Browser 示例固定于 `AtomUIManualExamples` 的 `release/6.0` 提交 [fd3dab9113d3494cf7bf17c1d00d209f9614b195](https://github.com/AtomUI/AtomUI.ManualExamples/commit/fd3dab9113d3494cf7bf17c1d00d209f9614b195)。验证码使用手册仓库内的桌面项目。构建与本地运行见 [CH-11](CH-11.md#证据)。Showcase 活动快照及公开启动读回待登记。

第 12 章八个示例与第 13 章四个示例固定于 `AtomUIManualExamples` 的 `release/6.0` 提交 [2d62b6b1ef77675d3356e5692181c14e4a304407](https://github.com/AtomUI/AtomUI.ManualExamples/commit/2d62b6b1ef77675d3356e5692181c14e4a304407)。构建及本地交互见 [CH-12](CH-12.md#证据) 和 [CH-13](CH-13.md#证据)。Showcase 活动快照及公开启动读回待登记。

第 14 章两个颜色选择示例与第 15 章共用的上传队列示例固定于 `AtomUIManualExamples` 的 `release/6.0` 提交 [db4196ff318d7a157172d0838e780bb94baa7c2c](https://github.com/AtomUI/AtomUI.ManualExamples/commit/db4196ff318d7a157172d0838e780bb94baa7c2c)。构建及本地交互见 [CH-14](CH-14.md#证据) 和 [CH-15](CH-15.md#证据)。Showcase 活动快照及公开启动读回待登记。
