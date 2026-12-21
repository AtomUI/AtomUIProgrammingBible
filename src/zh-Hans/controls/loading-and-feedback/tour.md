---
title: 操作引导
---

## 21.6 操作引导

用 `Tour` 把查找订单、检查封签和保存派送拆成三步。每个 `TourStep` 指向一个实际控件，给出此时要理解的操作。示例的引导不会代替用户执行按钮里的业务动作。

### 声明步骤与目标

在视图中按阅读顺序添加步骤。在代码隐藏中设置 `Target`，目标应已经挂到同一个顶层视图。可以在单个步骤上覆盖 `Placement`、`IsMaskVisible` 等设置。

```xml
<atom:Tour x:Name="Guide" IsMaskVisible="True" Placement="BottomLeft"
           IsInteractive="False">
    <atom:TourStep x:Name="FindStep" Title="Find the dispatch order"
                   Description="Use the order key ORD-1001 to locate the dispatch." />
    <atom:TourStep x:Name="ReviewStep" Title="Review the seal"
                   Description="Check the package seal against the manifest." />
    <atom:TourStep x:Name="SaveStep" Title="Save the dispatch"
                   Description="Record the handoff to Dock B." />
</atom:Tour>
```

```csharp
FindStep.Target = FilterTarget;
ReviewStep.Target = ReviewTarget;
SaveStep.Target = SaveTarget;
```

示例在 Browser 视图外用 `VisualLayerManager` 提供弹出层。开启引导时设置 `IsOpen`。应用可读取从 0 开始的 `CurrentIndex`，以及步骤总数 `StepCount`。使用 `DefaultTourIndicator` 显示圆点，或使用 `TextTourIndicator` 显示文本进度。

### 结束或重放

`IsInteractive="False"` 会阻止操作高亮目标。要在步骤变化时自动滚入目标，可设置 `IsAutoScrollEnabled`。从数据生成引导用 `StepsSource`，说明区用 `DescriptionTemplate`。

最后一步的完成按钮与右上角关闭入口都能关闭引导。只在 `Finished` 记录用户完成，在 `Closed` 清理本次引导，`StepChanged` 则用于同步当前步骤。示例观察 `IsOpen` 回写，并在每次重新启动前调用 `ResetState()`。退出到原页面后，初始目标仍是 **Find order**。

![操作引导高亮 Review seal，弹层保留步骤说明、上一步和下一步](./images/tour-target-and-navigation.webp)

### 在线操作

1. 点击 **Start tour**，核对第一步高亮 **Find order**。点击下一步，再回到上一步。
2. 关闭引导，勾选 **Text step indicator** 后重开，确认从第一步开始且指示改为文本。
3. 走到最后一步并点击完成。再次打开时，确认遮罩重新定位到 **Find order**。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Tour_StepNavigation" height="468" source="true" />
