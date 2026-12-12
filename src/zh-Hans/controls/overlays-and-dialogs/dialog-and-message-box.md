---
title: 对话框与消息框
---

## 22.6 对话框与消息框

完成派送前，请用户在明确的宿主中确认 `ORD-1001` 是否已交到 Dock B。需要承载自定义内容和关闭前检查时用 `Dialog`。需要一个标准询问和两项简单决策时，可以用 `MessageBox`。

### 在覆盖层中等待结果

示例用 `PlacementTarget` 指定所属视图上的按钮，以模态覆盖层打开。调用方异步等待 `ShowDialogModalAsync` 完成。使用独立窗口时可选择 `DialogHostType.Window`，并从已挂载在目标窗口的控件发起。平台无法创建原生窗口时会使用覆盖层。

```csharp
var options = new DialogOptions
{
    Title = "Dispatch handoff",
    PlacementTarget = DialogAnchor,
    DialogHostType = DialogHostType.Overlay,
    StandardButtons = DialogStandardButtons.Parse("Cancel,Ok"),
    DefaultStandardButton = DialogStandardButton.Ok
};
var result = await Dialog.ShowDialogModalAsync(note, null, options);
```

`DialogButtonBox` 布置标准或自定义 `DialogButton`，应用用返回值读取决策。`BeforeCloseAsync` 可在真正关闭前执行检查。示例在第一次接受时等待并返回 `false`，提示封签仍需检查；再次点击后返回 `true`，对话框完成关闭并返回结果。等待期间用 `IsConfirmLoading` 表示确认还在处理，取消路径直接放行。

![模态覆盖层中的派送对话框保留所属页面遮罩和两个决策按钮](./images/dialog-overlay.webp)

同一派送确认在 macOS 上以独立窗口打开时，标题栏和对话框边界可单独辨认。下图分别捕获样例的所属窗口与对话框，按实测相对位置组合。

![macOS 的 Dispatch handoff 独立窗口位于所属样例窗口之上，两个原生标题栏可辨认](./images/dialog-native.webp)

### 使用标准消息框

用 `MessageBoxOptions.Style` 指定确认样式，用 `OkButtonText` 和 `CancelButtonText` 表达业务动作。示例用 `ShowMessageBoxModalAsync` 等待结果，设置 `HostType = DialogHostType.Overlay`。对于原生窗口，使用 `HostType = DialogHostType.Window`，在对应平台验证所有者、关闭结果和触发位置的焦点归还。

### 在线操作

1. 点击 **Open overlay dialog** 并点 **OK**，等待关闭前检查。第一次显示封签等待说明，对话框仍打开。
2. 再点 **OK**，读取页面上的对话框结果。重开后点击取消，可观察另一条关闭路径。
3. 点击 **Open message box**，分别试选 **Keep pending** 和 **Handoff complete**，核对返回结果。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Dialog_OverlayResult" height="459" source="true" />
