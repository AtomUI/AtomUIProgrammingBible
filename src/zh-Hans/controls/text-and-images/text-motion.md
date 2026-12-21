---
title: 文本动效
---

## 17.8 文本动效

标题在进入视口时显现、状态从等待变成完成、同步中持续扫光，是三种不同的触发条件。自 6.3.3 起，可以分别使用 `TextReveal`、`TextMorph` 和 `TextShimmer`。三者共享 Avalonia 文本排版。对随视口触发的标题，`IsViewportReplayEnabled` 决定离开后再次进入时是否重播。

| 控件 | 可见状态 | 如何驱动 |
| --- | --- | --- |
| `TextReveal` | 标题逐步显现，结束后显示完整文字 | 设置 `Trigger`，可在挂载或进入视口时播放，也可以使用 `Manual` 并调用 `Replay()`。 |
| `TextMorph` | 旧短标签退出，新标签接替；初值静态显示 | 改变 `Text`。快速连续修改时，过渡以最新文字为目标。 |
| `TextShimmer` | 工作状态上有扫动的亮带，停用后回到静态文字 | 用 `IsActive` 表示持续工作是否进行；在业务完成时更新 `Text` 并关闭扫光。 |

在视图中给三个文字控件分别设置起始内容。标题示例用 `Wipe` 展示裁切推进，也可选 `Slide` 或 `Fade`。后两种模式可以通过 `Granularity` 选择整段、按行或按词显现。

```xml
<atom:TextReveal x:Name="Heading" Text="Order summary" Trigger="Manual"
                 Mode="Wipe" MotionDuration="0:0:1.2" />
<atom:TextMorph x:Name="Status" Text="Ready" MotionDuration="0:0:0.8" />
<atom:TextShimmer x:Name="Work" Text="Ready to sync" />
```

按钮分别调用 `Heading.Replay()`、替换 `Status.Text`、切换 `Work.IsActive` 和工作状态文案。需要减少动效时，将三个控件的 `IsMotionEnabled` 设为 `False`，此时仍可读到完整文本。同步是否完成应由应用的实际业务结果决定。

![文本动效示例显示标题显现、短状态切换和同步扫光的运行阶段](./images/text-motion-phases.webp)

图中各阶段取自同一示例。标题在重放约 0.15 秒后仍在显现，短标签在切换约 0.1 秒后重叠交接，工作提示在启用约 0.4 秒后出现扫光。

### 在线操作

点击 **Replay heading** 重放标题。点击 **Switch label** 在 `Ready` 和 `Queued` 之间切换。点击 **Start sync** 查看持续提示，再点击 **Finish sync**，核对完成文本与停止状态。启用 **Reduce motion** 后重做三项操作。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TextMotion_Preview" height="470" source="true" />
