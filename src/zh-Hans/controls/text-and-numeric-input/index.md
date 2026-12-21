---
title: 文本与数值输入
---

输入一半的订单号、候选列表中高亮的仓库和用户最终提交的值，可能同时存在。开发编辑页时先决定哪一个值能发起查询、哪一个值允许保存，再选择输入控件和监听点。

本章用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。桌面项目或 Browser 单视图启用 `UseDesktopControls()` 与相应取值包，在 AXAML 声明 `xmlns:atom="https://atomui.net"`。验证码从 6.3.5 起也可在 Browser 使用，系统剪贴板的桌面练习见 11.5。 [6.4.0-preview.1 Browser 升级](../../extensions-and-deployment/migration-and-compatibility.md) [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 输入订单号、参考值或多行备注 | [11.1 文本框](./text-input.md) |
| 提交关键词，或清除当前结果 | [11.2 搜索框](./search-edit.md) |
| 列出候选，处理异步响应并确认一项 | [11.3 自动完成](./auto-complete.md) |
| 在现有备注中插入人员标识 | [11.4 提及输入](./mentions.md) |
| 分格输入或粘贴验证码 | [11.5 验证码输入](./otp-line-edit.md) |
| 编辑数量，或用步进按钮改变数值 | [11.6 数值输入与步进](./numeric-input.md) |
| 拖动量值、按半星评分或只读展示 | [11.7 滑块与评分](./slider-and-rating.md) |
