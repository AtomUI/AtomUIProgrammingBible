---
title: 布局与输入
---

从「框架原理」示例进入「布局与输入」。在固定高度的内层列表里滚动，再在同一个位置继续滚轮。通过页首的两层偏移判断事件在哪一层生效。最后比较同一表面的横向和纵向起手，并用长按区观察“进度已满”与“松手确认”的边界。 [运行示例](./startup-and-registration.md)

## 6.1 测量与排列

父布局测量时提供可用尺寸，子元素报告 `DesiredSize`。随后父布局按自身规则分配排列矩形，元素得到相对父元素的 `Bounds`。`DesiredSize`、排列结果和绘制可见区域可能不同。视口、裁剪与变换决定最终能在屏幕上看到多少。

示例的 `LayoutView.axaml` 为外层滚动区提供有界的 `Grid` 星号行，为内层显式给出 `Height="180"`。内层接收 20 行，每个按钮高度 34 DIP，因此在这个示例中内容高度为 680 DIP。将内层改为 214 DIP 后，滚动到底时内层可见行增多，最大纵向偏移从 500 降至 466 DIP。完成对照后把高度改回 `Height="180"` 并重新运行，后面的读数都按 180 DIP 视口计算。 [Avalonia 布局系统](https://docs.avaloniaui.net/docs/layout)

观察裁剪时，先记下布局给控件的范围，再查 `ClipToBounds`、显式 `Clip` 以及祖先的滚动视口。如果可见区域发生变化，保留原有高度和内容，只改一个限制重试。这样可以判断差异发生在测量、排列还是裁剪。

## 6.2 视口与偏移

AtomUI 桌面滚动容器 `AtomUI.Desktop.Controls.ScrollViewer` 沿用 Avalonia 的滚动范围、视口与偏移契约。每层都相对自己的内容计算这些值。内层滚动到底后，读数示例为 `Offset.Y = 500`。此时外层还可以有自己的可滚动距离。

| 读取属性 | 在内层示例中表示 |
| --- | --- |
| `Extent.Height` | 内容高度 680 DIP。 |
| `Viewport.Height` | 一次能显示的高度 180 DIP。 |
| `Offset.Y` | 视口上沿在内容中的纵向位置，从 0 到 500 DIP。 |

![双层滚动几何示意，内层视口位于自身内容范围内，内外两层各有偏移和边界](./images/nested-scroll-geometry.svg)

两层都把 `VerticalScrollBarVisibility` 设为 `Visible` 以便观察。如果改变可用高度后内层内容可全部显示，先用 `Extent` 和 `Viewport` 判断是否仍有滚动距离。 [滚动容器源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewer.cs)

### 模板中的内容视口

在[展开与折叠](../controls/content-display/expand-and-collapse.md)中展开详情，再收起。默认 `Expander` 模板的 `PART_ContentViewport` 是 `AtomUI.Controls.Primitives.ContentViewport`。动画改变它在父布局中占用的空间，里面的内容仍按自然尺寸排列，超出部分默认被裁剪。旁边的内容会随之移动。要读列表滚到了哪里，仍从 `ScrollViewer` 读取 `Offset`。两者的用途不同。[展开模板](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Expander/Themes/ExpanderTheme.axaml) · [ContentViewport 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Primitives/ContentViewport.cs)

## 6.3 命中与路由

在 `LayoutView.axaml` 的内层列表里，分别把指针移到同一行的左、中、右侧。可从 `TopLevel` 坐标查询命中的视觉元素，再沿视觉祖先确认它属于哪个按钮、视口和外层容器。具有非零布局尺寸的区域还可能被其他元素覆盖，或落在祖先裁剪之外。添加空白区域的交互时，为该表面显式设置背景。纯装饰内容可以用 `IsHitTestVisible="False"` 将命中留给表面本身。

路由事件由注册时定义的路由策略分发。隧道阶段从根向目标，冒泡阶段从目标向上。控件可以将处理过的事件标记为 `Handled`。调试路由时，可以临时用 `AddHandler` 在外层观察已经处理的事件，记录 `e.Source` 和 `e.Handled`。将片段插入 `LayoutView.axaml.cs` 的构造函数，在 IDE 中切换到 Debug 配置并启动调试。把指针放在内层按钮上滚动，在调试输出中找事件源和已处理标记。第 4 章的 Release 配置默认会省去 `Debug.WriteLine` 调用。

```csharp
// LayoutView.InitializeComponent() 之后的临时观测。使用 Avalonia.Input 和 Avalonia.Interactivity。
Outer.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
{
    System.Diagnostics.Debug.WriteLine($"{e.Source} · Handled={e.Handled}");
}, RoutingStrategies.Bubble, handledEventsToo: true);
```

若读取的是另一个控件的局部坐标，先把该点转换到同一个 `TopLevel` 再比较。指针已捕获时，后续事件还受到捕获目标影响。 [Avalonia 输入事件](https://docs.avaloniaui.net/docs/input-interaction/routed-events)

## 6.4 滚动边界与焦点

固定两层视口和行数，只改变内层的 `IsScrollChainingEnabled`。从两层偏移都为 0 的状态开始，指针保持在内层行区域内。

1. 接力开启时，向下滚到内层的 500 DIP。内层仍可移动的过程中，外层偏移保持 0。
2. 在内层底端发出下一次向下滚轮，观察外层偏移开始增加。
3. 用上方按钮关闭接力。让指针回到内层的可见区域，再在内层底端向下滚，两层应保持当前偏移。
4. 把两层滚回顶部，单击内层第一行获得焦点，滚动一次观察焦点目标，再用 Tab 检查键盘导航。视图可以因焦点目标进入可见区而滚动，判断时同时记录两层 `Offset` 和当前焦点元素。

```xml
<atom:ScrollViewer x:Name="Inner" Height="180" VerticalScrollBarVisibility="Visible"
                   IsScrollChainingEnabled="True">
    <StackPanel x:Name="Rows" />
</atom:ScrollViewer>
```

![内层到达 500 DIP 且外层偏移为 0，内外滚动条均可见](./images/nested-scroll-boundary.webp)

轮子落在滚动条、被裁剪的行或外层留白时，测试的是其他命中位置。若实测差异，保留两层尺寸与可见滚动条，先查命中目标和偏移，再查路由。

## 6.5 指针手势

AtomUI 6.4.0-preview.1 提供 `AtomUI.Controls.Input` 中的 `HorizontalDragGesture` 和 `HoldGesture`。本例分别把它们挂在一个专用表面上，表面内的文字不参与命中。每种手势只在自己的表面起手，普通按钮、滚动条和编辑器保留各自的输入行为。 [手势接入文档](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/modules/controls/gesture-input-integration.md)

在横拖区用鼠标主键按下。先明显纵向移动，再横向移动，这一轮已让出。重新起手，先在横向跨过默认 8 DIP 门槛，再继续横拖，观察读数从认领时的 0 开始按 DIP 更新。纵向让出只表示横拖识别器放弃这一轮，进一步出现哪种滚动取决于所在容器的输入配置。 [横拖实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/Gestures/HorizontalDragGesture.cs)

在长按区先试快速松手，再按住至少 650 ms 并在表面内松手。达到时长时可显示满进度，实际确认在符合条件的释放后发生。代码检查 `CancellationReason` 才执行确认逻辑。该表面关闭 Avalonia 自带的鼠标 Holding，以免同一输入有两套长按处理。 [长按实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/Gestures/HoldGesture.cs)

在 `LayoutView.axaml.cs` 的挂载回调中登记两种手势，并保存返回的 `GestureAttachment`。页面移除时释放句柄。键盘可访问的业务确认应走独立的按钮或命令。 [挂载与卸载](./control-tree-and-hosts.md)
