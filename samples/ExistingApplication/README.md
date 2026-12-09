# 第 3 章 · 接入已有项目

两份项目显示同一张「发货核对单」，使用同一份 Fluent 主题资源、视图模型和 `ORD-1001` 样本。`Before` 是接入前的纯 Avalonia 应用。`Integrated` 使用 AtomUI Window、保存按钮和 DataGrid，并保留 Fluent 的备注输入和清空按钮。

在本目录用 .NET 10 SDK 分别运行两个项目。

```sh
dotnet run --project Before -c Release
dotnet run --project Integrated -c Release
```

两版均可先点「清空备注」，核对「保存备注」禁用。输入「包装完整，等待揽收」，聚焦「保存备注」并按一次空格，预期出现「已保存 1 次 · 包装完整，等待揽收」。再次清空时，已保存的结果继续显示。接入版用表格显示收件信息、货品数量和运单三条明细。示例的备注状态保存在进程内。
