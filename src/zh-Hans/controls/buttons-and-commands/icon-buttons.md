---
title: 图标按钮
---

## 9.2 图标按钮

刷新订单会触发一次操作，可以用 `AtomUI.Desktop.Controls.IconButton`。固定订单需要保留状态，用 `ToggleIconButton` 并双向绑定 `IsChecked`。两类按钮都要有可访问名称，让读者在键盘导航和辅助功能工具中知道当前操作。

示例除桌面控件和取值包外，使用 Ant Design 图标包，AXAML 图标命名空间为 `https://atomui.net/icons/antdesign`。

```xml
<atom:IconButton Icon="{icons:AntDesignIconProvider ReloadOutlined}"
                 AutomationProperties.Name="刷新订单" ToolTip.Tip="刷新订单" />
<atom:ToggleIconButton UncheckedIcon="{icons:AntDesignIconProvider StarOutlined}"
                       CheckedIcon="{icons:AntDesignIconProvider StarFilled}"
                       AutomationProperties.Name="固定订单"
                       IsChecked="{Binding IsPinned, Mode=TwoWay}" />
```

`IconButton.Icon` 接收 `PathIcon`。状态样式可以设置 `IconBrush`。切换按钮用 `CheckedIcon` 和 `UncheckedIcon` 描述两个状态，继承的 `IsChecked` 负责选中与回写。可以再用同一属性驱动一个勾选框或一行状态文字。工具提示便于鼠标悬停时查看含义，`AutomationProperties.Name` 为按钮提供语义名称。 [图标按钮源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Buttons/AbstractIconButton.cs) · [切换图标按钮源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Buttons/AbstractToggleIconButton.cs)

在案例中点击刷新图标，计数增加 1。用 Tab 到星标按钮，再按空格，星标和右侧勾选框都应切换。再从勾选框修改状态，星标随之更新。通过 Toggle refresh availability 禁用刷新后，重复点击应保持原计数。

![普通刷新图标和已选中的固定图标，勾选框显示同一状态](./images/icon-button-states.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="IconButton_Toggle" height="280" source="true" />
