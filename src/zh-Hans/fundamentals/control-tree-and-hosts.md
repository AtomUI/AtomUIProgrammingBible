---
title: 控件树与宿主
---

在「框架原理」示例中切到「控件树与宿主」，分别单击「局部宿主打开」和「窗口根打开」。使用同一个抽屉观察右边缘从详情区移到窗口边界，再切走页面并返回。将资源提供者、模板生成的视觉元素和弹层实际呈现的位置分别记下来。 [运行示例](./startup-and-registration.md)

## 7.1 资源查找

`HostView.axaml` 在自身 `Resources` 中提供色刷。内部 `TextBlock` 通过 `DynamicResource` 请求该键，查找沿资源宿主关系向上，直至应用级资源等适用作用域。资源字典中同名键由更近的适用作用域提供。保持键和引用不变，只改视图中的颜色，读取文字的新颜色即可定位该资源的实际供给位置。

```xml
<UserControl.Resources>
    <SolidColorBrush x:Key="SampleLabelBrush" Color="#6941A5" />
</UserControl.Resources>
```

```xml
<TextBlock Text="当前视图提供的资源" Foreground="{DynamicResource SampleLabelBrush}" />
```

`StaticResource` 用于加载和解析时取得资源，`DynamicResource` 会跟随资源变化。从控件移除或替换局部资源时，还要确认上层是否提供同名键。AtomUI 主题取值涉及其主题上下文和资源提供者，排查时同时检查设计语言、外观与局部主题配置。 [Avalonia 资源概览](https://docs.avaloniaui.net/docs/app-development/resources) · [AtomUI 主题运行机制](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/systems/theming/runtime.md)

## 7.2 模板边界

`HostView.axaml` 中的按钮在逻辑内容里是一个实例。主题展开模板后，边框、内容呈现器和其他视觉部件才在视觉树里出现。同一张图会涉及三种关系。逻辑父级解释内容归属和作用域。视觉父级解释绘制、布局和命中。模板父级解释模板内的绑定如何找到拥有该模板的控件。

如果要观察模板应用后的视觉结构，可以在本例按钮的 `TemplateApplied` 事件里记录直接视觉子元素。在 `HostView.axaml.cs` 中导入 `Avalonia.VisualTree`。把表达式形式的 `public HostView() => InitializeComponent();` 改成带花括号的构造函数，保留 `InitializeComponent();` 并紧接着添加以下代码。用 Debug 配置启动调试，切到控件树示例页后查看调试输出。模板改变并重新应用时事件会再次触发。Release 配置默认省去这些输出。

```csharp
LocalButton.TemplateApplied += (_, _) =>
{
    foreach (var child in LocalButton.GetVisualChildren())
    {
        System.Diagnostics.Debug.WriteLine(child.GetType().FullName);
    }
};
```

应用样式优先应用到公开控件属性、状态或公开 Semantic PART。模板内部某一层的视觉名称可以作为诊断线索，定制应遵照该控件公开的部件契约。 [Avalonia 逻辑树与视觉树](https://docs.avaloniaui.net/docs/fundamentals/visual-and-logical-trees) · [AtomUI 控件注册契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/foundations/control-registration-contracts.md)

## 7.3 弹层宿主

本例使用 `AtomUI.Desktop.Controls.Window`。右侧 `DrawerScope` 宽 380 DIP，抽屉面板宽 350 DIP、在右侧打开，左侧剩余空间可容纳阴影。两个按钮保留同一个抽屉和内容，只改变 `OpenOn`。

```csharp
private void OpenLocal(object? sender, RoutedEventArgs e)
{
    Details.OpenOn = DrawerScope;
    Details.IsOpen = true;
}

private void OpenWindow(object? sender, RoutedEventArgs e)
{
    Details.OpenOn = TopLevel.GetTopLevel(this);
    Details.IsOpen = true;
}
```

先打开局部宿主。面板贴着详情区的右缘，观察其左侧空间和窗口剩余内容。再单击「窗口根打开」，向窗口右边界对照面板位置。示例隐藏遮罩，因此可从同一页继续操作两个切换按钮。在 6.4.0-preview.1 的实现里，以局部元素为锚点时，Drawer 解析内容呈现层；以 `TopLevel` 为锚点时，使用所属根的顶层呈现层。涉及滚动和裁剪时，用实际 `OpenOn` 及其所在的可见范围判断面板的定位。 [Drawer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Drawer/Drawer.cs) · [AtomUI 视觉层架构](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/architecture/systems/rendering/visual-layers.md)

![资源查找、模板边界、局部宿主和顶层弹层根之间的关系示意](./images/popup-host-relationship.svg)

局部抽屉是一种窗口内的覆盖。下拉型 `Popup` 则从触发控件取得定位目标，按平台能力与配置进入当前窗口覆盖层或独立弹层根。后一种情况跨越视觉根，不能把弹层里的局部坐标直接当成原窗口局部坐标。排查资源和输入时，分别确认资源作用域、定位锚点、实际呈现根与关闭后的焦点归还。 [弹层源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Popup/Popup.cs)

从 AtomUI 6.3.5 起，Browser 覆盖层可直接呈现 `TreeViewFlyout` 的默认树。核对树节点展开与选择时，在实际单视图的弹出层打开。原生窗口式交互依照对应桌面平台的能力。 [6.4.0-preview.1 Browser 升级](../extensions-and-deployment/migration-and-compatibility.md)

订单编辑场景可以在打开抽屉的同时保留左侧列表，这个实际效果见 [局部抽屉示例和配图](../controls/overlays-and-dialogs/drawer.md)。

## 7.4 挂载与卸载

示例的 `LabView` 保留三页实例，按钮只更换 `PageHost.Content`。因此切出「布局与输入」时，该页离开视觉树，返回时是同一个实例重新挂载。这类页面应在挂载时建立依赖活动视觉树的订阅，卸载时解除订阅、停止计时器或释放手势句柄。

```csharp
// LayoutView.axaml.cs 的卸载入口，与挂载时创建的两次 Attach 配对。
protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
{
    _drag?.Dispose();
    _hold?.Dispose();
    _drag = null;
    _hold = null;
    base.OnDetachedFromVisualTree(e);
}
```

先做一轮横拖，切换到「属性与绑定」，再返回重复同样动作。页面恢复交互，每次只对应一轮识别。对外部事件源订阅，使用同一发布者和处理器配对解除；对模板自身的部件订阅，在重新应用模板前解除旧部件。需要通知仍在进行的业务操作时，依约定先取消该工作，再释放资源。 [手势挂接句柄源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/Gestures/GestureAttachment.cs)

移除带浮层的区域后，检查原宿主上是否还留有装饰或悬浮按钮。`ScopeAwareOverlayLayerPanel` 标记作用域，`ScopeAwareOverlayLayer` 承载该区域的悬浮内容，`ScopeAwareAdornerLayer` 将装饰绘制到目标上方。重挂到另一个区域时重新查找宿主，避免把原来的层保存在长寿命对象中。
