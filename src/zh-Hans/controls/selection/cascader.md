---
title: 级联选择
---

## 12.6 级联选择

当选择顺序依赖上一级时，用 `Cascader` 在下拉层逐列展开。区域面板需要常驻时，用 `CascaderView` 直接嵌入。两者都能读取由 `CascaderOption.Children` 组成的层级数据。

```csharp
ICascaderOption[] areas =
[
    new CascaderOption
    {
        Header = "Coastal", Value = "coastal",
        Children =
        [
            new CascaderOption { Header = "Harbor", Value = "harbor" },
            new CascaderOption { Header = "Riverside", Value = "riverside" },
        ],
    },
];
PopupPicker.OptionsSource = areas;
```

`OptionsSource` 接收 `IEnumerable<ICascaderOption>`。自定义选项要实现 `SetParentNode`，在收到 `null` 时断开旧父级。换一批区域数据后，再核对选中项的父链。

点击父级会展开下一列。例子保持 `IsAllowSelectParent="False"`，到叶节点才更新 `SelectedOption`。提交时可以从节点沿 `ParentNode` 还原路径，使用键或值保存区域标识。`DefaultSelectOptionPath` 用于下拉的初始路径，独立面板可用 `DefaultExpandedPath` 指定展开路径。父节点、展开节点和最终选中的节点各有独立状态。

在下拉中依次选择 Coastal 和 Harbor，观察 Dropdown path。再在独立面板展开 Coastal 并选择 Riverside，检查 Inline path 独立更新。两处的节点由相同数据分别创建，以便各自维护展开状态。 [Cascader 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Cascader/Cascader.cs) · [CascaderView 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Cascader/CascaderView.cs)

![下拉保留已选路径，右侧内嵌级联面板显示展开的分支和另一项选择](./images/cascader-path-and-inline.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Cascader_SelectPath" height="475" source="true" />
