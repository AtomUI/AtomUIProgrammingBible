---
title: 加载与反馈
---

提交派送单时，知道工作量就显示进度，无法预测耗时就显示等待状态。请求结束后，先区分「没有数据」和「操作失败」。需要用户处理的结果留在页面或通知里，简单的成功确认可以自动消失。

本章用 `ORD-1001` 的派送工作流贯穿六节。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 在刷新时保留已有内容，或为首次加载预留布局 | [21.1 加载与占位](./loading-and-skeleton.md) |
| 用同一个数值展示四种进度 | [21.2 进度](./progress.md) |
| 让用户从空查询恢复，或从失败结果重试 | [21.3 空状态与结果](./empty-and-result.md) |
| 将警告放在相关内容旁，提供操作与关闭入口 | [21.4 页内警告](./alert.md) |
| 在当前宿主显示短消息和带动作的通知 | [21.5 即时消息与通知](./message-and-notification.md) |
| 在同一视图内逐步高亮目标，完成或退出引导 | [21.6 操作引导](./tour.md) |
