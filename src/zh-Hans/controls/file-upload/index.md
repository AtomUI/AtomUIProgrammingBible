---
title: 文件上传
---

把六份资料交给 `Upload`，三份进入列表，另外三份因类型、大小和容量被拒。已进入列表的 `labels.txt` 首次传输还会失败。保存附件清单时既要核对准入批次，也要核对每份文件的传输结果。示例用本地 `IUploadTransport` 重现这两步。

本章用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Ant Design 桌面取值。`Upload` 随 `AtomUI.Desktop.Controls` 注册，AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

添加一批文件后，先用 `AdmissionCompleted` 了解哪些文件获得准入，再用 `FileStatusChanged` 观察每项传输的状态。 [Upload 迁移指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#upload)

| 读者任务 | 对应小节 |
| --- | --- |
| 添加文件，核对哪些文件进入队列及哪些被拒绝 | [15.1 文件选择与拖放](./file-selection-and-drop.md) |
| 读取任务进度和结果，取消、重试或移除文件 | [15.2 上传任务](./upload-tasks.md) |

两节共用一项 Browser 演示。示例传输器只读取本地内容，并提供固定的进度与失败情形。应用接入远端服务时，用自己的传输器替换它。
