---
title: 卡片与分组框
---

## 18.1 卡片与分组框

用 `Card` 将订单摘要、附加说明和处理动作放进一个区域。用 `GroupBox` 给相关输入加一个可见的组标题，例如把「已贴标签」与「已确认封签」归在同一组。

### 布置卡片的区域

将标题放入 `Header`，标题旁的入口放入 `Extra`，正文放在 `Content` 中。底部 `Actions` 可以放 `CardActionButton`。下面的视图片段用 `CardMetaContent` 排列摘要，点击底部勾选图标后更新审核状态。使用 Ant Design 图标时，在根元素声明 `xmlns:antdicons="https://atomui.net/icons/antdesign"`。

```xml
<atom:Card Header="Order ORD-1001">
    <atom:Card.Extra>
        <atom:Button Content="Show notes" ButtonType="Link" Click="ToggleNotes" />
    </atom:Card.Extra>
    <atom:CardMetaContent Header="Office supplies">
        <TextBlock x:Name="Status" Text="Awaiting review" />
    </atom:CardMetaContent>
    <atom:Card.Actions>
        <atom:CardActionButton Icon="{antdicons:AntDesignIconProvider CheckOutlined}"
                               AutomationProperties.Name="Mark reviewed" Click="MarkReviewed" />
    </atom:Card.Actions>
</atom:Card>
```

示例在正文中另放一张 `IsInnerMode="True"` 的说明卡，`ToggleNotes` 切换其可见性。正文需要按网格划分时，可放入 `CardGridContent`，子项用 `Grid.Row`、`Grid.Column` 定位，跨格时设置 `Grid.RowSpan` 和 `Grid.ColumnSpan`。需要多个页签时，正文可使用 `CardTabsContent`。`Cover` 可承载图片等封面内容。

![订单卡片同时显示标题、附加入口、展开的作业说明和底部审核操作](./images/card-header-and-actions.webp)

### 为输入分组

将组名放入 `HeaderTitle`，把相互关联的输入放进 `Content`。可用 `HeaderTitlePosition` 选择 `Left`、`Center` 或 `Right`。改变标题位置后，两项核对控件仍属于同一内容区，并保留勾选状态。默认模板会在标题边界改变时刷新边框缺口。自定义模板时同时检查 `PART_HeaderContent` 和 `PART_Frame`。

```xml
<atom:GroupBox HeaderTitle="Seal checks" HeaderTitlePosition="Center">
    <StackPanel Margin="12" Spacing="8">
        <atom:CheckBox Content="Label attached" IsChecked="True" />
        <atom:CheckBox Content="Seal confirmed" />
    </StackPanel>
</atom:GroupBox>
```

![分组框中的标题居中，两个封签核对项位于同一边界内](./images/group-box-content.webp)

### 在线操作

点击 **Show notes** 展开说明，点击卡片底部的勾选图标并核对 **Review complete**。勾选 **Seal confirmed** 后点击 **Move group title**，观察标题移到中间，核对项继续保持勾选。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="CardAndGroup_Content" height="560" source="true" />
