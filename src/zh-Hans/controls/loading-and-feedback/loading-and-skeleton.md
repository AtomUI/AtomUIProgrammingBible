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

![左侧在原订单区域显示刷新提示，右侧详情使用头像和两行骨架占位](./images/loading-and-skeleton.webp)

### 在线操作

点击 **Start loading**，同时观察左侧的区域等待提示与右侧的骨架。点击 **Finish loading**，核对左侧刷新后的订单和右侧详情已经可读，两块区域的边界保持一致。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="LoadingAndSkeleton_State" height="355" source="true" />
