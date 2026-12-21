---
title: 验证码输入
---

## 11.5 验证码输入

用桌面包的 `AtomUI.Desktop.Controls.OtpLineEdit` 输入有固定长度的验证码。`Text` 保存完整值，分格表示逐位输入位置。验证码发送与服务端校验由业务流程承担。

```xml
<atom:OtpLineEdit x:Name="Code" Length="6" InputMode="Numeric"
                  IsClearButtonEnabled="True" Completed="OnCompleted" />
```

| 成员 | 用法 |
| --- | --- |
| `Length` | 先设置长度，再写入 `Text`。回填时同样要检查有效长度。 |
| `InputMode` | `Numeric` 只保留数字，`AlphaNumeric` 保留字母数字，`Text` 允许普通字符。 |
| `Text` | 字段的完整值，适合绑定到单个属性。 |
| `Completed` | 填满长度时通知应用，可从 `e.Text` 读取本次完成的文本。 |

`InputFormatter` 处理正在输入或粘贴的片段，`TextFormatter` 处理组合后的文本。若规则只要求数字，先用 `InputMode="Numeric"` 复现过滤。需要额外业务规则时再为相应阶段提供格式化器，分别试一次整段粘贴和中间替换。

### 试用粘贴和分格输入

AtomUI 6.3.5 起，Browser 单视图可直接使用 `OtpLineEdit`。示例只使用合成数据。先在第一格输入 `482619`，填满后查看完成次数，然后点击 **Reset**。

1. 复制 `A4-82619Z`，聚焦数字区第一格，使用系统粘贴快捷键。六格依次显示 `482619`，已输入位数为 6，完成事件触发一次。网页能否读取剪贴板取决于浏览器权限和嵌入方式。
2. 在 **Character input** 中用输入法确认一个字符。观察计数只增加一次。候选组合期间的临时文字不应作为最终输入重复写入。
3. 再点 **Reset**，检查两组内容及计数均已清空。

[OtpLineEdit 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.cs) · [共享输入实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/AbstractOtpInput.cs) · [Browser 输入初始化](../../extensions-and-deployment/migration-and-compatibility.md)

![合成验证码粘贴后只保留数字，六格填满并发出一次完成通知](./images/otp-line-edit-paste.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="OtpLineEdit_Paste" height="402" source="true" />

### 桌面练习

需要核对从其他应用复制、切换窗口和粘贴时的焦点行为时，可使用桌面工程。获取手册源码后，从仓库根目录用 .NET 10 SDK 运行。 [桌面验证示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/OtpEntryWorkbench)

```sh
dotnet run --project samples/OtpEntryWorkbench/OtpEntryWorkbench.csproj -c Release
```
