---
title: 响应式断点
---

## 8.9 响应式断点

把订单布局嵌入侧栏或网页内嵌预览时，应以该区域的实际宽度判断是不是需要换行。`AtomUI.Controls.MediaBreakPointIndicator` 是无可见内容的断点指示控件。`MediaBreakPoint` 保存已解析的结果，值变更后触发 `MediaBreakPointChanged`。

AtomUI 桌面 `Window` 用命名查询容器关联主题断点，查询根据主题提供的屏幕宽度 Token 更新。自定义宿主可以实现 `IMediaBreakAwareControl` 发布本地断点，`Row` 会读取最近的宿主。接入时先读当前值，再监听变化。重复订阅同一宿主时要随作用域释放。 [指示控件源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/MediaQuery/MediaBreakPointIndicator.cs) · [窗口主题断点注册](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Window/MediaBreakPointThemeBootstrapper.cs)

### 让栅格响应同一断点

示例的 Browser 视图只使用两个本地宽度区间。在 `OnScopeSizeChanged` 中，从 `e.NewSize.Width` 取同一容器的实际宽度，更新指示结果并发布给局部后代。

```csharp
var width = e.NewSize.Width;
Indicator.MediaBreakPoint = width >= 576 ? MediaBreakPoint.Small : MediaBreakPoint.ExtraSmall;
Scope.PublishBreakpoint(Indicator.MediaBreakPoint);
```

`PreviewScope` 在发布前保存新值，再发出 `MediaBreakPointChanged`。行列栅格使用该结果选择 `Xs` 与 `Sm`，FlexPanel 根据自己的可用宽度与子项基础尺寸换行。两者共用容器，读者可以通过宽度读数区分两种机制。

先看 Wide 时的宽度、断点和 Flex 行数。点 Compact，宽度变成 504 DIP，栅格已经换行，三个 Flex 项还放得下。点击 Narrow，观察两列换成上下排列、Flex 项换行。恢复 Wide，确认布局回到起点。 [行列栅格的宽窄对照](./grid.md) · [弹性布局的宽窄对照](./flex-panel.md)

### 把剩余宽度留给主区

6.4.0-preview.1 新增 `AtomUI.Controls.AdaptiveLayout`。要让操作区逐步收窄，同时把「编辑发货信息」换成短入口，可以在 `MainView.axaml` 的同一容器里放两个 `AdaptivePane`。下方节选省略装饰和点击处理。

```xml
<atom:AdaptiveLayout Height="44">
    <atom:AdaptivePane>
        <TextBlock Text="Dispatch order" />
    </atom:AdaptivePane>
    <atom:AdaptivePane GrowthRange="400,600" RevealWidth="160"
                       CompactRevealWidth="64" RestoreDelta="16">
        <atom:AdaptivePane.CompactContent>
            <atom:Button Content="Edit" />
        </atom:AdaptivePane.CompactContent>
        <atom:Button Content="Edit shipment" />
    </atom:AdaptivePane>
</atom:AdaptiveLayout>
```

`GrowthRange` 的两个数是**宿主宽度**。从 400 到 600 DIP，右侧槽位从 0 增到 200 DIP，再往上保持 200。非空布局中恰好一个面板不设增长区间，它接收剩余宽度。多个区间可以首尾相接，不能重叠。给面板内部内容设边距，保留槽位的自动宽度和横向拉伸。

| 在 780 DIP 预览中依次点击 | 宿主宽度 | 要观察的行为 |
| --- | --- | --- |
| Wide | 720 | 右侧宽 200，点击 Edit shipment，主区变为 Editing shipment。 |
| Compact | 504 | 右侧宽 104，只显示 Edit，主区状态保持。 |
| Narrow | 400 | 右侧宽 0，入口收起。 |
| Wide | 720 | 长按钮恢复，可再次点击结束编辑。 |

![504 DIP 下主区仍显示 Editing shipment，右侧切换为 Edit，栅格换行而 Flex 保持一行](./images/adaptive-compact.webp)

`RevealWidth` 和 `CompactRevealWidth` 比较的是面板自己得到的宽度。缩小时低于 160 就失去完整展示，恢复时需达到 176。`RestoreDelta` 只影响恢复时机。布局完成后读 `ContentState`，若需判断入口是否仍可见，还要看 `IsContentVisible`。焦点可能随内容隐藏时，把 `FocusFallback` 指向持续可用的控件。[分配规则](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/AdaptiveLayout/AdaptiveLayout.cs) · [面板契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/AdaptiveLayout/AdaptivePane.cs)

在 C# 中，`GrowthRange` 的类型为 `PaneGrowthRange?`。`ContentState` 返回 `AdaptivePaneState`，在示例的三档宽度依次读到 `Expanded`、`Compact`、`Collapsed`。紧凑状态下宽度仍可能不足以容纳短入口，要同时检查 `IsContentVisible`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Layout_Responsive" height="498" source="true" />
