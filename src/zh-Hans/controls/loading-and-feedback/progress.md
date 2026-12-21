---
title: 进度
---

## 21.2 进度

派送任务已经完成 60% 时，可以按空间和阅读习惯选择四种控件。让所有视图使用同一组 `Minimum`、`Maximum` 和 `Value`，才能比较显示形状及阶段含义。

| 控件 | 常用设置 |
| --- | --- |
| `ProgressBar` | 线形显示，使用 `Orientation` 切换水平或垂直。 |
| `StepsProgressBar` | 用 `Steps` 划分等距进度段，适合呈现可数的阶段。 |
| `CircleProgress` | 用环形区域显示进度。需要分段环时可配置 `StepCount` 和 `StepGap`。 |
| `DashboardProgress` | 带缺口的环。用 `DashboardGapPosition` 和 `GapDegree` 调整缺口方向与角度。 |

```xml
<atom:ProgressBar Minimum="0" Maximum="100" Value="{Binding #Screen.TaskProgress}" />
<atom:StepsProgressBar Steps="5" Value="{Binding #Screen.TaskProgress}" />
<atom:CircleProgress Value="{Binding #Screen.TaskProgress}" />
<atom:DashboardProgress Value="{Binding #Screen.TaskProgress}"
                        DashboardGapPosition="Bottom" GapDegree="75" />
```

示例把目标值放在根视图 `Screen` 的 `TaskProgress` 上，四个控件分别绑定该值。控件可以对 `Value` 播放过渡，界面的业务状态文字也读取同一个任务值。

想把已完成部分设为绿色、剩余部分保留浅灰色，在同一进度条上设置两种画刷。`StrokeThickness` 控制粗细。分段进度可用 `StepBrushes` 按段给色，计算出的分段值由控件维护。

```xml
<atom:ProgressBar Minimum="0" Maximum="100" Value="60"
                  StrokeBrush="#16835E" RailBrush="#E9EDF2" StrokeThickness="8" />
```

`IsProgressInfoVisible` 控制数值说明是否可见，`ProgressTextFormat` 可调整说明的格式。可测量任务用实际已处理量更新绑定值；总量未知时可使用 `IsIndeterminate` 表示正在处理。设置 `Status="Exception"` 会显示异常取值，业务界面还可提供原因和后续处理说明。

![四种进度控件共用同一数值，分别呈现线形、分段、环形和带缺口的仪表盘](./images/progress-variants.webp)

### 在线操作

初始四种进度均为 60%，五段式填充三段。点击 **Advance to 80%**，核对四个控件同时更新。点击 **Vertical line** 对照线形方向，点击 **Mark interruption** 查看异常取值与状态文字。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Progress_Variants" height="456" source="true" />
