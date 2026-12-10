---
title: 验证码输入
---

## 11.5 验证码输入

用桌面包的 `AtomUI.Desktop.Controls.OtpLineEdit` 输入有固定长度的验证码。`Text` 保存完整值，分格表示逐位输入位置。验证码发送与服务端校验由业务流程承担。

```xml
<atom:OtpLineEdit x:Name="Code" Length="6" InputMode="Numeric"
                  IsAllowClear="True" Completed="OnCompleted" />
```

| 成员 | 用法 |
| --- | --- |
| `Length` | 指定格数和本地完成长度。 |
| `InputMode` | `Numeric` 只保留数字，`AlphaNumeric` 保留字母数字，`Text` 允许普通字符。 |
| `Text` | 字段的完整值，适合绑定到单个属性。 |
| `Completed` | 填满长度时通知应用，可从 `e.Text` 读取本次完成的文本。 |

示例以 `A4-82619Z` 为合成输入。聚焦第一格后按平台粘贴快捷键，数字模式会保留 `482619`。检查分格内容、已输入位数及完成事件计数，再重置并重复。实际系统剪贴板的入口以所用桌面环境为准。 [OtpLineEdit 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.cs) · [共享输入实现](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Controls/Input/AbstractOtpInput.cs)

本节的完整示例使用桌面宿主。获取手册源码后，从仓库根目录用 .NET 10 SDK 运行。 [桌面验证示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/OtpEntryWorkbench)

```sh
dotnet run --project samples/OtpEntryWorkbench/OtpEntryWorkbench.csproj -c Release
```

![合成验证码粘贴后只保留数字，六格填满并发出一次完成通知](./images/otp-line-edit-paste.webp)
