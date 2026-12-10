---
title: 响应式断点
---

## 8.9 响应式断点

把订单布局嵌入侧栏或网页内嵌预览时，应以该区域的实际宽度判断是不是需要换行。`AtomUI.Controls.MediaBreakPointIndicator` 是无可见内容的断点指示控件。`MediaBreakPoint` 保存已解析的结果，值变更后触发 `MediaBreakPointChanged`。

AtomUI 桌面 `Window` 用命名查询容器关联主题断点，查询根据主题提供的屏幕宽度 Token 更新。自定义宿主可以实现 `IMediaBreakAwareControl` 发布本地断点，`Row` 会读取最近的宿主。接入时先读当前值，再监听变化。重复订阅同一宿主时要随作用域释放。 [指示控件源码](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Controls/MediaQuery/MediaBreakPointIndicator.cs) · [窗口主题断点注册](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Desktop.Controls/Window/MediaBreakPointThemeBootstrapper.cs)

示例的 Browser 视图只使用两个本地宽度区间。在 `OnScopeSizeChanged` 中，从 `e.NewSize.Width` 取同一容器的实际宽度，更新指示结果并发布给局部后代。

```csharp
var width = e.NewSize.Width;
Indicator.MediaBreakPoint = width >= 576 ? MediaBreakPoint.Small : MediaBreakPoint.ExtraSmall;
Scope.PublishBreakpoint(Indicator.MediaBreakPoint);
```

`PreviewScope` 在发布前保存新值，再发出 `MediaBreakPointChanged`。行列栅格使用该结果选择 `Xs` 与 `Sm`，FlexPanel 根据自己的可用宽度与子项基础尺寸换行。两者共用容器，读者可以通过宽度读数区分两种机制。

先看 Wide 时的宽度、断点和 Flex 行数。点击 Narrow，观察两列换成上下排列、Flex 项换行。恢复 Wide，确认布局回到起点。 [行列栅格的宽窄对照](./grid.md) · [弹性布局的宽窄对照](./flex-panel.md)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Layout_Responsive" height="435" source="true" />
