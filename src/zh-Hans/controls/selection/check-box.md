---
title: 复选框
---

## 12.1 复选框

用 `CheckBox` 表示独立的二选一状态，用 `CheckBoxGroup` 汇总同一批任务的勾选结果。独立复选框的 `IsChecked` 可以为 `true`、`false` 或 `null`。半选适合显示「只选了一部分」，例如一组打包任务的全选入口。

```xml
<atom:CheckBox Content="Include a packing slip" IsChecked="True" />
<atom:CheckBoxGroup x:Name="Tasks" ItemSpacing="18" />
```

组可以直接声明子控件，也可以通过 `ItemsSource` 提供任务集合。示例使用 `CheckBoxOption` 让组生成复选框，`CheckedItems` 中保存源选项，应用可以据此读取选择。

```csharp
CheckBoxOption[] options =
[
    new() { Content = "Count items" },
    new() { Content = "Wrap goods" },
    new() { Content = "Seal carton" },
];
Tasks.ItemsSource = options;
Tasks.CheckedItems = new[] { options[0] };
```

全选入口在组之外。监听 `CheckedChanged` 按已勾选数量重新计算父项。点击全选时，用新集合更新 `CheckedItems`。清空时可将其设为 `null`，再核对组值和父项是否都已清空。自定义组模板使用 Avalonia `ItemsControl` 的 `PART_ItemsPresenter`。如果页面含有不可编辑的任务，先定义它们是否参与全选，再让父项读数和操作使用同一规则。 [CheckBoxGroup 实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/CheckBox/AbstractCheckBoxGroup.cs)

在案例中观察初始半选，点一次全选，再点一次取消全选。最后单独勾选 Wrap goods，检查组内读数和父项同步。上方的两个复选框有各自的状态。

![全选入口为半选，组内仅选中 Count items，上方另有独立复选框](./images/checkbox-indeterminate.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="CheckBox_Selection" height="320" source="true" />
