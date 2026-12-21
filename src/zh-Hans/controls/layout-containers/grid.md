---
title: 行列栅格
---

## 8.1 行列栅格

要让订单摘要和操作区在宽处并排、窄处各占一行，可以用行容器 `Row` 和列 `Col`。两个类型属于 `AtomUI.Controls`，由桌面控件包带入。先给行确定可用宽度，再检查子列落在哪一行、各占多少份。

### 最小用法

将下面的 `Row` 放入有界宽度的容器，例如 `Grid` 的星号列。普通宽度下用 16 份和 8 份，`xs` 时两列各用 24 份。

```xml
<atom:Row Gutter="12,8" IsWrapped="True">
    <atom:Col Span="16" Xs="24" Sm="16">
        <TextBlock Text="订单摘要" />
    </atom:Col>
    <atom:Col Span="8" Xs="24" Sm="8">
        <TextBlock Text="操作" />
    </atom:Col>
</atom:Row>
```

| 成员 | 使用方式 |
| --- | --- |
| `Col.Span` | 用 0–24 份描述列宽。当前跨度为 0 时，该列不占布局位置。响应式值可随宿主断点覆盖。 |
| `Row.Gutter` | 单值设水平间隔，`"12,8"` 分别给出水平和垂直间隔。 |
| `Row.IsWrapped` | 默认为 `true`。当前行容纳不下时安排到下一行。 |
| `Col.Offset`、`Order` | 分别给列预留前置栅格和调整布局顺序。核对键盘遍历顺序时，仍应实际走一遍焦点。 |

行会读取最近的 `IMediaBreakAwareControl`。在无限可用宽度下测量时，行无法按一个确定的总宽度分配跨度。遇到列未换行，优先检查父容器给出的宽度和当前断点，再检查跨度。 [Row 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Grid/Row.cs) · [Col 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Grid/Col.cs)

### 宽窄对照

在「响应式断点」示例中依次点击 Wide、Compact、Narrow。Compact 时 504 DIP 已低于本例的 576 DIP 断点，所以栅格会先于 Flex 换行。宽时两列在一行，窄时两列各占一行，顺序一致。 [响应式断点与在线示例](./breakpoints.md)

![宽容器中的 24 列布局，订单摘要和操作同处一行](./images/responsive-grid-wide.webp)

![窄容器中的 24 列布局，订单摘要和操作分两行](./images/responsive-grid-narrow.webp)

要在同一断点改变跨度和顺序，先把上例两列中的 `TextBlock` 改为可聚焦的 `atom:Button`，把原来的 `Text` 文案写到 `Content`。只将第一列的 `Xs="24"` 换成 `Xs="{atom:ColInfo Span=24, Order=2}"`。这里的 `ColInfo` 标记扩展生成 `GridColSize`，没有指定的成员沿用列上的设置。调窄后对照画面顺序与 Tab 顺序，避免只靠视觉排序表达操作次序。
