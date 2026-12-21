---
title: 标签
---

## 18.4 标签

「待审核」可能是一条可以移除的通知，也可能是一个可以反复打开的筛选条件。前者用 `Tag` 并在关闭时更新集合，后者用 `CheckableTag`，多个条件交给 `CheckableTagGroup` 管理。切换多选和单选时，比较 `OldCheckedItems` 和 `NewCheckedItems`，并用 `IsSelectionModeChanged` 区分模式切换与用户点击。

### 移除一个通知

在 `ItemsControl` 的项目模板中启用 `Tag.IsClosable`，处理 `Closed` 事件并移除源集合中的对应项。样例的 `ItemsSource` 是 `ObservableCollection<string>`，集合变更后页面会随之刷新。

```xml
<atom:Tag Text="{Binding}" IsClosable="True" Closed="RemoveNotice" />
```

```csharp
private void RemoveNotice(object? sender, RoutedEventArgs e)
{
    if (sender is Control { DataContext: string notice } && _notices.Remove(notice))
    {
        NoticeCount.Text = $"Notices: {_notices.Count}";
    }
}
```

`Closed` 表示用户激活了关闭按钮。应用可以在处理程序中决定是否删除通知，或者把它标记为已读。

### 读写选项值

单个 `CheckableTag` 使用 `IsChecked` 表示选中，可用 `IsEnabled="False"` 禁用。标签组开启 `IsMultiple` 后，用 `CheckedItems` 表示选中值集合；单选则使用 `CheckedItem`。下面用 `CheckableTagOption` 分开指定稳定值与展示文案。

```csharp
Filters.Options = new[]
{
    new CheckableTagOption { Value = "fragile", Content = "Fragile" },
    new CheckableTagOption { Value = "priority", Content = "Priority" },
    new CheckableTagOption { Value = "local", Content = "Local pickup" }
};
Filters.CheckedItems = new object[] { "fragile" };
```

用户切换选项时，控件会为 `CheckedItems` 赋新的集合。示例在 `CheckedChanged` 中读取该属性，把选中的值显示在标签下方。若需要向视图模型回写，给 `CheckedItems` 使用双向绑定。筛选逻辑可直接使用 `fragile` 等稳定值。

![通知标签可关闭，审核标签有可选和禁用态，筛选组显示已选的值](./images/tag-selected-removable.webp)

### 在线操作

点击 **Reprint label** 右侧的关闭图标，通知数量变为 1。点击 **Reviewed** 查看选中样式，再点击禁用的 **Archived**。在 **Filters** 中选中 **Priority**、取消 **Fragile**，核对选中键最终只剩 `priority`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Tag_Selection" height="405" source="true" />
