---
title: 描述列表
---

## 18.2 描述列表

用 `Descriptions` 将派送单排成两列。`ColumnInfo="2"` 给每行两个位置，订单号和状态各占一个，较长的目的地单独跨两列。每个 `DescriptionItem` 的 `Label` 放字段名，`Content` 放值。

字段来自动态列表时，把集合交给 `ItemsSource`，分别用 `LabelBinding`、`ContentBinding` 取标题和值。增删字段时修改源集合，清除 `ItemsSource` 后才会恢复本地项。

```xml
<atom:Descriptions Header="Shipment details" ColumnInfo="2"
                   IsBordered="True" Layout="Vertical">
    <atom:DescriptionItem Label="Order" Content="ORD-1001" />
    <atom:DescriptionItem Label="State" Content="Ready to pack" />
    <atom:DescriptionItem Label="Destination" Span="2">
        <atom:DescriptionItem.Content>
            <TextBlock Text="North warehouse, Dock B. Confirm the seal with the dispatch desk before loading."
                       TextWrapping="Wrap" />
        </atom:DescriptionItem.Content>
    </atom:DescriptionItem>
</atom:Descriptions>
```

`Span` 表示该项要跨几列，会被限制在当前行剩余的列数内。设置 `IsFilled` 可占满当前行剩余的列，最后一项也会填满它所在行。让长值内部的文本控件换行，可以避免窄列把目的地说明挤出可读区域。

应用可以直接指定列数，也可以在支持媒体断点的容器内按断点指定每行项目数。示例用按钮同时调整可用宽度和 `ColumnInfo`，以同一批字段复现两种布局。

![窄布局中订单、状态和目的地依次占满一行，较长的目的地说明折行](./images/descriptions-field-layout.webp)

### 在线操作

初始时订单编号和状态并排，目的地跨两列。点击 **Narrow layout**，检查三个标签和值都还在，目的地说明在单列内换行。点击 **Wide layout** 恢复两列。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Descriptions_FieldLayout" height="595" source="true" />
