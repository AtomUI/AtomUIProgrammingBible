---
title: 动效与过渡
---

打开打包备注时，淡入提示浮层从哪里出现。关闭时，淡出结束后浮层才从画面移除。应用也可以允许用户减少动效，或在等待期间取消播放。本章用订单 `ORD-1001` 的备注和交接卡说明如何区分呈现过程、播放结果与业务状态。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2、Ant Design 桌面取值和 Alibaba Sans 6.3.2。

## 27.1 状态过渡

想验证交互反馈时，先在 `Button` 上切换 `IsVisualFeedbackEnabled`，保持命令和可执行条件不变。键盘与指针仍应能执行同一命令。对比整页动效策略时，再单独切换 `EnableMotion`。

按钮悬停、按下和选择变化是现有控件上的状态过渡，通常由 `ControlTheme` 中的选择器和 `Transitions` 描述。使用 AtomUI 的 `TokenTransitions` 时，可让声明了时长令牌的过渡读取目标所在作用域的值。浮层进入和退出则有各自的起点和终点，适合使用 `OpenMotion` 与 `CloseMotion`。需要主动重播、等待或取消一段动效时，可以对已挂载并完成布局的控件调用 `PlayAsync(...)`。

在线例的左侧使用实际的 `Popup`，右侧使用显式播放的交接卡。点击 **Open note**、**Close note** 可以观察淡入与淡出。设置约 1.2 秒的时长是为了便于重放和中断。业务界面可先沿用主题给出的时长。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Theme_MotionLifecycle" height="420" source="true" />

下面的片段将 `NoteAnchor` 作为浮层锚点。完整在线例使用 Browser 覆盖层宿主。`Opened` 表示宿主已经打开，进入动效可以继续播放。`Closed` 表示浮层已经关闭。关闭请求之后，条件合适时会先执行退出动效。

```xml
<atom:Popup PlacementTarget="{Binding #NoteAnchor}"
            ShouldUseOverlayLayer="True" MotionDuration="0:0:1.2">
    <atom:Popup.OpenMotion>
        <atom:FadeInMotion />
    </atom:Popup.OpenMotion>
    <atom:Popup.CloseMotion>
        <atom:FadeOutMotion />
    </atom:Popup.CloseMotion>
    <Border Padding="12" Background="{atom:SharedTokenResource ColorBgElevated}">
        <TextBlock Text="Check seal on ORD-1001." />
    </Border>
</atom:Popup>
```

![动效生命周期示意图。上方依次显示关闭、进入、显示、退出和关闭，下方列出减少动效、取消和目标卸载的终点。](./images/motion-lifecycle.svg)

*动效生命周期示意。上排是浮层的正常路径，下排是显式播放遇到减少动效或中断时的落点。*

## 27.2 减少动效

可将应用的减少动效选项映射到主题种子 `EnableMotion`。例如用 `selection.WithSeed(nameof(DesignToken.EnableMotion), "false")` 生成选择，再通过主题管理器应用。需要在当前视图控制播放时，对浮层设置 `IsMotionEnabled`，对显式播放的目标用 `Motion.SetIsEnabled(...)`。

点击 **Reduce motion** 后再打开或关闭备注。浮层仍显示内容并正常关闭。播放右侧交接卡时，结果显示 `Completed · No animation`。减少动效时可直接应用目标状态，文案、业务动作与可访问的状态提示仍应正常工作。对于显式播放，可以用 `MotionResult.WasAnimated` 区分是否实际播放了帧。

## 27.3 播放中断

若沿用上一节的减少动效设置，先点 **Allow motion**，确认显示 `Motion: enabled`。点击 **Play card fade** 后，趁卡片仍在淡出按 **Cancel fade**。结果为 `Cancelled`，卡片回到没有播放时的值。重播后点击 **Detach card**，该次请求以 `Detached` 收尾。点击 **Attach card**，核对卡片恢复为可用状态，并可再次播放。左侧浮层则能在退出期间切换到减少动效，提前完成正在等待的关闭。

```csharp
using AtomUI.Animations;
using Avalonia.Animation;

var fade = new FadeOutMotion(TimeSpan.FromMilliseconds(1200), fillMode: FillMode.None);
using var playback = new CancellationTokenSource();
// 将 playback.Cancel() 接到当前播放的取消入口。
var result = await fade.PlayAsync(handoffCard, playback.Token);
if (result.IsCompleted && Motion.IsCurrent(handoffCard, result))
{
    // 仅在结果仍是该控件的当前请求时应用后续呈现。
}
```

同一目标上的新请求可以替代旧请求，旧结果为 `Superseded`。在等待之后校验当前请求，再更新界面，避免一次较早完成的操作覆盖现状。`FillMode.None` 让交接卡在播放结束后恢复基础值。若动效用 FillMode 保留了终值，可以在播放已经结束后用 `Motion.Reset(target)` 释放；需要中断时先请求取消并等待播放收尾。

在视图卸载时，取消属于本视图的播放令牌，关闭仍交由该视图负责的浮层，清理应用自己持有的订阅。重新挂载后检查透明度、位置和可操作状态，再触发一次播放。浮层宿主的关闭与显式动效的结束分别观察。 [基础弹层](../controls/overlays-and-dialogs/popups-and-flyouts.md) · [文本动效](../controls/text-and-images/text-motion.md)
