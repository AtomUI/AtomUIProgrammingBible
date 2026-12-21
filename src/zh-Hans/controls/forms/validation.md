---
title: 字段校验
---

## 16.2 字段校验

给订单名称配置非空和长度规则。提交无效名称时，字段下显示原因，焦点返回名称输入框。在线表单和第 31 章的订单抽屉共用同一组字段键与校验规则。 [订单编辑](../../order-workbench/order-editing.md)

### 配置校验规则

在 `OrderForm` 上设置 `ValidateTrigger="OnSubmit"`。用户可以先输入完整名称，再通过提交按钮触发校验。`IsRequired` 控制必填标记，必填校验由 `FormStringNotEmptyValidator` 执行。用 `FormStringLengthValidator` 限制最大长度，并给每条规则写出可操作的错误提示。

下方是[桌面订单编辑](../../order-workbench/order-editing.md)中 `MainWindow.axaml` 的名称字段。Browser 示例使用相同的字段键和规则，提示为英文。

```xml
<atom:FormItem x:Name="OrderNameItem" FieldName="name"
               LabelText="订单名称" IsRequired="True">
    <atom:FormItem.Validators>
        <atom:FormValidatorProvider>
            <atom:FormStringNotEmptyValidator Message="请输入订单名称。" />
            <atom:FormStringLengthValidator MaximumLength="24"
                                            Message="订单名称最多 24 个字符。" />
        </atom:FormValidatorProvider>
    </atom:FormItem.Validators>
    <atom:LineEdit x:Name="OrderName" HorizontalAlignment="Stretch"
                   AutomationProperties.Name="订单名称" />
</atom:FormItem>
```

将规则放进 `FormValidatorProvider`，表单就能在同一字段上执行多条检查。

| 内置规则 | 检查内容 |
| --- | --- |
| `FormStringNotEmptyValidator` | 字符串必须包含非空白字符。 |
| `FormStringLengthValidator` | 按 UTF-16 代码单元检查长度，上下限均包含边界。下限为默认值 0 时，空白值可以通过。 |
| `FormNotNullValidator` | 值必须存在，空字符串仍可通过。 |
| `FormUrlValidator` | 要求采用 `http`、`https` 或 `ftp` 的绝对 URL，主机名需为带点的域名。 |
| `FormAssertValidator` | 直接返回 `Result`，可用 `Delay` 在演示中复现延迟校验。 |

### 条件字段隐藏后要不要校验

订单选择「自提」会隐藏配送地址。`Form.ValidateScope` 的类型为 `FormValidateScope`，默认值是 `VisibleOnly`，隐藏地址通常不再阻止提交。若隐藏的订单号仍须检查，在那个 `FormItem` 上显式设置 `IsValidatedWhenHidden="True"`。反过来，选择 `ValidateScope="All"` 后，可以用 `IsValidatedWhenHidden="False"` 让隐藏地址退出校验。未设置单项值时才跟随表单范围。隐藏项的命名值仍可能出现在提交快照中，需要排除时另行筛选。

纯说明行把 `IsValueItem` 设为 `False`。切换自提和配送各提交一次，分别检查错误列表与提交字段。若应用还要删除失效的旧地址，应在组装请求时按配送方式处理。

### 选择校验时机

| `ValidateTrigger` | 字段何时自行校验 |
| --- | --- |
| `OnChanged`（默认） | 值改变后检查。需要等待输入停顿时，设置字段的 `ValidateDebounce`。 |
| `OnBlur` | 键盘焦点离开该表单项时检查。 |
| `OnSubmit` | 字段等待提交或显式校验，适合填完一轮后处理错误。 |

提交会执行表单校验。应用也可调用 `ValidateAsync()` 单独检查字段状态，并用 `FormValidateOptions.FieldNames` 限定检查范围。设置规则的 `IsWarningOnly="True"` 后，检查失败会显示警告，提交仍可通过。

### 显示错误并返回输入位置

表单项在字段下呈现规则的 `Message`。开启 `IsValidateFeedbackEnabled` 后，支持校验反馈的输入控件还会通过 `FormValidateFeedback` 呈现校验状态。示例在 `SubmitFailed` 的处理程序中调用 `OrderName.Focus()`，让用户可以立即修正名称。多字段表单可读 `FormValidateReport.Fields` 定位失败字段。

打开[字段与布局](./fields-and-layout.md)末尾的在线示例，按以下顺序验证。

1. 点击 **Order name** 中的文字。按 **Ctrl+A**（macOS 用 **Command+A**）全选，再按 **Backspace**。确认名称框变空，点击 **Submit**，字段下显示 `Enter an order name.`。首次提交失败时，结果区仍显示 `No submission yet.`。
2. 焦点已回到名称框，直接输入 25 个字符再提交，核对长度提示。
3. 全选并输入 `Office supplies (rush)`，再次提交。错误消失，结果区显示本次通过校验的字段值。

下表给出桌面订单编辑中的对应操作。

| 操作 | 预期结果 |
| --- | --- |
| 删除订单名称并提交 | 字段下显示「请输入订单名称。」，焦点回到名称字段。 |
| 输入超过 24 个字符的名称并提交 | 显示长度错误，原记录保持初值。 |
| 把名称修正为「办公耗材（补单）」再提交 | 校验通过，提交值包含修正后的名称。 |
| 出现错误后点「重置」 | 恢复打开抽屉时的名称，清除本轮错误。 |

![Browser 订单抽屉用英文提示名称必填，左侧第一行的原名称仍然存在](./images/form-validation-error.webp)

验证成功、失败及重置的事件处理见[提交与重置](./submit-and-reset.md)。 [校验报告源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Form/FormValidateReport.cs)
