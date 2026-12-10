---
title: 文件上传
---

给订单附上清单、标签打印说明或质检资料时，`Upload` 负责组织文件入口、准入和上传队列。应用通过 `IFileUploadTransport` 实现内容读取与传输，并根据任务结果保存业务附件。

本章用 AtomUI 6.3.4、Avalonia 12.2.1 和 Ant Design 桌面取值。`Upload` 随 `AtomUI.Desktop.Controls` 注册，AXAML 使用 `xmlns:atom="https://atomui.net"`。 [启动与注册](../../fundamentals/startup-and-registration.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 添加文件，核对哪些文件进入队列及哪些被拒绝 | [15.1 文件选择与拖放](./file-selection-and-drop.md) |
| 读取任务进度和结果，取消、重试或移除文件 | [15.2 上传任务](./upload-tasks.md) |

两节共用一项 Browser 演示。示例传输器只读取本地内容，并提供固定的进度与失败情形。应用接入远端服务时，用自己的传输器替换它。
