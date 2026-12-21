---
title: 文本框
---

## 11.1 文本框

在同一个订单页，订单号适合带前缀的单行输入，仓库参考值适合基本文本框，多行包装备注适合文本域。三者在桌面包中对应 `AtomUI.Desktop.Controls.LineEdit`、`TextBox` 和 `TextArea`，共享常用文本编辑属性。

```xml
<atom:LineEdit Text="1001" LeftAddOn="ORD-" IsClearButtonEnabled="True" />
<atom:TextBox Text="Warehouse A" IsReadOnly="True" />
<atom:TextArea PreferredLines="2" MaxLength="60" IsShowCount="True" />
```

| 控件或属性 | 用途 |
| --- | --- |
| `LineEdit.LeftAddOn`、`RightAddOn` | 在输入边框外放前缀、单位或操作。需要内容在边框内时用 `InnerLeftContent`、`InnerRightContent`。 |
| `TextBox.IsReadOnly` | 允许查看内容，阻止在输入框内编辑。应用仍能更新绑定值。 |
| `TextArea.PreferredLines` | 用可见行数控制常规高度。较长的内容可在输入区域内滚动。 |
| `MaxLength`、`IsShowCount` | 限制输入长度并提供计数反馈。 |
| `IsClearButtonEnabled` | 允许控件显示清除入口。默认关闭。只读状态和焦点也会影响入口。 |

需要密码输入时设置 `PasswordChar`。`IsRevealButtonEnabled` 允许模板显示显密按钮，默认关闭。实际密码是否可见读 `RevealPassword`。清除按钮和显密按钮是两个独立开关，给其中一个设值后检查另一个仍保持原状态。

`Text` 表达输入内容，装饰用独立属性提供。例如上面的订单编号文本读作 `1001`，应用要请求完整的键时，可在命令里拼接 `ORD-`。如果编辑中允许取消，先把输入写入草稿，确认后再更新业务对象。 [LineEdit 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Input/LineEdit.cs) · [输入基类](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Input/AbstractTextInput.cs) · [属性与绑定](../../fundamentals/properties-and-binding.md)

在案例中改变订单尾号，比较装饰和 Text 读数。将仓库参考值切到可编辑，修改文本后点 Apply，确认应用提交的值随之更新。多行备注可以换行并观察计数。应用使用 AtomUI 6.4.0-preview.1 和 Avalonia.Browser 12.2.2 的非多线程宿主时，需从重新发布的 Browser 制品复验 `LineEdit` 的输入法提交。6.4.0-preview.1 的文本长度上限也应用于整体赋值，回填历史值时要核对截断。实机系统输入行为仍按交付宿主核对。 [6.4.0-preview.1 Browser 升级](../../extensions-and-deployment/migration-and-compatibility.md)

![订单号有独立前缀，参考值和多行备注使用各自的输入控件](./images/text-input-variants.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="TextEdit_Input" height="410" source="true" />
