---
title: 表格外观
---

## 20.8 表格外观

在同一张表格上分别处理内容与外观。状态徽记由 `DataGridTemplateColumn.CellTemplate` 生成，表头背景和单元格文字由公开语义部件的样式指定。将样式限制在本例表格的类上，可让相邻表格继续取各自的主题值。

```xml
<Style Selector="atom|DataGrid.accented">
    <atom:DataGridTitleStyle x:SetterTargetType="atom:PixelAlignedBorder">
        <Setter Property="Background" Value="{atom:SharedTokenResource ColorInfoBg}" />
    </atom:DataGridTitleStyle>
    <atom:DataGridHeaderWrapperStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="{atom:SharedTokenResource ColorInfoBg}" />
    </atom:DataGridHeaderWrapperStyle>
    <atom:DataGridHeaderCellStyle x:SetterTargetType="ContentControl">
        <Setter Property="FontWeight" Value="SemiBold" />
    </atom:DataGridHeaderCellStyle>
    <atom:DataGridBodyCellStyle x:SetterTargetType="atom:DataGridCell">
        <Setter Property="Foreground" Value="{atom:SharedTokenResource ColorInfoText}" />
    </atom:DataGridBodyCellStyle>
</Style>
```

| 区域 | 可定位的类型 |
| --- | --- |
| 表头和分组表头 | `DataGridColumnHeadersPresenter`、`DataGridGroupColumnHeadersPresenter` |
| 表体与单元格 | `DataGridRowsPresenter`、`DataGridRow`、`DataGridCellsPresenter`、`DataGridCell` |
| 行头、组头及详情 | `DataGridRowHeader`、`DataGridRowGroupHeader`、`DataGridDetailsPresenter` |
| 冻结布局 | `DataGridFrozenGrid` |

优先使用控件提供的语义 Style 入口定制标题、表头或表体。示例用共享令牌保持亮色与深色取值，并通过 `DataGridCell:current` 单独呈现当前格。模板列内部可按状态选择内容。

![表头使用局部样式，右侧模板列保留三个状态标签，表体当前格依然可辨认](./images/datagrid-semantic-style.webp)

### 在线操作

点击 **Accent header and cells**，比较标题背景与单元格前景。点击名称格并按向下方向键，确认当前格高亮跟随。点击 **Restore standard style** 恢复原有取值。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="DataGrid_Appearance" height="445" source="true" />
