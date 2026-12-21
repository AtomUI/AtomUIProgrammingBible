---
title: 文本
---

## 17.1 文本

一条订单信息可以拆成可换行的标题、允许选择的订单编号、标记匹配位置的搜索结果，以及可以激活的详情链接。这四种文本都能放在普通布局容器中。

| 控件 | 典型用途 | 设置 |
| --- | --- | --- |
| `TextBlock` | 标题、标签和只读说明 | 用 `TextWrapping` 控制换行，用 `TextAlignment` 对齐行内文本。 |
| `SelectableTextBlock` | 订单号、日志和需要复制的只读值 | 拖选文本后从 `SelectedText` 读内容。`SelectionLength` 为零时没有选区，非空时可调用 `CopyAsync()` 并检查返回值。 |
| `HighlightableTextBlock` | 标记搜索结果中的匹配 | 绑定 `HighlightText`，用 `HighlightBackground` 和 `HighlightForeground` 设置匹配区域的颜色。 |
| `HyperLinkTextBlock` | 触发详情导航或打开外部地址 | 处理 `Click`，也可使用 `Command` 和 `CommandParameter`。 |

在视图的 AXAML 中给标题一个有限宽度，再放入订单编号、匹配词输入框和被高亮的文本。示例使用默认策略对匹配片段加粗并高亮，比较时忽略大小写。词为空或找不到时仍显示原文。高亮通过重建 `Inlines` 实现，需要自定义富文本时应自行构建各段内容。

```xml
<atom:TextBlock Width="276" HorizontalAlignment="Left" TextWrapping="Wrap"
                Text="Inventory and packing instructions for order ORD-1001" />
<atom:SelectableTextBlock Text="ORD-1001 · Pending review" />
<atom:LineEdit x:Name="Term" Text="Order" />
<atom:HighlightableTextBlock Text="Order received · Order ready"
                             HighlightText="{Binding #Term.Text}"
                             HighlightBackground="#f9dc7d" HighlightForeground="#322600" />
<atom:HyperLinkTextBlock Content="Open order details" Click="ShowOrderDetails" />
```

`ShowOrderDetails` 在代码隐藏中更新结果区，应用可在同一位置调用自身的导航服务。若要交给系统默认浏览器，先确定目标 URI，再通过当前 `TopLevel` 的 `Launcher.LaunchUriAsync(uri)` 发起请求。键盘用户可以聚焦链接并按 Enter 激活。跨应用复制与外部导航按相应桌面宿主验证。

![同一订单界面显示换行标题、选中的订单编号、两处关键词高亮及已激活的详情链接](./images/text-control-variants.webp)

### 在线操作

拖选 `ORD-1001`，检查文字选区。把 **Match term** 改为 `ready`，高亮移到末尾，再输入一个不匹配的词观察高亮消失。点击 **Open order details**，观察结果区显示订单编号。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Text_Variants" height="455" source="true" />
