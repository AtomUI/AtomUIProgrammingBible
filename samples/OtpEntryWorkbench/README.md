# 验证码输入

在有 .NET SDK 10.0.403 的桌面环境中，从手册仓库根目录运行。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Alibaba Sans 6.3.2。

```sh
dotnet run --project samples/OtpEntryWorkbench/OtpEntryWorkbench.csproj -c Release
```

复制合成文本 `A4-82619Z`，单击第一格并按平台的粘贴快捷键。数字模式保留 `482619`，六格填满时应用收到一次 `Completed`。单击 Reset 可重来。
