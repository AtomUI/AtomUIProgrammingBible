---
title: 开发 AI 会话界面
---

沿用第 2 章的 `ORD-1001` 发货核对场景，做一个有「发货复核」和「库存盘点」两个会话的桌面工作台。发送问题后，回复会在同一条消息里逐段出现。向上翻阅时列表留在原处，切换会话时保留各自的消息和草稿。回复来自可重复的本地样本，运行时无需模型账户或 API 密钥。[第一个应用](../get-started/first-application.md) · [完整示例工程](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/ConversationUI)

## 38.1 AI Controls 的适用范围与接入

会话 UI 负责呈现消息、采集输入和处理滚动。应用为每个会话保存消息、草稿与已完成的上下文，决定停止和重试如何更新它们。回复源按请求产生文本片段，观察取消令牌并报告完成或失败。本章用 `DemoReplySource` 验证这三层的交接。

本章用已发布的通用控件实现消息、输入和附件区域，不依赖单独的 AI 控件包。2026-12-10 核对的 `AtomUI.AI.Controls` 本地预览包为 `0.1.0-alpha.1`，面向 `net8.0` 和 `net10.0`，绑定 `AtomUI.Desktop.Controls 6.2.13`。其公开入口 `UseAIControls()` 用来注册扩展包，当前可核对的是注册基础。该次核对中，`Sender`、`BubbleList` 等会话控件仍处于设计阶段。不要将该旧包混入本例。本章示例使用 AtomUI `6.4.0-preview.1` 的桌面控件与 Avalonia `12.2.2`，目标框架为 `net10.0`。[本例项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/ConversationUI.csproj)

> [!IMPORTANT]
> `Program.cs` 同时注册桌面控件和 Ant Design 的桌面取值。窗口 AXAML 以 `<atom:Window>` 为根，代码隐藏继承 `AtomUI.Desktop.Controls.Window`。

在 `samples/ConversationUI/` 用 .NET 10 SDK 执行以下命令。成功后会打开「会话工作台」，左侧选中「发货复核」，右侧显示两条初始消息，空输入时「发送」禁用。[完整启动入口](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/Program.cs) · [完整窗口视图](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml)

```sh
dotnet build -c Release
dotnet run -c Release --no-build
```

## 38.2 输入框与消息列表

`LineEdit` 采集输入，`ItemsControl` 按加入集合的顺序渲染消息。`MainWindow.axaml` 的消息模板用 `x:DataType="local:ChatMessage"` 绑定角色和正文。用户消息有浅蓝底，助手消息用白底，并且都带有可读的角色文字。`ShowSession()` 将活动会话的 `Messages` 集合交给列表。[消息模板](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml) · [消息与会话模型](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/Conversation.cs)

输入「给我一份发货复核步骤」，点击「发送」或在输入框按 Enter。`SendAsync()` 去掉首尾空白，先把问题加入会话，再放入一条空的助手消息供流式写入。生成期间禁用发送，连续点击不会再创建请求。`MainWindow.axaml.cs` 中加入消息的关键片段如下。[完整发送逻辑](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml.cs)

```csharp
var reply = new ChatMessage("助手", "");
session.Messages.Add(new ChatMessage("你", prompt, attachment));
session.Messages.Add(reply);
```

## 38.3 流式回复与滚动

`DemoReplySource.ReadAsync()` 按固定顺序产出文本片段。`StreamReplyAsync()` 在 UI 线程的异步事件处理程序中消费它，更新同一个 `ChatMessage.Body`，并由属性通知刷新模板。[本地回复源](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/DemoReplySource.cs) · [完整流式处理](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml.cs)

```csharp
await foreach (var chunk in DemoReplySource.ReadAsync(session.Title, request, retry, cancellation.Token))
{
    cancellation.Token.ThrowIfCancellationRequested();
    message.Body += chunk;
}
```

消息区放在有高度约束的 `ScrollViewer` 中，输入栏位于视口之外。`OnTimelineScrollChanged()` 用 `Extent.Height - Viewport.Height - Offset.Y` 计算当前视口距底部的距离。用户滚到距底部 2 DIP 内时可以跟随，向上翻阅时暂停跟随。内容或视口高度变动时沿用之前的跟随状态。流式输出导致内容变高时，只有正在跟随的列表会调用 `ScrollToEnd()`。

在回复出现「货品数量」后向上滚一段，等待下一段到达。旧消息应留在原位置，「回到最新」应可点。点击「回到最新」或直接滚到底部后，列表跟随余下内容，新段落仍属于原来那条回复。

> [!TIP]
> 调试贴底时同时看 `Extent`、`Viewport` 和 `Offset`。只看 `Offset` 容易把新段落增加的内容高度误判成用户主动翻阅。

