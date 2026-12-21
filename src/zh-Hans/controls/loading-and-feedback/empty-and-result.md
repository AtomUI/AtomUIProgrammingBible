---
title: 空状态与结果
---

## 21.3 空状态与结果

查询成功却没有匹配记录时显示 `Empty`，保留清空条件的入口。导出失败时改用 `Result` 展示原因和重试操作。单独试一次没有插图、没有操作按钮的状态，检查剩余文字仍能说明下一步。

只显示提示文字时将 `Empty.PresetImage` 设为 `null`，也不要再设置自定义图片来源。可用 `EmptyImageStyle` 定制插图。`Result` 没有额外操作时会收起操作区，需要预留空白时检查 `ExtraMargin`。

### 显示无匹配项

把空状态放在原列表内容区。用 `Description` 说明当前是查不到归档订单，在 `Footer` 放上清除条件的按钮。初次使用时没有任何数据，可以用同样的结构提供创建入口。

```xml
<atom:Empty PresetImage="Simple" Description="No archived orders match this filter.">
    <atom:Empty.Footer>
        <atom:Button Content="Clear filter" Click="ClearFilter" />
    </atom:Empty.Footer>
</atom:Empty>
```

![归档查询没有匹配订单，列表区域显示空状态及清除过滤条件的入口](./images/query-empty-state.webp)

### 告知处理结果

用 `Status` 选择结果类型，用 `Header` 和 `SubHeader` 说明操作结果。将重试和返回按钮放入 `Extra`。导出成功后更新结果和说明，隐藏重试按钮。

```xml
<atom:Result Status="Error" Header="Manifest export failed"
             SubHeader="The dispatch file is still available to retry.">
    <atom:Result.Extra>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <atom:Button Content="Retry export" ButtonType="Primary" Click="RetryExport" />
            <atom:Button Content="Back to orders" Click="ClearFilter" />
        </StackPanel>
    </atom:Result.Extra>
</atom:Result>
```

![导出失败结果保留重试与返回订单的操作入口](./images/operation-result.webp)

### 在线操作

1. 点击 **Find archived orders**，观察无匹配项。点击 **Clear filter** 恢复 `ORD-1001`。
2. 点击 **Export manifest**，观察失败说明和 **Retry export**。
3. 点击 **Retry export**，核对结果变为 **Manifest exported**，然后返回订单。此处用固定成败结果模拟导出过程。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="EmptyAndResult_States" height="478" source="true" />
