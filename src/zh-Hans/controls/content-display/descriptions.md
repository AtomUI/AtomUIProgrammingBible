---
title: 描述列表
---

## 18.2 描述列表

订单概要适合用 `Descriptions` 显示。每个 `DescriptionItem` 有 `Label` 和 `Content`，`ColumnInfo` 指定一行容纳的描述项数量。`Layout="Vertical"` 把标签放在值上方；水平布局让标签与值并排。使用 `IsBordered` 可以显示单元格边界。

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
