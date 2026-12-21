---
title: 组合框与选择器
---

## 12.5 组合框与选择器

两个控件都可以从本地列表选一个仓库。如果字段允许录入临时名称，用可编辑的 `ComboBox`。如果字段必须保存已有仓库的 ID，用单选 `Select`。

若在 6.4.0-preview.1 的 `Select` 中使用 `OptionsLoader`，应等本轮选项加载完成且浮层打开后，再访问候选项。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#selection)

### 组合框的编辑文本

同时打开 `IsEditable` 和 `IsFilterEnabled`，键入的文字会缩小候选集合。`Text` 是编辑框当前内容，`SelectedItem` 是已经选择的列表项。`SelectionCommitted` 报告用户提交，`SelectionChanged` 报告选值变化。程序回填与用户再次确认同一项时，两个事件的含义不同。提交到业务系统前，先按字段规则决定能否使用自由文本。为项目配置显示绑定或过滤取值器时，应使用用户看到的仓库名。

```xml
<atom:ComboBox IsEditable="True" IsFilterEnabled="True" SelectedIndex="0">
    <atom:ComboBoxItem Content="North dock" Tag="north" />
    <atom:ComboBoxItem Content="East dock" Tag="east" />
    <atom:ComboBoxItem Content="West annex" Tag="west" />
</atom:ComboBox>
```

### 选择器的筛选与提交

`Select` 以 `OptionsSource` 提供记录。例子把显示名放在 `SelectOption.Header`，把业务键放在 `ItemKey`。在 6.4.0-preview.1 中，为下方单选例同时配置 `IsSearchEnabled`、`Filter` 和 `FilterValueSelector`，分别控制搜索入口、匹配规则及取值字段。工厂位于 `AtomUI.Controls.Utils`。`IsDropDownOpen` 反映弹层状态，`IsSearchClearedOnSelect` 决定选中后是否清空搜索词。单选完成后从 `SelectedOption.ItemKey` 取得仓库 ID，多选从 `SelectedOptions` 取一组记录。

```csharp
SelectOption[] options =
[
    new() { Header = "North dock", ItemKey = "north" },
    new() { Header = "East dock", ItemKey = "east" },
    new() { Header = "West annex", ItemKey = "west" },
];
Picker.OptionsSource = options;
Picker.SelectedOption = options[0];
Picker.IsSearchEnabled = true;
Picker.Filter = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains);
Picker.FilterValueSelector = Select.HeaderFilterPropertySelector;
```

1. 两边都从 North dock 开始。在左边替换编辑文本为 `east`，观察候选只留 East dock，并比较 Text、Selected 和源项数。
2. 按 Esc 关闭候选。左侧保留 `Text: east` 和 `Selected: none`，右侧仍为 `Selected: north`。重新筛选并点击 East dock 后，左侧的键才变为 `east`。
3. 在右边打开选择器，先输入 `east`，再用退格键清空。比较可见候选，同时确认搜索文字与已选值分别显示。再次筛选并选定候选后，检查提交值与源项数。

![左侧组合框筛出 East dock，选中项已清空，右侧仍为 north，两边的源项数都是 3](./images/combo-box-and-select-open.webp)

![选择器显示搜索值与过滤过的候选，当前已提交值可单独读出](./images/select-filtered-result.webp)

两边的源集合都保留三项。编辑 `ComboBox` 文本可能清除旧选择，按 Esc 只收起候选。`Select` 的搜索词与已选项分别保存，输入搜索词后仍需明确选择仓库。需要边输入边向后端请求建议时，参见 [11.3 自动完成](../text-and-numeric-input/auto-complete.md)。层级节点按展开加载属于第 19.3 节的任务。 [过滤指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/control-infrastructure/filtering.md) · [ComboBox 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs) · [Select 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Select/Select.cs)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Select_FilterAndCommit" height="460" source="true" />
