---
title: 即时消息与通知
---

## 21.5 即时消息与通知

保存订单后的简短确认适合用 `Message`。需要同时给出标题、说明与处理动作时，可使用 `Notification`。两者都由管理器安排位置、数量和生命周期。

### 绑定到实际宿主

视图挂载后，用 `TopLevel.GetTopLevel(this)` 取得实际宿主，随后创建管理器。示例把短消息放在顶部中央，把通知放在右下角。若应用打开多个原生窗口，应在每个窗口创建自己的管理器，并把消息送给操作所属的窗口。Browser 示例展示单个顶层，跨独立窗口的归属与清理见[macOS 双窗口检查](../../appendices/platforms-and-hosts.md)。

```csharp
_messages = new WindowMessageManager(host)
{
    Position = NotificationPosition.TopCenter,
    MaxItems = 2,
    HoverPauseMode = FeedbackHoverPauseMode.None
};
_notices = new WindowNotificationManager(host)
{
    Position = NotificationPosition.BottomRight,
    MaxItems = 1,
    HoverPauseMode = FeedbackHoverPauseMode.None
};
```

### 发送、关闭和释放

用 `Show(IMessage)` 或 `Show(INotification)` 发布内容。管理器用 `MessageCard` 或 `NotificationCard` 呈现数据。示例将短消息和定时通知的 `Expiration` 均设为 4 秒，把带审核按钮的通知设为 `TimeSpan.Zero`，由读者明确关闭或处理。

```csharp
_messages.Show(new Message("ORD-1001 saved")
{
    Type = MessageType.Success,
    Expiration = TimeSpan.FromSeconds(4)
});

_notices.Show(new Notification("Dispatch review", "Confirm the seal for ORD-1001.")
{
    Expiration = TimeSpan.Zero,
    Actions = reviewButton
});
```

可以用 `OnClose` 记录已经关闭的项，悬停时，`None` 保持倒计时，`HoveredCard` 只暂停当前卡片，`AllCards` 暂停整组。`Auto` 按堆叠设置决定范围。定时通知设置 `IsProgressBarEnabled = true` 可展示剩余进度。持有卡片实例时可调用卡片的 `Close()`。持有消息或通知对象时，把它传给相应管理器的 `Close(item)`。需要关闭同一管理器中的全部项时调用 `DestroyAll()`。页面卸载时释放随该视图创建的管理器。

![顶部中央显示保存提示，右下角显示有说明、审核按钮和关闭入口的通知](./images/message-and-notification-hosts.webp)

### 在线操作

1. 点击 **Show review notice**，再点击 **Show message**，比较两者的位置和内容。短消息到时关闭，审核通知继续保留。
2. 点击通知的 **Mark reviewed**，核对订单状态更新、通知关闭。再次发出审核通知，也可直接点通知右上角关闭。
3. 点击 **Show timed notice**，观察进度和自动关闭。连续发短消息时，最多同时保留两条。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="MessageNotification_Display" height="460" source="true" />
