---
title: 选择列表
---

## 19.1 选择列表

复核人员需要从一组同级队列中选出当前工作目标。用 `ListBox` 显示队列名称和稳定键，让用户既能点击，也能从键盘移动选择。暂停接单的队列仍显示在原位置，便于读者理解当前可用范围。

使用唯一的稳定键恢复选择。若自定义了行回收，6.4.0-preview.1 应在 `PrepareContainerForItemOverride` 与 `ClearContainerForItemOverride` 中准备和清理行状态。重写时保留基类调用。 [6.4.0-preview.1 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#lists)

### 设置项模板和禁用项

`ListBoxItem` 是每一项的界面容器。提供 `ItemsSource` 后，控件会为数据项生成容器，应用在 `ItemTemplate` 中定义内容。下面的模板用第一行显示可读名称，第二行显示业务键。

```xml
<atom:ListBox x:Name="Queues" Height="234" IsSelectable="True"
              SelectionMode="Single" IsShowSelectedIndicator="True"
              SelectionChanged="ReadSelection">
    <atom:ListBox.ItemTemplate>
        <DataTemplate x:DataType="atom:IListItemData">
            <StackPanel Spacing="3">
                <TextBlock Text="{Binding Content}" FontWeight="SemiBold" />
                <TextBlock Text="{Binding ItemKey}" />
            </StackPanel>
        </DataTemplate>
    </atom:ListBox.ItemTemplate>
</atom:ListBox>
```

在 `MainView.axaml.cs` 中导入 `AtomUI.Controls.Data`。用 `ListItemData.IsEnabled` 控制数据项对应的容器是否可操作。

```csharp
Queues.ItemsSource = new ListItemData[]
{
    new() { ItemKey = "north-dock", Content = "North dock" },
    new() { ItemKey = "overflow-dock", Content = "Overflow dock (paused)", IsEnabled = false },
    new() { ItemKey = "east-dock", Content = "East dock" },
    new() { ItemKey = "returns", Content = "Returns" }
};
```

### 读回选择

在 `SelectionChanged` 中读 `SelectedItem`，再取该数据项的 `ItemKey`。需要绑定时可以将 `SelectedItem` 双向绑定到视图模型。单选场景应保证键唯一，名称调整后仍以原键定位队列。

![选择列表保留暂停的 Overflow dock 项，键盘选中的 East dock 显示选中标记及当前队列键](./images/list-box-focus-and-selection.webp)

### 在线操作

点击 **North dock** 给列表项焦点，按向下方向键跳过禁用的 **Overflow dock (paused)**，选中 **East dock**。下方显示 `east-dock`。点击暂停项，键保持不变。再按向上方向键返回 **North dock**。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ListBox_Selection" height="408" source="true" />
