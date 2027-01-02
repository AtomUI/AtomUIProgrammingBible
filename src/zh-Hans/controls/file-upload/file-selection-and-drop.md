---
title: 文件选择与拖放
---

## 15.1 文件选择与拖放

`AtomUI.Desktop.Controls.Upload` 用 `Files` 保存队列项。文件选择按钮用 `UploadTrigger`，拖放目标用 `UploadDropZone`，默认拖放区的内容由 `UploadDefaultDropArea` 提供。文件来源不同，进入控件后仍经过同一套准入规则。

文件的内容可由 `IUploadFileSource` 提供。传输器通过 `OpenReadAsync` 取得流，因此浏览器没有本地文件路径也可以传输。用完流后及时释放，并检查取消后队列中的文件能否重试。

```xml
<atom:Upload x:Name="Attachments" IsAutoUploadEnabled="True" IsMultipleEnabled="True"
             MaxCount="3" MaxConcurrentUploads="2">
    <atom:Upload.TriggerContent>
        <StackPanel Spacing="12">
            <atom:UploadDropZone DirectoryDropMode="Reject"
                                 IsOpenFileDialogOnClick="False">
                <atom:UploadDefaultDropArea Header="Drop text files here" />
            </atom:UploadDropZone>
            <atom:UploadTrigger SourceKind="Files">
                <atom:Button Content="Choose files" />
            </atom:UploadTrigger>
        </StackPanel>
    </atom:Upload.TriggerContent>
</atom:Upload>
```

| 配置 | 用法 |
| --- | --- |
| `AllowedFileTypes` | 给出 `FilePickerFileType` 列表。示例使用 `new FilePickerFileType("Text files") { Patterns = ["*.txt"] }`。文件选择器用这些规则过滤可见项，控件的输入管线也执行准入。 |
| `AdmissionPolicy` | 补充异步业务判断。示例检查每个文件的大小元数据，要求有明确大小且在 256 字节以内。实现 `IUploadAdmissionPolicy` 时使用传入的取消令牌，并避免访问控件。 |
| `IsMultipleEnabled`、`MaxCount` | 前者限制用户一次选择或拖入的顶层项目数，后者限制有效队列容量。示例允许多选，最多保留三项。 |
| `CountOverflowBehavior` | 默认 `RejectExcess`。按批次顺序接受剩余容量内的文件，拒绝超出项。 |
| `IsAutoUploadEnabled`、`MaxConcurrentUploads` | 为 `UploadTransport` 提供传输器。示例自动调度已准入的文件，最多同时上传两个。 |

### 核对输入批次

程序持有文件内容源时，可把 `UploadFileInfo` 列表传给 `AddFilesAsync`。浏览器里的 Add sample batch 用的就是这条入口。它可显式传入批量数据，仍受类型、业务规则与容量约束。在代码中等待 `Attachments.AddFilesAsync(files)`，返回的类型是 `UploadAdmissionResult`。在当前调用里读取 `AcceptedFiles` 和 `RejectedItems` 即可。文件选择器和拖放也会触发 `AdmissionCompleted`，因此示例统一从事件参数更新统计。两条路径不要重复计数。

从空队列点击 **Add sample batch**，核对 `Added: 3` 和 `Rejected: 3`。此时输入批次已完成，队列里的三个文件仍可处于不同的传输状态。示例按 UTF-8 编码后的字节数检查大小。`cover.png` 因类型被拒，`oversize.txt` 有 257 字节，恰好超过上限 1 字节，`spare.txt` 则超出剩余容量。此时队列已满。若要改用自己的文件，先点 **Reset queue**。等队列清空后，用 **Choose files** 选择一份不超过 256 字节的本地 TXT，或把它拖到示例的放置区。Browser 示例设置 `PreferFileDialogPolyfill`，让嵌入页通过 HTML 文件输入取得选择结果。任务进度与重试见 [上传任务](./upload-tasks.md)。

![上传示例的拖放区、文件选择按钮和 TXT、容量及大小限制](./images/upload-drop-target.webp)

在桌面应用中，用 `UploadTrigger SourceKind="Directories"` 打开目录选择器，或设置 `DirectoryDropMode` 决定拖入目录时拒绝、读取顶层文件还是递归读取。默认拒绝拖入目录。原生文件或文件夹选择器，以及从系统文件管理器拖入，需在目标桌面宿主核对。 [Upload 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Upload/Upload.cs) · [文件拖放契约](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/controls/desktop/data-entry/upload/drag-drop-design.md)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Upload_Queue" height="594" source="true" />
