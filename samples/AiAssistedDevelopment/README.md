# AI 辅助开发示例

本目录复用第 2 章的发货核对单，新增「核对下一项」按钮。`AGENTS.md` 记录项目版本和回验要求，`tools/query_api.py` 使用同一份 AtomUI AgentDocs 知识包提供只读终端查询和 MCP `read_control`。

在本目录使用 .NET 10 SDK 构建运行。

```sh
dotnet build -c Release
dotnet run -c Release --no-build
```

初始显示 `0 / 3`。点击「核对下一项」可以逐项完成，手动取消也会更新进度。三项完成后，下一项按钮禁用。点击「重新核对」回到 `0 / 3`。

应用使用 AtomUI 6.4.0-preview.1 与 Avalonia 12.2.2。用 `uv` 与 Python 3.12 查询 6.3.3 的历史知识包，检验工具能否拒绝不匹配的请求。使用项目的 [ProgressBar 声明](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs)核实当前行为。下载地址固定到本例实际核对过的 AgentDocs 提交。

```sh
docs_dir=../artifacts/ai-assisted-development/agentdocs-6.3.3
index=https://raw.githubusercontent.com/AtomUI/AtomUI.AgentDocs/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3
mkdir -p "$docs_dir"
curl -fsSL "$index/manifest.json" -o "$docs_dir/manifest.json"
curl -fsSL "$index/bundle.json" -o "$docs_dir/bundle.json"
uv run tools/query_api.py --docs "$docs_dir" info ProgressBar IsProgressInfoVisible --version 6.3.3
```

MCP 客户端使用相同的 `query_api.py` 和文档目录，把 `info` 及其参数换为 `serve`，通过 stdio 调用 `read_control`。输入 `version`、`control` 和 `member`。本地版本为 `6.3.3` 时，请求 `6.4.0-preview.1` 会报告版本不匹配。
