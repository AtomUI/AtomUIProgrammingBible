---
title: 加载与占位
---

## 21.1 加载与占位

刷新已经可见的订单数据时，用 `Spin` 在原内容上显示局部的等待提示。首次请求详情时，用 `Skeleton` 为标题、头像和描述预留位置。把占位和真实内容放在尺寸相同的容器里，可以减少请求结束时的布局跳动。

### 区域内的等待

让 `Spin` 包住需要刷新的内容，把 `IsSpinning` 绑定到刷新状态。示例用 `Tip` 提示用户正在刷新订单。

```xml
<atom:Spin x:Name="Refresh" IsTipVisible="True" Tip="Refreshing orders"
           HorizontalAlignment="Stretch" HorizontalContentAlignment="Stretch">
    <Border Height="150" Padding="16">
        <TextBlock Text="Order ORD-1001" />
    </Border>
</atom:Spin>
```

只需要旋转图形时可以放置 `SpinIndicator`。自定义加载图标要随 `Spin` 尺寸预设变化时，清除图标上显式设置的宽高。需要显示区域加载时，由 `Spin` 承载原内容和等待状态，并可通过 `IsMaskBackgroundEnabled`、`IsMaskBlurEnabled` 配置遮罩表现。

### 布置可替换的骨架

`Skeleton.IsLoading` 切换占位与实际内容，`IsShimmerEnabled` 控制骨架是否播放扫光。可通过 `TitleWidth`、`ParagraphRows` 和 `ParagraphLastLineWidth` 让占位接近实际排版。

```xml
<atom:Skeleton x:Name="Placeholder" IsShowAvatar="True" AvatarSize="42"
               TitleWidth="60%" ParagraphRows="2" ParagraphLastLineWidth="55%" IsShimmerEnabled="True">
    <StackPanel Spacing="8">
        <TextBlock Text="Dispatch details" />
        <TextBlock Text="Office supplies · Dock B" />
        <TextBlock Text="Ready to hand off." />
    </StackPanel>
</atom:Skeleton>
```

需要贴合自定义表单或卡片时，可组合 `SkeletonAvatar`、`SkeletonButton`、`SkeletonImage`、`SkeletonInput`、`SkeletonLine`、`SkeletonNode`、`SkeletonParagraph` 与 `SkeletonTitle`。真实应用在请求开始时启用等待状态，并在成功、取消或失败后结束等待。失败与空结果的后续呈现见[空状态与结果](./empty-and-result.md)。

### 用独立骨架预留打包标签

在 `MainView.axaml` 的标签区把 `Pending` 和真实内容 `LabelContent` 放在同一个固定高度的 `Grid` 中。两层使用一致的列定义。下面节选等待层。二维码将占据左侧 100 × 100 DIP，中间预留目的地标签与编辑框，右侧给确认按钮。

```xml
<Grid x:Name="Pending" ColumnDefinitions="112,*,116" ColumnSpacing="16" IsVisible="False">
    <atom:SkeletonImage Width="100" Height="100" />
    <StackPanel Grid.Column="1" Spacing="12" VerticalAlignment="Center">
        <atom:SkeletonNode Width="120" Height="24" HorizontalAlignment="Left" />
        <atom:SkeletonInput Width="224" HorizontalAlignment="Left" />
    </StackPanel>
    <atom:SkeletonButton Grid.Column="2" Width="104" VerticalAlignment="Center" />
</Grid>
```

在 `ToggleLoading` 中，让 `Pending.IsVisible = busy`、`LabelContent.IsVisible = !busy`。等待时隐藏输入和确认操作，结束后恢复同一组控件，避免新建输入框覆盖用户的修改。

![左侧保留原订单，右侧为头像和段落骨架，下方依次为图像、标题、输入框和按钮占位](./images/loading-and-skeleton.webp)

### 在线操作

点击 **Start loading**，同时观察左侧的区域等待提示与右侧的骨架。点击 **Finish loading**，核对左侧刷新后的订单和右侧详情已经可读，两块区域的边界保持一致。

**Destination** 的初值为 `Dock B`。勾选 **Text indicator** 再开始加载。`Refresh.CustomIndicator` 此时使用文字 `•••` 绘制旋转圆点，`Tip` 继续说明刷新状态。核对下方的图像、输入框和按钮均被占位替代。结束加载后，点击 **Confirm**，应显示 `Confirmed: Dock B`。也可以先改成 Dock C，再重复一轮验证输入保留。取消勾选可恢复默认等待指示。

![结束加载后，原位置显示二维码、目的地编辑框与确认按钮，底部读数为 Confirmed: Dock B](./images/loading-confirmed.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="LoadingAndSkeleton_State" height="505" source="true" />
