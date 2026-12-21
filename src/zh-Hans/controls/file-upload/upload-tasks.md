---
title: 上传任务
---

## 15.2 上传任务

`UploadBatchStatus.Completed` 表示准入流程走到了末尾。同一批次可以有拒绝项，进入队列的文件也可以同时出现成功、失败和仍在上传三种结果。若批次是 `Failed`，先按 `FailureReason` 排查准入过程。用 `Upload.Files` 取得各个 `UploadFile`，按 `Id` 关联业务记录。同名文件可能有不同的 ID。监听 `FileStatusChanged` 时，通过 `e.File` 确认文件，通过 `e.NewStatus` 判断发生了哪次转换。

| `UploadFileStatus` | 如何处理 |
| --- | --- |
| `Ready`、`Queued` | 前者已获准入，尚未排队。后者正在等待上传名额。关闭自动上传时，可调用 `UploadAsync()` 启动上传。 |
| `Uploading` | 读取百分比 `Progress`。若 `IsProgressIndeterminate` 为真，使用不定进度。 |
| `Succeeded` | 读取 `Result`，按服务端返回值保存附件标识。控件此时已释放内容源。 |
| `Failed`、`Cancelled` | 失败时读取 `ErrorMessage`。文件仍有内容源且 `CanUpload` 为真时，可调用 `UploadAsync(file)` 重试。 |
| `Rejected` | 准入策略选择把拒绝项留在列表中展示原因。该项没有可供上传的内容源。 |

### 等待一次手动上传

假设本次提交要求每个文件都准入并传输成功。给 `UploadTransport` 赋值后，在 UI 线程调用下面的方法。它在首次失败时停止，已经准入的条目仍留在队列中，供用户处理。导入 `AtomUI.Controls`、`AtomUI.Desktop.Controls`、`System.Collections.Generic` 和 `System.Threading.Tasks`。

```csharp
static async Task<bool> UploadAttachmentsAsync(Upload upload, IEnumerable<UploadFileInfo> files)
{
    upload.IsAutoUploadEnabled = false;
    var admission = await upload.AddFilesAsync(files);
    if (admission.Status != UploadBatchStatus.Completed ||
        admission.RejectedItems.Count != 0 || admission.AcceptedFiles.Count == 0)
        return false;

    foreach (var file in admission.AcceptedFiles)
    {
        var attempt = await upload.UploadAsync(file);
        if (attempt.Status != UploadAttemptStatus.Succeeded)
            return false;
    }
    return true;
}
```

`UploadAttemptResult` 记录这一次尝试，可能为 `NotStarted`、`Succeeded`、`Failed` 或 `Cancelled`。重试会改变文件的当前状态，原尝试结果仍可用于日志。想处理队列中所有就绪项时，可等待无参 `UploadAsync()` 并逐项检查结果。把自动开关重新设为 `true` 不会补排旧文件。下方 Browser 演示从开始就启用自动上传。

### 实现传输器

给 `UploadTransport` 设置实现 `AtomUI.Controls.IUploadTransport` 的对象。下例展示一个只在本地读取内容的实现。它从 `request.Source` 打开流，适用于没有本地路径的文件。总字节数可以未知，进度报告中保留可空的 `request.Size`。

```csharp
public async Task<UploadResult> UploadAsync(
    UploadRequest request,
    IProgress<UploadProgress> progress,
    CancellationToken cancellationToken)
{
    await using var stream = await request.Source.OpenReadAsync(cancellationToken);
    var buffer = new byte[32];
    long bytesRead = 0;
    int count;
    while ((count = await stream.ReadAsync(buffer.AsMemory(), cancellationToken)) > 0)
    {
        bytesRead += count;
        progress.Report(new UploadProgress(bytesRead, request.Size));
    }

    return UploadResult.Success();
}
```

接入远端服务时，按实际发送的字节报告进度，收到确认再返回成功结果。服务端拒绝时可返回 `UploadResult.Failure(UploadErrorKind.Server, message)`。将取消令牌传到打开、读取和发送操作，让取消按 `OperationCanceledException` 传递。 [传输接口](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls.Shared/Upload/IUploadTransport.cs) · [文件状态](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls.Shared/Upload/UploadFile.cs)

### 复现进度、重试和取消

先看批次读数 `Added: 3` 和 `Rejected: 3`。文件重试只增加一次传输尝试，不会把它作为新文件再次准入。

1. 打开[共用在线案例](./file-selection-and-drop.md)。如果沿用上一节已经添加过文件的页面，先点 **Reset queue**。等队列清空后点击 **Add sample batch**。manifest.txt 完成，labels.txt 首次失败，notes.txt 停在 50%。
2. 点击 labels.txt 右侧的重试图标。示例在同一个文件对象上读到成功状态，显示 `retry succeeded on the same item`。
3. 点击 **Cancel notes**。示例调用 `CancelAsync(file)`，出现 `Cancelled: notes.txt`，文件仍在列表中。
4. 把指针移到 notes.txt 行，点击移除图标。该行消失，`FileRemoved` 触发，读数改为 `Removed: notes.txt`。
5. 点击 **Reset queue** 清空队列。再添加一批样本，点击 **Finish notes**，文件继续读取到末尾，显示 `Finished: notes.txt`。

![上传队列显示 labels.txt 的重试入口、停在 50% 的 notes.txt 和三个拒绝原因](./images/upload-queue-states.webp)

直接移除正在上传的文件时，`RemoveAsync(file)` 先把文件移出列表并触发 `FileRemoved`，返回的任务等待后台工作退出。列表清理逻辑应监听移除事件，不能依赖先收到 `Cancelled`。清空整批文件使用 `ClearAsync()`。 [Upload 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Upload/Upload.cs) · [Upload 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#upload)
