---
title: 数值输入与步进
---

## 11.6 数值输入与步进

需要输入并保存数量时，用桌面包的 `AtomUI.Desktop.Controls.NumericUpDown`。应用已经有独立的数值视图，只想提供一对步进按钮时，用 `ButtonSpinner`，在 `Spin` 事件里执行自己的规则。

```xml
<atom:NumericUpDown Minimum="0" Maximum="10" Increment="2" Value="8" />

<atom:ButtonSpinner x:Name="Spinner" Spin="OnSpin">
    <TextBlock x:Name="SpinnerValue" />
</atom:ButtonSpinner>
```

`NumericUpDown.Value` 保存解析后的数值。`Minimum`、`Maximum` 限定取值，`Increment` 控制步进幅度。用户可以输入合理的非步进倍数，步进量描述按钮每次加减的步长。默认按数值编辑。需要保留 `0012` 这样的输入原文时，开启 `IsStringMode` 并绑定 `StringValue`。无效的编辑文本可能已写入 `StringValue`，而 `Value` 仍是上一个解析成功的数字。保存时先看验证结果，再读取业务需要的值。

用 `IsButtonSpinnerVisible`、`IsButtonSpinnerFloatable` 分别控制步进按钮的可见性与浮动方式。`SpinnerHandleWidth` 只接受有限非负宽度，清除本地值后恢复主题设置。

`ButtonSpinner` 将操作方向交给应用。示例把纸箱数量约束在 0 到 3，之后根据当前数量更新 `ValidSpinDirection`，使达到上限时只允许减小。 [NumericUpDown 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs) · [ButtonSpinner 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinner.cs)

在案例中让首个输入框从 8 步进到 10，再尝试增加并核对值。第二组从 2 增加到 3，观察 Allowed 的读数，再减回 2。也可以在首组手动输入有效值，确认后读取已解析结果。

![数值输入到达上限，独立步进按钮仍显示应用允许的方向](./images/numeric-step-and-range.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="NumericInput_Step" height="350" source="true" />
