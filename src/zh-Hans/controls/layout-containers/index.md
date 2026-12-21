---
title: 布局容器
---

把订单列表放到可缩放窗口里，先拖窄可用区域。字段要上下排列时选栅格，按钮要随内容换行时用 Flex。若操作区要先改成短入口、再完全收起，请看 `AdaptiveLayout`。用户需要自己分配空间时，改用分割面板。

本章示例使用 AtomUI 6.4.0-preview.1 和 Avalonia 12.2.2。桌面项目按入门章启用 `UseDesktopControls()` 及 Ant Design 桌面取值，在 AXAML 中声明 `xmlns:atom="https://atomui.net"`。Browser 示例使用同一组控件与取值，运行入口为单视图应用。 [启动与注册](../../fundamentals/startup-and-registration.md)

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
| 根据宿主宽度切换完整、紧凑与隐藏状态，或给后代发布断点 | [8.9 响应式断点](./breakpoints.md) |
