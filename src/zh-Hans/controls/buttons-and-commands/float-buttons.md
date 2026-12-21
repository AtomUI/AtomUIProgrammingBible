---
title: 悬浮按钮
---

## 9.5 悬浮按钮

订单列表很长时，可以把帮助、相关操作和返回顶部固定在阅读区域边缘。桌面控件包提供 `FloatButton`、`FloatButtonGroup` 和 `BackTopFloatButton`。在页面中用对应的 `FloatButtonHost`、`FloatButtonGroupHost` 和 `BackTopFloatButtonHost` 声明这些操作，宿主在所属的覆盖层中呈现按钮。

```xml
<atom:ScrollViewer x:Name="Orders" Height="320" VerticalScrollBarVisibility="Visible">
    <Panel>
        <!-- 订单内容放在与这三个宿主相同的 Panel 中。 -->
        <atom:FloatButtonHost Placement="BottomRight" FloatOffsetX="20" FloatOffsetY="128"
                              Command="{Binding Help}" Tooltip="订单帮助" />
        <atom:FloatButtonGroupHost Placement="BottomRight" Trigger="Click"
                                   MenuPlacement="Left" FloatOffsetX="20" FloatOffsetY="72">
            <atom:FloatButton Command="{Binding FindOrder}" Tooltip="查找订单" />
            <atom:FloatButton Command="{Binding CopyOrderNumber}" Tooltip="复制订单号" />
        </atom:FloatButtonGroupHost>
        <atom:BackTopFloatButtonHost Placement="BottomRight" FloatOffsetX="20" FloatOffsetY="16"
                                     VisibilityHeight="120" IsShowProgress="True" />
    </Panel>
</atom:ScrollViewer>
```

`Placement` 和 `FloatOffsetX/Y` 一起决定锚点和间距。`FloatButtonGroupHost.Trigger` 决定展开触发方式，`MenuPlacement` 决定成员相对于主按钮的展开方向。应用可通过 `IsOpen` 关闭一组操作。返回顶部宿主默认查找最近的祖先滚动容器，也可显式设置 `Target`。通过 `EffectiveTarget` 读回实际采用的滚动容器，在有多个滚动容器时尤其应核对这一点。 `VisibilityHeight` 的默认值为 400 DIP，示例设置为 120 DIP，便于观察按钮出现和离场。 [悬浮按钮宿主](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/FloatButton/FloatButtonHost.cs) · [返回顶部宿主](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButtonHost.cs)

先滚过 120 DIP。展开操作组，点击其中一项并核对顶部反馈。再点击带向上箭头的按钮，读出同一列表的偏移回到 0。缩窄窗口时留意三种按钮是否仍落在所属区域内。 [滚动区域](../layout-containers/scrolling.md)

![订单列表滚动后显示单个悬浮按钮、展开的操作组和返回顶部按钮](./images/float-button-group.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="FloatButton_Scroll" height="420" source="true" />
