---
title: 字段校验
---

在[订单编辑](../../order-workbench/order-editing.md)的抽屉中，名称字段使用 `FormItem` 管理校验。验证通过时才保存，校验失败时字段下显示具体原因，焦点返回订单名称输入框。以下设置适用于 AtomUI 6.3.3 的桌面控件包。

## 16.2 字段校验

给表单设置 `ValidateTrigger="OnSubmit"`。用户可以先输入完整的名称，再通过「保存」触发一次校验。`IsRequired` 会呈现必填标记，字段必须有内容这条规则由 `FormStringNotEmptyValidator` 执行。另用 `FormStringLengthValidator` 限制最大长度，并给每条规则写出可操作的错误提示。

下方是 `MainWindow.axaml` 中 `OrderForm` 的名称字段。`FieldName` 对应提交事件中的值键，`AutomationProperties.Name` 是辅助功能工具可读取的输入框名称。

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

保存按钮调用 `OrderForm.Submit()`。`Submitted` 事件只在校验通过后发出，使用 `e.Values` 按 `name` 取值。`SubmitFailed` 处理程序把焦点还给 `OrderName`。调用 `OrderForm.Reset()` 后，表单回到打开抽屉时设置的 `InitialValues`，并清理本轮字段错误。表单、按钮与事件处理的完整落点见[订单编辑](../../order-workbench/order-editing.md)。

| 操作 | 预期结果 |
| --- | --- |
| 删除订单名称并提交 | 字段下显示「请输入订单名称。」，焦点回到名称字段。 |
| 输入超过 24 个字符的名称并提交 | 显示长度错误，原记录保持初值。 |
| 把名称修正为「办公耗材（补单）」再提交 | 校验通过，提交值包含修正后的名称。 |
| 出现错误后点「重置」 | 恢复打开抽屉时的名称，清除本轮错误。 |

![名称为空的订单表单显示必填错误，输入框处于焦点状态](./images/form-validation-error.webp)
