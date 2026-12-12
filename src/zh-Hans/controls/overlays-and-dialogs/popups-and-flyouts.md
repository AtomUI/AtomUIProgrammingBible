---
title: 基础弹层
---

## 22.2 基础弹层

给订单附加简短提示或输入入口时，先明确锚点、承载方式和焦点。示例一边用 `Popup` 直接管理这些行为，一边用 `FlyoutHost` 组合触发按钮和 `Flyout` 内容。

| 控件 | 用法 |
| --- | --- |
| `Popup` | 设置 `PlacementTarget`、`RequestedPlacement` 与 `IsOpen`，由应用安排何时打开、怎样聚焦。 |
| `FlyoutHost` | 把宿主内容和它的 `Flyout` 组合起来。设置 `Trigger` 指定打开方式。 |
| `Flyout` | 通过 `Content` 提供浮层内容，也可用 `ShowAt(anchor)` 和 `Hide()` 显式控制。 |

### 给原始 Popup 指定焦点

将边注输入放进 `Popup`，把它的锚点指向打开按钮。示例使用覆盖层并开启外部点击关闭。打开后将焦点送到输入框，关闭后还给原按钮。输入框观测到 Esc 时，由应用设置 `IsOpen = false`。

```xml
<atom:Button x:Name="RawAnchor" Content="Open popup" Click="OpenPopup" />
<atom:Popup x:Name="RawPopup" PlacementTarget="{Binding #RawAnchor}"
            RequestedPlacement="BottomEdgeAlignedLeft"
            ShouldUseOverlayLayer="True" IsLightDismissEnabled="True">
    <atom:LineEdit x:Name="Note" Width="248" Text="Check seal" />
</atom:Popup>
```

### 将触发与内容组合

当浮层内容随按钮打开时，使用 `FlyoutHost Trigger="Click"` 承载按钮，并把内容放在 `FlyoutHost.Flyout`。要展示箭头可设置 `IsArrowVisible`。内置呈现器负责组织常见浮层结构；自行绘制带箭头的容器时，可按需求使用 `ArrowDecoratedBox` 和 `ArrowIndicator`。

覆盖层由当前顶层的弹出层承载，定位需遵守宿主边界。原生 Popup 的屏幕边缘、裁剪和焦点由 macOS 原生场景另验。

![Popup 锚定在打开按钮下方，弹层中的备注输入框处于焦点状态](./images/popup-host-and-focus.webp)

### 在线操作

点击 **Open popup** 后直接键入备注。用 **Close popup** 或 Esc 关闭，核对 **Focus: popup anchor**。再打开 **Open flyout** 并关闭，确认焦点回到该浮层的触发按钮。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Popup_AnchorAndFocus" height="414" source="true" />