### 在线练习

下面用英语显示同一套发货与盘点流程。示例在浏览器本地按固定间隔生成片段，无需接入模型。只使用合成订单，不要填入真实客户信息。

1. 在 **Dispatch** 中点 **Send**。第一段出现后点 **Stop**。文字停在原处，`Completed turns` 仍为 1。
2. 点 **Fail once**。出现 `Interrupted` 后点 **Retry**。向上滚到已有消息，等下一段到达，阅读位置应保持。点 **Latest** 回到末尾。重试复用原回复，完整结束后计数变为 2。
3. 输入一段草稿，切换到 **Inventory** 并发送默认问题。生成期间切回 **Dispatch**，检查草稿还在。再回盘点会话，确认回复已停止且没有混入发货内容。
4. 点 **Reset**，两个会话回到各自的初始问答。下面的桌面练习通过输入「模拟失败」触发同一类错误。

![Dispatch 会话在 Streaming 状态分段输出同一条清单，Stop 可用，已完成轮数仍为 1](./images/conversation-streaming.webp)

*浏览器示例正在生成第二条清单项。Stop 会保留当前消息，只有完整结束才累计轮数。*

<case-preview version="release/6.0" library="AtomUIManualExamples" key="AI_ConversationStream" height="502" source="true" />

## 38.4 停止生成、失败与重试

窗口为每次生成创建一个 `CancellationTokenSource`。停止时，`StopReply()` 清除当前请求、标记该条消息并取消令牌，已经显示的段落继续留在记录里。取消令牌同时传给片段间的等待，循环追加前也检查取消状态。请求在 `finally` 中按对象身份确认自己仍是当前请求，旧请求的收尾不会清掉后来发出的请求。[停止、失败和重试的完整实现](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml.cs)

| 操作 | 界面结果 |
| --- | --- |
| 发送任意问题，等出现第一段，再点「停止生成」 | 已有文字保留，显示「已停止生成」，可以输入并发送下一条。 |
| 发送「模拟失败」并等候 | 收到开头和第一节后显示「样本流已中断，可以重试」，停止按钮禁用。 |
| 点「重试」 | 从原请求的快照重新生成同一条助手消息。重试清空失败片段，完整回复后隐藏错误和重试入口。用户消息只占一条。 |

![前一条回复已停止，当前请求在第一项后中断，Interrupted 与可用的 Retry 按钮同时出现](./images/conversation-retry.webp)

*浏览器示例先停止一次，再点 Fail once。中断时仍为 1 轮。点 Retry 后对照同一个问题，检查清单完整显示四项且轮数变为 2。*

## 38.5 会话切换与上下文

两组初始对话各有一轮已完成的问答。每个 `Conversation` 持有自己的消息、已完成历史、草稿和附件选择。发送时用 `session.History.ToArray()` 取得该会话已完成的问答快照。只有正常结束的流才写入 `History`，停止或失败的部分文本只保存在消息列表。固定回复会显示本次带入几轮，方便检查请求有没有拿错会话。[会话模型](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/Conversation.cs)

从「发货复核」发出问题，出现第一段后切到「库存盘点」，立即在新会话发送「盘点第一步是什么」。盘点回复应显示带入 1 轮，并列出盘点范围和账实差异。切回「发货复核」时，原回复停在已显示的段落并标记为已停止，切换前的草稿继续可编辑。

> [!NOTE]
> 示例把会话保存在进程内。关闭窗口会取消当前生成，重新打开后两组会话从初始问答开始。

## 38.6 内容渲染、附件与引用

助手正文由 `SelectableTextBlock` 显示，保留片段里的换行并可选择复制。附件和来源用模板里的独立字段显示。点击「添加样本附件」会在草稿栏显示「发货复核清单.txt」，再次点击可移除。发送后，附件名随用户消息留在时间线，草稿栏恢复为空。附件按钮只切换固定样本的元数据，运行时无需选取或上传文件。

发货回复正常结束后，`ChatMessage.SourceUri` 获得样本提供的固定 HTTPS 地址。`atom:HyperLinkButton` 从这个字段打开第 2 章的发货核对单，来源链接在回复完成后才出现。接入富内容时，可在消息模板中根据业务类型选择正文渲染器，继续让正文、附件和来源各自绑定到对应字段。[完整内容模板](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/MainWindow.axaml) · [样本来源](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/ConversationUI/DemoReplySource.cs)

![发货复核会话中，用户消息显示已附清单，助手的分段回复下方有可打开的发货核对单链接](./images/conversation-workbench.webp)

*添加样本附件并在「发货复核」发送问题后的完成态。*
