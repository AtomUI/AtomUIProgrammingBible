---
title: 开关
---

## 12.3 开关

用户打开配送通知后，`ToggleSwitch.IsChecked` 立即反映新选择。服务端确认之前用 `IsLoading` 阻止再次切换。分别用 `OnContent`、`OffContent` 给出两种状态的文字，`OnContentOffset` 和 `OffContentOffset` 是布局计算出的只读结果。

切换时分别观察底色、滑块和文字。`SwitchTrack` 画轨道，`SwitchKnob` 承载滑块及加载提示，`ToggleSwitchContentPanel` 测量并定位两侧文案。判断业务是否启用时，读取开关自身的勾选状态。

```xml
<atom:ToggleSwitch IsChecked="{Binding AlertsEnabled, Mode=TwoWay}"
                   OnContent="On" OffContent="Off" />
<atom:ToggleSwitch IsChecked="True" IsLoading="True"
                   OnContent="On" OffContent="Off" />
<atom:ToggleSwitch IsEnabled="False" OnContent="On" OffContent="Off" />
```

远端写入由应用发起。等待响应时设置 `IsLoading`，控件显示处理状态并阻止再次切换。请求结束后解除处理状态，失败时由应用恢复保留的旧值或提供重试。权限或策略决定该值不可编辑时用 `IsEnabled="False"`。 [ToggleSwitch 实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Switch/AbstractToggleSwitch.cs)

点 Email alerts 观察从 Off 切到 On 以及读数，再尝试操作另外两个开关，比较处理中和禁用两种状态。

![普通开关已打开，旁边分别显示处理中和禁用的开关](./images/toggle-switch-states.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ToggleSwitch_States" height="280" source="true" />
