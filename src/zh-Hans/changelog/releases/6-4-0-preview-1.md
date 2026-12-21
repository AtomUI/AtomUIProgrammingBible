---
title: 6.4.0-preview.1
---

**2026 年 12 月 20 日 · 预览版 · Avalonia 12.2.2**　从 [6.3.5](./6-3-5.md) 升级时，先把应用和自建控件一起加入编译检查。即便业务代码没有调用新成员，旧二进制仍可能引用已删除的类型、属性字段或构造函数。

## 先确定升级范围

1. 在应用、扩展和集中版本文件中统一 AtomUI 控件、设计语言、取值包、生成器及配套翻译包的版本。独立字体仍用 6.3.2。运行库提供 .NET 8、10、11 资产。[安装与注册](../../appendices/packages-and-registration.md)
2. 检查 AXAML、样式选择器、反射字符串和编译绑定。重新生成主题和注册数据，重编全部消费程序集。自建 Gallery 才需单独核对 GalleryKit 及生成器的来源。[逐程序集变化](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api/overview.md)
3. 用旧数据副本运行新应用。保留旧发布目录和原格式文件到回验结束。Browser 应重新发布完整静态目录，包括 `AtomUI.Native.lib.module.js`。[转换与回退](../../extensions-and-deployment/migration-and-compatibility.md)

## 按现有代码定位改动

| 在 6.3.5 中查找 | 预览版的用法及检查点 |
| --- | --- |
| `SharedTokenKind`、`*TokenKind` | 改用 `SharedTokenKey` 和各控件的 `*TokenKey`。含种子回调的选择交给 `IThemeManager.ResolveSelection`。[局部主题](../../theming-and-localization/tokens-and-scoped-theming.md) |
| `IsAllowClear`、`IsEnableRevealButton` | 文本编辑器改用 `IsClearButtonEnabled`、`IsRevealButtonEnabled`。`Rate.IsAllowClear` 保留。修改绑定时也检查同名属性字段。[输入框](../../controls/text-and-numeric-input/text-input.md) |
| `Lines`、`SearchButtonText`、`AsyncLoadDebounce` | 多行高度用 `PreferredLines`，搜索按钮用 `SearchButtonContent`，补全请求用 `QueryDelay`。试一次先发后到的请求。[候选提交](../../controls/text-and-numeric-input/auto-complete.md) |
| `RangeStartSelectedDate`、`RangeEndSelectedDate` | 绑定 `SelectedRange`，日期区间允许缺一端。时间区间只有两端都存在才有值，单个时刻用 `TimeOnly?`。[日期](../../controls/date-and-time/date-picker.md) · [时间](../../controls/date-and-time/time-picker.md) |
| `BatchCompleted`、`AutoUpload` | 用 `AdmissionCompleted`、`IsAutoUploadEnabled`。分别检查准入集合和每次传输的 `UploadAttemptResult.Status`。[上传任务](../../controls/file-upload/upload-tasks.md) |
| `ShouldValidateHiddenItems`、`WarningOnly` | 校验范围用 `ValidateScope`，单项用 `IsValidatedWhenHidden`。警告规则用 `IsWarningOnly`。[字段校验](../../controls/forms/validation.md) |
| `AutoGenerateColumns`、`CanUserSortColumns`、`OnFilter` | 表格用 `IsColumnAutoGenerationEnabled`、`IsUserColumnSortingEnabled`，列筛选用 `FilterEvaluator` 和 `SetFilter`。验证筛选后行键与表头状态。[表格查询](../../controls/data-grid/query.md) |
| `ListView.IsSelectable`、`PrepareListBoxItem` | 列表选择权限用 `SelectionAccess`，ListBox 的准备逻辑移到 `PrepareContainerForItemOverride`。翻页后检查回收行。[内容列表](../../controls/lists-and-trees/list-view.md) |
| `IsShowTotalInfo`、依赖初始化时的分页事件 | 设置 `IsTotalInfoVisible`，显式加载第一页。页码与显示范围从 1 开始。[分页](../../controls/navigation/pagination.md) |
| `NavNodeKey`、`NavNode.Children.Add` | 用 `EntityKey` 保存键，修改 `Entries`。清空键用可空值。[导航菜单](../../controls/navigation/nav-menu.md) |
| `ShouldUseOverlayPopup`、`RequestedPlacement` | 在弹层所属控件选 `PopupHostMode`，在 Popup 上用 `Placement` 指定方位。[弹层](../../controls/overlays-and-dialogs/popups-and-flyouts.md) |
| `PushOffsetPercent`、`IsShowMask` | 抽屉用 `PushDistance` 和 `IsMaskVisible`，例如 0.18 对应 `18%`。试一次子抽屉开关。[抽屉](../../controls/overlays-and-dialogs/drawer.md) |
| `DialogStandardButtons`、`MessageBoxStyle`、`IsPauseOnHover` | 标准按钮用标志组合，消息框图标用 `MessageBoxKind`，通知悬停用 `HoverPauseMode`。[对话框](../../controls/overlays-and-dialogs/dialog-and-message-box.md) · [通知](../../controls/loading-and-feedback/message-and-notification.md) |
| `TrailColor`、`MoveSpeed`、`HighlightWords` | 进度轨道改为 `RailBrush`，滚动速度用每秒 DIP 表示的 `ScrollSpeed`，高亮词用 `HighlightText`。[进度](../../controls/loading-and-feedback/progress.md) · [长文本](../../controls/text-and-images/long-text.md) |

## 在应用中回验

- 把[自适应布局](../../controls/layout-containers/breakpoints.md)从宽屏缩到只剩主区，再拉宽。核对紧凑入口和焦点去向。
- 从固定亮色切到跟随系统，再更改系统外观。打开同一视图模型驱动的缓存页签，分别检查标题模板和内容模板。
- 在[订单查询](../../order-workbench/order-query.md)中只填一端日期，再清空和翻页。打开编辑抽屉，取消一次，保存一次。删除时分别验证取消和确认。
- 在正式使用的宿主上验证弹层关闭与输入法。使用裁剪或 NativeAOT 时，从新发布目录启动并切换语言及主题。

[发行日志](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/CHANGELOG.zh-CN.md#640-preview1) · [完整迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md) · [桌面控件包](https://www.nuget.org/packages/AtomUI.Desktop.Controls/6.4.0-preview.1)
