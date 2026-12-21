---
title: 气泡确认
---

## 22.4 气泡确认

归档订单草稿前，可在归档按钮旁请用户确认。用 `PopupConfirm` 包住触发按钮，把问题写在 `Title`，把影响写在 `Description`。将实际归档接到 `Confirmed`，把取消时的可见反馈接到 `Cancelled`。

```xml
<atom:PopupConfirm Placement="RightEdgeAlignedTop" PopupHostMode="Overlay"
                   IsArrowVisible="True" Title="Archive this draft?"
                   Description="The active list will remove ORD-1001."
                   OkText="Archive" CancelText="Keep draft"
                   Confirmed="ArchiveDraft" Cancelled="KeepDraft">
    <atom:Button Content="Archive draft" />
</atom:PopupConfirm>
```

`OkText` 和 `CancelText` 使用动作名称，让用户知道按下后会发生什么。示例的归档处理程序更新状态并增加计数。需要绑定命令时，可在 `Confirmed` 中执行应用命令并处理提交结果。

![归档按钮右侧的气泡显示影响范围、保留草稿和归档两个动作](./images/popup-confirm-actions.webp)

取消入口由 `IsCancelButtonVisible` 决定。若说明内容需要突出显示订单号，用 `DescriptionTemplate` 配合 `Description`。无论怎样排版，只有确认路径可以修改订单。

### 在线操作

点击 **Archive draft**，先选 **Keep draft**，核对归档次数仍为 0。再次打开并选 **Archive**，计数只增加一次，状态变为 **Draft archived**。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="PopupConfirm_ConfirmCancel" height="354" source="true" />
