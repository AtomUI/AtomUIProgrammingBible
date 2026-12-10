---
title: 布局容器
---

为订单页面安排摘要、操作、详情和列表时，先确定什么条件会改变布局。可以由容器宽度改变列跨度，由内容尺寸决定换行，也可以让用户拖动两个面板之间的边界。

本章示例使用 AtomUI 6.3.3 和 Avalonia 12.2.1。桌面项目按入门章启用 `UseDesktopControls()` 及 Ant Design 桌面取值，在 AXAML 中声明 `xmlns:atom="https://atomui.net"`。Browser 示例使用同一组控件与取值，运行入口为单视图应用。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 想完成的布局 | 对应小节 |
| --- | --- |
| 按同一套 24 列宽度分配内容 | [8.1 行列栅格](./grid.md) |
| 按子项基础尺寸伸缩并自动换行 | [8.2 弹性布局](./flex-panel.md) |
| 分开一组操作，或连接相邻输入框 | [8.3 间距与紧凑组合](./spacing.md) |
| 标出段落或行内内容的边界 | [8.4 分隔线](./separator.md) |
| 排列高度不同的卡片 | [8.5 瀑布流](./masonry.md) |
| 让用户拖动面板边界 | [8.6 分割面板](./splitter.md) |
| 在桌面窗口中打开或收起侧栏 | [8.7 侧栏](./split-view.md) |
| 让溢出内容滚动并控制内外接力 | [8.8 滚动区域](./scrolling.md) |
| 将同一宽度条件交给多个后代控件使用 | [8.9 响应式断点](./breakpoints.md) |
