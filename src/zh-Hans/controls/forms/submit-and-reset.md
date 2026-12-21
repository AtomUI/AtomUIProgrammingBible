---
title: 提交与重置
---

## 16.3 提交与重置

在编辑器里修改名称，先点一次重置，再用相同名称提交。重置会恢复编辑基准，提交成功才会产生新的业务值。两条路径不要共用一次写入操作。

表单内的提交按钮 `SubmitButton` 触发 `Form.Submit()`，重置按钮 `ResetButton` 触发 `Form.Reset()`。将两个按钮放在 `FormActionsItem` 中，参见[字段与布局](./fields-and-layout.md)。如果操作在表单外，例如抽屉底栏，用普通按钮的命令或事件处理程序调用相应的方法。 [订单编辑](../../order-workbench/order-editing.md)

### 读取本次提交值

沿用 `MainView.axaml` 中的订单表单，在 `Form` 上接入事件。

```xml
<atom:Form x:Name="OrderForm" FormLayout="Vertical"
           ValidateTrigger="OnSubmit" IsValidateFeedbackEnabled="True"
           Submitted="OnSubmitted" SubmitFailed="OnSubmitFailed"
           ResetCompleted="OnResetCompleted">
    <!-- 保留名称、备注和操作区 -->
</atom:Form>
```

表单通过校验时引发 `Submitted`，应用从 `e.Values` 读取这次通过校验的快照。批量写入或重置时，等操作结束后再读取最终字段值。校验失败时引发 `SubmitFailed`，两条路径分别更新界面。若需要即时查看编辑中的值，读取 `OrderForm.Values`。在 `MainView.axaml.cs` 导入 `AtomUI.Controls` 和 `AtomUI.Desktop.Controls`，然后加入以下处理程序。示例在视图底部用两个 `TextBlock` 显示操作结果。

```csharp
private void OnSubmitted(object? sender, FormSubmittedEventArgs e)
{
    ActionStatus.Text = "Draft submitted";
    SubmittedValues.Text = $"Last submission: {e.Values["name"]} · {e.Values["note"]}";
}

private void OnSubmitFailed(object? sender, FormValidateReport e)
{
    ActionStatus.Text = "Check the order name";
    OrderName.Focus();
}

private void OnResetCompleted(object? sender, EventArgs e)
{
    ActionStatus.Text = "Initial values restored";
}
```

示例只在视图中保留提交结果。接入保存服务后，在保存成功时更新业务记录，并在需要时把已保存的值设为新的 `InitialValues`。这样用户修改后再重置，会回到最近一次保存的内容。

### 恢复编辑基准

`Reset()` 按字段名恢复 `Form.InitialValues` 中的值。若字典中没有该键，框架采用表单项的 `InitialValue`，也未设置时清空该字段。重置同时取消进行中的校验、清除字段错误并刷新 `Values`，完成后引发 `ResetCompleted`。

打开[字段与布局](./fields-and-layout.md)末尾的在线示例，按顺序操作并核对输入区和结果区。

| 操作 | 预期结果 |
| --- | --- |
| 在两个输入框中分别全选并替换初值，把名称改为 `Office supplies (rush)`，备注改为 `Ready for review`，点击 **Submit** | 结果区显示两项提交值。 |
| 全选名称，按 **Backspace** 清空后再提交 | 名称下出现错误，焦点回到名称输入框。结果区仍显示上次成功提交的值。 |
| 点击 **Reset** | 名称恢复为 `Office supplies`，备注恢复为 `Check quantities`，本轮错误清除。结果区保留上次成功提交的快照。 |

![重置后，输入区恢复订单初值，下方仍显示上一次成功提交的名称和备注](./images/form-submit-and-reset.webp)

在纯提交时校验的表单中，保留 `SubmitButton.IsWatchValidateResult` 的默认值 `False`，用户可以点击提交按钮触发第一次校验。若改为 `True`，按钮只在表单有效时启用，应用需通过字段触发或显式调用先产生校验结果。 [提交按钮源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Form/SubmitButton.cs)
