---
title: 字段与布局
---

## 16.1 字段与布局

把订单 `ORD-1001` 的名称和核对备注放进一张表单。每个 `FormItem` 用 `FieldName` 指定取值键，用 `LabelText` 指定可见标签。键使用稳定且唯一的名称，例如 `name` 和 `note`。即使界面切换语言，提交代码仍使用相同的键。

扩展表单时，`AbstractForm` 按字段名汇总值并协调提交，`AbstractFormItem` 跟踪单个值控件并执行字段规则。排查某个值没有随表单提交时，先核对字段名和该项承载的值控件。

### 放置输入控件和操作区

在 `MainView.axaml` 的根视图声明 `xmlns:atom="https://atomui.net"`，然后加入以下表单。`LineEdit` 可直接作为表单项的值控件。需要把短说明与输入框并排时，用 `FormItemDecorator` 包装输入框，将说明放进 `Extra`。装饰器会把取值、写值和校验转交给被包装的输入控件。

```xml
<atom:Form x:Name="OrderForm" FormLayout="Vertical">
    <atom:FormItem FieldName="name" LabelText="Order name" IsRequired="True">
        <atom:LineEdit x:Name="OrderName" HorizontalAlignment="Stretch"
                       AutomationProperties.Name="Order name" />
    </atom:FormItem>
    <atom:FormItem FieldName="note" LabelText="Review note">
        <atom:FormItemDecorator HorizontalAlignment="Stretch">
            <atom:LineEdit Width="224"
                           AutomationProperties.Name="Review note" />
            <atom:FormItemDecorator.Extra>
                <TextBlock Text="Internal only" VerticalAlignment="Center" />
            </atom:FormItemDecorator.Extra>
        </atom:FormItem>
    </atom:FormItem>
    <atom:FormActionsItem>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <atom:SubmitButton Content="Submit" />
            <atom:ResetButton Content="Reset" />
        </StackPanel>
    </atom:FormActionsItem>
</atom:Form>
```

`FormActionsItem` 将按钮放在表单操作区。保持操作项的字段名为空，提交结果便只包含名称和备注。输入框的 `AutomationProperties.Name` 为辅助功能工具提供可读名称。

| `FormLayout` | 画面与用法 |
| --- | --- |
| `Horizontal`（默认） | 字段逐行排列，标签在输入区旁边。用 `LabelColInfo` 和 `WrapperColInfo` 调整两列宽度。 |
| `Vertical` | 字段逐行排列，标签在输入框上方，适合较窄的编辑区。 |
| `Inline` | 字段排在同一行，标签在各自输入控件旁边，适合字段较少的查询区。 |

局部需要改变标签位置时，可给单个 `FormItem` 设置 `Layout="Vertical"` 或 `Layout="Horizontal"`。 [表单布局源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Form/Form.cs)

### 装载初始值

在 `MainView.axaml.cs` 中导入 `AtomUI.Controls`，在 `InitializeComponent()` 之后设置初始值，再用 `Reset()` 将它们写入当前表单。

```csharp
OrderForm.InitialValues = new FormValues
{
    ["name"] = "Office supplies",
    ["note"] = "Check quantities"
};
OrderForm.Reset();
```

表单项接入时可以读取已有的初始值。若表单已显示，替换 `InitialValues` 会更新下一次重置的基准。编辑页切换到另一张订单时，为该记录指定新的初始值并调用 `Reset()`，输入框就会切换到新记录。

![订单表单显示两项初始值，标签在输入框上方，备注说明位于输入框旁，提交和重置位于表单底部](./images/form-fields-and-labels.webp)

### 在线操作

点击名称文本，按全选快捷键，再按退格。名称应清空，焦点仍在编辑器。当前示例直接采用 6.4.0-preview.1 的输入框模板。

先核对两个输入框的初值，再改动备注，点击 **Submit** 查看两个字段值。点击 **Reset** 后，名称和备注都恢复到初始值。完整例还包含名称的非空和长度规则。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Form_Basics" height="450" source="true" />

在列表和抽屉中练习为不同订单建立并重置草稿，可使用订单编辑章的在线例。 [订单编辑](../../order-workbench/order-editing.md)
