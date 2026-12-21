---
title: 展开与折叠
---

## 18.3 展开与折叠

只展开一段封签说明时，绑定 `Expander.IsExpanded`。需要把验封、打印和装车放入同一组时，用 `Collapse` 管理各个 `CollapseItem.IsSelected`。切换外观与切换选中状态是两件独立的事。

`StyleVariant` 可选 `FrameStyleVariant.Borderless` 或 `Ghost`，`IsExpandIconVisible` 决定是否显示展开图标。面板内边距留空时由主题决定，显式设为零会消去间距。数据驱动的项目从 `AtomUI.Controls` 引入 `ICollapseItemData`。

下面用一个展开区承载封签检查，再用折叠组承载标签和装货指令。启用 `IsAccordion` 后，打开当前面板会折叠另一面板。

```xml
<atom:Expander Header="Seal check" IsExpanded="True">
    <atom:CheckBox Content="Seal confirmed" />
</atom:Expander>
<atom:CheckBox x:Name="AccordionMode" Content="Accordion mode" />
<atom:Collapse IsAccordion="{Binding #AccordionMode.IsChecked}">
    <atom:CollapseItem Header="Label instructions" IsSelected="True">
        <TextBlock Text="Apply the shipping label to the top face." />
    </atom:CollapseItem>
    <atom:CollapseItem Header="Loading instructions">
        <TextBlock Text="Confirm the seal at Dock B." />
    </atom:CollapseItem>
</atom:Collapse>
```

折叠会收起内容显示。示例把核对项保留在原来的内容树中，重新展开后可以看到同一个勾选值。应用需要提交核对结果时，可把 `IsChecked` 绑定到正在编辑的订单。

![封签检查已勾选，折叠组的标签与装货指令同时展开](./images/expander-and-collapse.webp)

### 在线操作

1. 勾选 **Seal confirmed**，点击 **Seal check** 收起再展开，核对勾选仍在。
2. 打开 **Loading instructions**，两条指令可同时查看。
3. 启用 **Accordion mode**，依次打开两条指令，检查新面板打开时上一面板折叠。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ExpanderCollapse_Toggle" height="520" source="true" />
