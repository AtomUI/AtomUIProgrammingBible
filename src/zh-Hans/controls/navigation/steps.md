---
title: 步骤条
---

## 10.4 步骤条

用 `AtomUI.Desktop.Controls.Steps` 标记订单处理的步骤。步骤条显示当前位置和状态，实际页面内容由应用管理。示例把流程分成接收、打包和发货三步，初始进入打包。

```xml
<atom:Steps x:Name="Flow" Current="1" IsItemClickable="True"
            CurrentChangeRequested="OnStepRequested">
    <atom:StepsItem Header="接收" Content="核对订单" />
    <atom:StepsItem Header="打包" Content="确认包装" />
    <atom:StepsItem Header="发货" Content="准备面单" />
</atom:Steps>
```

`Current` 从 0 开始。通常前面的步骤显示 Finish，当前显示 Process，后面的显示 Wait。将当前的 `Status` 设为 Error 可表达步骤异常。`Orientation` 可以切换横向和纵向；每步还有自己的标题与说明。开启 `IsItemClickable` 时，控件发出 `CurrentChangeRequested`，应用根据业务允许状态决定是否更新 `Current`。同时更新正文，可避免步骤条和表单处在不同步的位置。 [Steps 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Steps/Steps.cs) · [步骤状态](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Steps/StepsStatus.cs)

在案例中点 Toggle packing error，让打包标为 Error，接收仍为完成，发货等待。随后点 Next 或激活发货步骤，检查状态条和下面的面单内容是否一起更新。

![接收已完成、打包当前异常、发货尚未开始](./images/steps-status.webp)

需要把步骤进度持久化时，保存业务阶段的键，再根据当前列表计算步骤位置。派生控件查找共享属性时还要包含 `AbstractSteps` 和 `AbstractStepsItem` 的继承成员。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Steps_Status" height="330" source="true" />
