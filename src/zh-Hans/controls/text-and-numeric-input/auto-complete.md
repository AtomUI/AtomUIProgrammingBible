---
title: 自动完成
---

## 11.3 自动完成

桌面包的 `AtomUI.Desktop.Controls.AutoComplete` 在用户输入时列出候选。应用从 `Value` 读编辑文本，从 `SelectedOption` 读当前所选的候选对象。候选列表的 `ActiveIndex` 和 `ActiveItem` 表示下一次确认目标，业务代码应在确认后再使用实际选中项。示例关闭 `IsCompletionEnabled`，让正在输入的前缀、键盘高亮和确认写入容易区分。

| 控件 | 用法 |
| --- | --- |
| `AutoComplete` | 从单行输入中选择候选。 |
| `AutoCompleteSearchEdit` | 选择后还能单独发出 `SearchRequested`，用于有明确提交动作的搜索。 |
| `AutoCompleteTextArea` | 让候选弹层跟随多行编辑中的光标行。例子用候选的 `Content` 提供完整多行便签。需要在任意一段文本里保留前后内容并局部插入时，参见 [提及输入](./mentions.md)。 |

在视图中为控件留出实际输入宽度，如下方案例在两列中让三个输入框各自铺满可用宽度。定义候选时可用 `AutoCompleteOption.Header` 提供显示名称，`Content` 提供确认后写入的文本。

```xml
<atom:CompactSpace HorizontalAlignment="Stretch">
    <atom:CompactSpaceAddOn Content="Order" />
    <atom:AutoComplete x:Name="Queued" atom:CompactSpace.ItemSize="1*"
                       HorizontalAlignment="Stretch" IsCompletionEnabled="False"
                       PopupHostMode="Overlay" PlaceholderText="Type p then a"
                       QueryDelay="0:0:0" QueryTimeout="0:1:0" />
</atom:CompactSpace>
```

### 让候选列表与编辑区对齐

把上方片段放到 `MainView.axaml` 的左列。`AutoComplete` 与 `AutoCompleteSearchEdit` 都继承了 `CompactSpaceAwareAutoComplete`，可以直接放入[紧凑组合](../layout-containers/spacing.md)。`Order` 前缀按内容占宽，编辑区拿走剩余宽度。输入时，检查焦点边框从前缀右侧开始，候选弹层的左右边缘与编辑区对齐。前缀本身不计入请求文本。

候选弹层内的 `CandidateList` 用 `CandidateListItem` 呈现每个选项。用方向键移动高亮时先看当前项，再看下方的提交读数。按 Esc 可以关闭候选而保留已输入的前缀。

### 用乱序响应验证候选

设定 `OptionsSource` 可读取应用已有的选项。需要后端搜索时，为 `OptionsAsyncLoader` 提供 `ICompleteOptionsAsyncLoader`。控件将当前前缀传给 `LoadAsync`，`MinQueryLength` 默认 1。`QueryDelay` 用于合并快速输入，`QueryTimeout` 限制本次查询等待时间。实现共用加载逻辑时用 `AsyncLoadOutcome<TResult>` 的 `Successful`、`Fault`、`Cancel`、`Timeout` 或 `Skip` 工厂表达结果。只有成功且仍属于本次请求的结果才能覆盖界面。发起新请求时，控件会取消上一项。把取消令牌传给网络请求，并在返回数据前检查令牌。6.4.0-preview.1 的异步加载协调器会跳过已被替代的请求。加载器仍应响应取消，及时停止无用的网络和解析工作。

下方例子用固定的后台响应复现乱序。Returned 记录后台送达顺序，加载器随后检查取消令牌，只把仍有效的结果交给控件。

1. 在左侧输入 `p`，等 Requested 显示 `p`，再接着输入 `a`。此时两个请求分别对应 `p` 和 `pa`。
2. 例子先返回 `pa` 的 Pack orders 和 Packing slips，再返回 `p` 的 Pack archive。核对 Returned 为 `pa, p`，Applied 仍是 `pa`，候选中没有 Pack archive。
3. 用下键高亮候选，观察 Committed 还为空。按 Enter 后核对已选项与写入文本。重置后可以再试一次，按 Esc 关闭候选并保留当前输入。

![两个请求已逆序返回，候选列表仍使用 pa 的结果，尚未提交](./images/auto-complete-candidates.webp)

![按 Enter 确认后，输入文本与已提交项同步更新](./images/auto-complete-committed.webp)

在右侧搜索形态输入 `pa`，选择候选后再发起搜索，读出 Search。多行形态的候选是已排好两行的整段便签，确认后检查实际换行。此节关注异步结果和确认时机，已有数据的本地过滤见 [12.5 组合框与选择器](../selection/combo-box-and-select.md)，展开发起并复用的节点请求见 19.3。 [异步加载指南](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/docs/guides/control-infrastructure/async-loading.md) · [AutoComplete 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.cs)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="AutoComplete_Commit" height="470" source="true" />
