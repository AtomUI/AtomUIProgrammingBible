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

### 切换配送路线后重新选择

下方练习的左侧保留原路线，右侧可以切换数据。`MainView.axaml.cs` 在 `CreateAreas` 中使用 `BindableCascaderOption` 提供沿海分支和第一个站点。给需要观察的节点绑定 `Header`，提交时使用独立的 `Value`。下面是沿海分支的构造片段。

```csharp
new BindableCascaderOption
{
    Header = "Coastal", Value = "coastal",
    Children =
    [
        new BindableCascaderOption
        {
            Header = eastDock ? "East dock" : "Harbor",
            Value = eastDock ? "east" : "harbor"
        },
        new CascaderOption { Header = "Riverside", Value = "riverside" }
    ]
}
```

`FirstStop` 通过 `x:DataType="atom:BindableCascaderOption"` 和 `Text="{Binding Header}"` 显示新树中的第一站。切换时先清空旧选择，再替换选项和读数的绑定源。在 `MainView.axaml.cs` 中导入 `System.Linq`，在 UI 线程执行以下步骤。示例中 `_isEastDock` 由按钮切换，`CreateAreas` 构造包含沿海和内陆分支的新数组。

```csharp
InlinePicker.SelectedOption = null;
var areas = CreateAreas(_isEastDock);
InlinePicker.OptionsSource = areas;
FirstStop.DataContext = areas[0].Children.First();
```

1. 保持左侧 `Coastal / Harbor`、右侧 `Coastal / Riverside`。点 **Use East dock**，第一站变为 East dock，右侧路径暂时显示 `none`。
2. 在右侧重新展开 Coastal，选择 East dock。左侧仍为 Harbor，右侧显示 `Coastal / East dock`。
3. 点 **Restore Harbor** 后重新选择 Harbor，确认新路径不再包含 East dock。

![左边保留 Coastal 与 Harbor，右边已选 East dock，下方的第一站同步为 East dock](./images/cascader-updated-route.webp)

`CascaderViewItem` 是一列中的候选容器。检查展开和选中时，区分左列高亮的父级与右列实际提交的叶节点。持久化路径使用选项数据，刷新后重新定位节点。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Cascader_SelectPath" height="475" source="true" />
