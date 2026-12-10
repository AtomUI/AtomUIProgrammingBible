---
title: 上传任务
---

## 15.2 上传任务

每个准入的文件在 `Upload.Files` 中对应一个 `UploadFileItem`。用 `Id` 跟踪同一个任务，读取 `Status`、`Progress`、`ErrorMessage` 和 `Result`。同名文件也可能属于不同任务，按 ID 匹配事件和列表项。

| 状态 | 可观察结果 |
| --- | --- |
| `Pending` | 项已进入列表，正在等待传输开始。 |
| `Uploading` | 传输器处理内容，通过进度接口更新 `Progress`，单位是百分比。 |
| `Success` | 传输返回成功结果，应用可读 `Result` 中的存储 ID、地址或业务元数据。 |
| `Failed` | 任务保留错误信息。有原始内容源和传输器的失败项可在列表中重试。 |
| `Cancelled` | 任务被取消。用移除操作取消时，控件等任务停止后再从列表移除该项。 |

### 由应用实现文件传输

`IFileUploadTransport.UploadAsync` 接受文件信息、进度接收器和取消令牌。用 `fileInfo.Source.OpenReadAsync(cancellationToken)` 读内容并释放流。`Path` 可能为空，尤其是浏览器或受限存储来源。

```csharp
await using var stream = await fileInfo.Source.OpenReadAsync(cancellationToken);
var buffer = new byte[32];
var bytesRead = 0L;
int count;
while ((count = await stream.ReadAsync(buffer.AsMemory(), cancellationToken)) > 0)
{
    bytesRead += count;
    progress?.Report(new FileUploadProgress
    {
        BytesSent = bytesRead,
        TotalBytes = fileInfo.Size ?? 0,
    });
}
```

上面的片段演示读取和进度。远端实现要按实际已发送内容报告进度，并在接到服务端结果后返回成功或失败。将取消令牌传到打开、读取和发送过程，取消时保留 `OperationCanceledException` 的语义。示例传输器在本地读完后返回模拟结果。 [传输接口](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Controls.Shared/Net/IFileUploadTransport.cs)

### 复现进度、失败与重试

1. 打开[共用在线案例](./file-selection-and-drop.md)，点击 Add sample batch。manifest.txt 完成，labels.txt 首次失败，notes.txt 停在 50%。
2. 点击 labels.txt 右侧的重试图标。控件沿用原来的任务 ID 和内容源，重新排队。这次模拟传输会成功。
3. 在 notes.txt 仍在上传时，把指针移到该行，点右侧的移除图标。看到 Cancelled 后，检查该行已移除。想比较成功路径时，从重置后的队列再加一次样本，然后点 Finish notes 让它继续读取到末尾。

![上传队列显示 labels.txt 的失败重试入口，以及停在 50% 的 notes.txt 进度条](./images/upload-queue-states.webp)

`UploadTaskCompleted`、`UploadTaskFailed` 和 `UploadTaskCancelled` 分别报告终态。需要自动清理已完成的显示项时，可以设置 `SuccessAutoRemoveDelay`，业务附件仍由应用的数据模型保存。 [UploadFileItem 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Controls/Upload/UploadFileItem.cs)
