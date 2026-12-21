---
title: 统计值
---

## 18.6 统计值

`Statistic` 可以同时放置标题、数值与单位。`StatisticCountUp` 用动画呈现数值变动，`TimerStatistic` 则按时钟更新显示。示例在同一行分别显示发货重量、装箱件数和封签倒计时。

```xml
<atom:Statistic x:Name="Weight" Header="Shipment weight"
                Precision="2" ValueSuffixAddOn="kg" />
<atom:Statistic Header="Packed units">
    <atom:StatisticCountUp x:Name="Packed" />
</atom:Statistic>
<atom:TimerStatistic x:Name="Deadline" Header="Seal deadline"
                     Format="mm\:ss" CountdownFinished="DeadlineReached" />
```

在代码隐藏中给 `Weight.Value` 赋数值 `1248.5`，按两位小数显示为 `1,248.50 kg`。可用 `GroupSeparator`、`DecimalSeparator` 调整分隔符，也可以让 `Formatter` 接收 `StatisticFormatContext`。需要读回显示结果时看 `EffectiveContent`，业务计算仍用原始 `Value`。

用 `Packed.EndValue = 240` 启动递增。控件可见时改变目标，动画从当时显示的数值接续。金额、数量等业务值应保存在数据模型中，展示使用的中间帧由控件生成。

用 `Deadline.Value = DateTime.Now.AddSeconds(5)` 设定未来的截止时间。计时器格式化回调收到 `TimerStatisticFormatContext`，`RefreshInterval` 的单位为毫秒。到达截止时间时，倒计时停在零并引发 `CountdownFinished`，应用可在 `DeadlineReached` 中更新状态。若设置过去的时间，控件会显示从该时刻起已经经过的时间。

![重量保持两位小数并带单位，装箱件数已到目标值，封签倒计时仍在运行](./images/statistic-variants.webp)

### 在线操作

点击 **Change weight** 查看格式随输入值更新。点击 **Set packed target**，观察数值到达 240，再点击一次改为 360。启动 **Start 5 s timer**，核对倒计时到零后显示 **Deadline reached**。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Statistic_Variants" height="380" source="true" />
