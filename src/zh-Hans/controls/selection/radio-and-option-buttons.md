---
title: 单选与选项按钮
---

## 12.2 单选与选项按钮

同一个订单只能选一种交付速度。希望显示单选圆点时用 `RadioButtonGroup` 和 `RadioButton`。需要并排的按钮形态时，用 `OptionButtonGroup` 和 `OptionButton`。

`OptionButtonGroupChrome` 负责组合外框、分隔线和选中轮廓。替换组模板后如果选择值正确而轮廓消失，检查该构件是否仍在模板里。

```xml
<atom:RadioButtonGroup x:Name="RadioChoices">
    <atom:RadioButton x:Name="StandardRadio" Content="Standard" />
    <atom:RadioButton Content="Express" />
    <atom:RadioButton Content="Overnight" IsEnabled="False" />
</atom:RadioButtonGroup>

<atom:OptionButtonGroup ButtonStyle="Outline">
    <atom:OptionButton Content="Standard" IsChecked="True" />
    <atom:OptionButton Content="Express" />
    <atom:OptionButton Content="Overnight" IsEnabled="False" />
</atom:OptionButtonGroup>
```

| 容器 | 读取当前项 | 可调整的布局 |
| --- | --- | --- |
| `RadioButtonGroup` | `CheckedItem` | `Orientation`、`ItemSpacing` |
| `OptionButtonGroup` | `SelectedItem` | `Orientation`、`ButtonStyle` |

示例在 `InitializeComponent()` 后设置 `RadioChoices.CheckedItem = StandardRadio;`，让圆点状态和组值从同一项开始。读取单选变化的上一项可用事件参数 `OldCheckedItem`。按钮组选中时，`OptionChecked` 的 `Option` 是本次选项。还要响应清空时，像示例一样监听 `SelectionChanged` 并允许 `SelectedItem` 为空。给每个业务字段独立的组。直接声明子项时，可从被选中的控件读内容。绑定数据时，用业务对象中的 ID 持久化选项。 [RadioButtonGroup 实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/RadioButton/AbstractRadioButtonGroup.cs) · [OptionButtonGroup 实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/OptionButtonGroup/AbstractOptionButtonGroup.cs)

分别在两组中选 Express 或 Standard，观察每组只有一项被勾选。也可以用 Tab 进入圆点组，再用右方向键和空格选择 Express。选择被禁用的 Overnight 时，该组的读数保持原值。

![单选圆点组和描边按钮组分别显示各自的选项，Overnight 禁用](./images/radio-and-option-groups.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="RadioOption_Exclusive" height="340" source="true" />
