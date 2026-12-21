---
title: 文本与图像
---

订单号需要能选择和复制，包裹照片要区分正在加载、加载失败和可以预览。若同时提供图标、二维码或动效，还要让用户在图像未加载、扫描失败或关闭动效时，照样能读到订单号和状态。

示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。桌面控件组的注册也会启用公共控件组。AXAML 使用 `xmlns:atom="https://atomui.net"`，Ant Design 图标使用 `xmlns:antdicons="https://atomui.net/icons/antdesign"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 对照换行、选择、高亮和链接 | [17.1 文本](./text.md) |
| 在狭窄区域阅读完整的长文本 | [17.2 长文本](./long-text.md) |
| 直接使用、托管或复用同一图标 | [17.3 图标](./icons.md) |
| 显示加载、失败和替换图源的结果 | [17.4 异步图像](./async-image.md) |
| 放大单张图、在图组中切换并关闭预览 | [17.5 图片预览](./image-preview.md) |
| 显示头像、缺图回退与折叠成员 | [17.6 头像](./avatar.md) |
| 编码订单编号并限定水印覆盖范围 | [17.7 二维码与水印](./qr-and-watermark.md) |
| 播放标题入场、切换标签和显示工作状态 | [17.8 文本动效](./text-motion.md) |
