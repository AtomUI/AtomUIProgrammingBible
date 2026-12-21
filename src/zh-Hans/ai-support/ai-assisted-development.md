---
title: AI 辅助开发
---

在[第 2 章的发货核对单](../get-started/first-application.md)里加入「核对下一项」，让用户按顺序完成收件信息、货品数量和运单核对。让助手提出修改前，先让它明确项目用的是哪个 AtomUI 版本，再核对实际要用的 `ProgressBar` 属性。最后运行应用，确认自动核对、手工勾选和重置共享同一份状态。

本章使用 `samples/AiAssistedDevelopment/`。应用采用 .NET 10、Avalonia `12.2.2` 和 AtomUI `6.4.0-preview.1`，本地资料查询使用 `uv` 与 Python 3.12。除特别标明外，命令均从示例目录执行。[完整示例工程](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/AiAssistedDevelopment)

![先核对 NuGet 版本和进度条属性，再编译应用并操作进度和重置](./images/agent-verification-flow.svg)

*从项目依赖到运行结果的核对流程。*

## 37.1 为助手选择 AtomUI 版本

先看项目文件与实际还原结果。项目文件写的是直接依赖，传递依赖列表显示实际解析的控件包和 Avalonia 版本。集中管理版本的项目还要看 `Directory.Packages.props`。把目标框架、控件包、取值包和解析版本一并交给助手。[本例项目文件](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/AiAssistedDevelopment/AiAssistedDevelopment.csproj)

```sh
dotnet list AiAssistedDevelopment.csproj package --include-transitive
```

本例的 `AtomUI.Desktop.Controls.Themes.AntDesign` 和传递依赖 `AtomUI.Desktop.Controls` 均为 `6.4.0-preview.1`。查[产品清单](https://raw.githubusercontent.com/AtomUI/AtomUI.AgentDocs/release/1.0/AtomUI/manifest.json)时，本轮能取得的知识包只有 6.3.3。应用代码以[预览版标签](https://github.com/AtomUI/AtomUI/tree/v6.4.0-preview.1)及编译结果为准。

缺少精确版本的 AgentDocs 时，先看产品清单，在同一 `major.minor` 中选择不高于目标的最高正式版。让助手在结果里分别写出请求版本、参考版本，并到目标包或对应发行标签核对将要用到的成员。若该系列也缺少资料，就从目标版本源码入手。[版本选择约定](https://github.com/AtomUI/AtomUI.AgentDocs/blob/50e29147a4bde295d874e65ebe3209e138ce27c1/README.zh-CN.md) · [AtomUI 版本清单](https://github.com/AtomUI/AtomUI.AgentDocs/blob/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/manifest.json)

## 37.2 使用 AgentDocs 与项目规则

下面用 6.3.3 练习历史查询。打开它的 `llms.txt`，从控件索引进入 `ProgressBar` 页面。`llms.txt` 用来找入口，控件页给出包 ID、C# 和 AXAML 命名空间、成员及其声明类型。程序也可以用版本清单验证 `bundle.json` 的散列，再读取同一份结构化资料。[6.3.3 文档索引](https://raw.githubusercontent.com/AtomUI/AtomUI.AgentDocs/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3/llms.txt) · [ProgressBar 控件页](https://github.com/AtomUI/AtomUI.AgentDocs/blob/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3/controls/progress-bar/index-en.md)

本例核对 `IsProgressInfoVisible`。控件页将它列为来自 `AbstractProgressBar` 的继承成员。回到项目实际使用的 `v6.4.0-preview.1` 属性注册处，可以查到类型为 `bool`、注册默认值为 `true`。窗口已经有一行「已核对 n / 3 项」，因此在 AXAML 中将该属性设为 `False`，进度条使用同一计数绘制比例。[预览版属性声明](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs#L78-L82) · [完整窗口 AXAML](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/AiAssistedDevelopment/MainWindow.axaml)

```xml
<atom:ProgressBar x:Name="ChecklistProgress" IsProgressInfoVisible="False"
                  AutomationProperties.Name="发货核对进度" />
```

示例的 `AGENTS.md` 区分项目版本与历史知识包，并要求保留手动勾选、核对下一项和重置入口。交给助手的任务可以写成下面这样，方便对照源码和运行结果检查每个改动。[完整项目规则](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/AiAssistedDevelopment/AGENTS.md)

```text
先核对本项目实际还原的 AtomUI 版本，并查同版 ProgressBar。
新增「核对下一项」按钮，每次勾选第一条未核对项目。
复用当前的进度更新方法，保留手工取消和重置。
列出查过的成员及来源，编译后验证初始、全部完成和重置状态。
```

## 37.3 查找并使用 AtomUI Skills

从 AtomUI.Skills 的 `release/1.0` 目录找与任务相符的技能，再打开技能正文核对适用范围。例如 `upgrade-atomui-package-references` 用于下游项目的 AtomUI 包升级和 API 迁移。要为已有项目选择和验证升级路线时，可以加载这个技能；本例只增加核对操作，直接使用项目规则和同版控件资料。[技能目录](https://github.com/AtomUI/AtomUI.Skills/blob/73299970b7daffa591033848bec4cbcdd11f7140/catalog.json) · [升级技能正文](https://github.com/AtomUI/AtomUI.Skills/blob/73299970b7daffa591033848bec4cbcdd11f7140/skills/Development/upgrade-atomui-package-references/SKILL.md)

在 Codex 项目作用域中验证发现时，可把已核对的技能放入项目根的 `.agents/skills/upgrade-atomui-package-references/SKILL.md`，然后用 `/skills` 检查名称和描述。本章用 Codex CLI `0.167.0` 的技能列表在临时项目验证该文件以 `repo` 作用域启用。实际使用时以所用客户端的项目级安装入口为准。[Codex 技能加载与作用域](https://learn.chatgpt.com/docs/build-skills)

## 37.4 通过 CLI 和 MCP 查询控件

AtomUI.Cli 源码版的 `info ProgressBar` 可以返回控件摘要。本轮核对时，NuGet 源中没有可安装的 `AtomUI.Cli` 包；开发版 `mcp` 命令打印工具目录。因此下面的可复现步骤使用随章提供的只读查询程序，通过终端和真正的 stdio MCP 会话读取同一份公开 AgentDocs 知识包。[本例完整查询工具](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/AiAssistedDevelopment/tools/query_api.py)

准备 `uv` 和 Python 3.12。为了检验工具是否会把旧声明误当成当前 API，先下载固定提交下的 6.3.3 版本清单与知识包，再查询 `ProgressBar.IsProgressInfoVisible`。程序先核对请求版本，再用清单里的 SHA-256 验证知识包。

```sh
docs_dir=../artifacts/ai-assisted-development/agentdocs-6.3.3
index=https://raw.githubusercontent.com/AtomUI/AtomUI.AgentDocs/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3
mkdir -p "$docs_dir"
curl -fsSL "$index/manifest.json" -o "$docs_dir/manifest.json"
curl -fsSL "$index/bundle.json" -o "$docs_dir/bundle.json"
uv run tools/query_api.py --docs "$docs_dir" \
  info ProgressBar IsProgressInfoVisible --version 6.3.3
```

使用本书离线包时，历史清单与知识包已放入上面的 `docs_dir`。在 `samples/AiAssistedDevelopment` 中可直接执行下列只读查询，跳过下载步骤。启动 MCP 服务还需安装下文的 Python SDK。

```sh
python3 tools/query_api.py --docs ../artifacts/ai-assisted-development/agentdocs-6.3.3 \
  info ProgressBar IsProgressInfoVisible --version 6.3.3
```

结果应包含版本 `6.3.3`、包 `AtomUI.Desktop.Controls`、属性类型 `bool` 和 `read-write` 访问权限。使用已下载的知识包请求 `--version 6.4.0-preview.1` 时，CLI 返回非零退出码，并报告请求版本 `6.4.0-preview.1` 和资料版本 `6.3.3`。检查项目解析版本及 `--docs` 的目录，再重试。

MCP 客户端以 `serve` 启动同一程序。以下是 Codex 的 stdio 配置示例。将参数中的路径替换为本机的绝对路径。若客户端的 `PATH` 中找不到 `uv`，将 `command` 指向它的实际可执行文件。[Codex MCP 配置](https://learn.chatgpt.com/docs/extend/mcp?surface=cli) · [MCP Python SDK 1.26.0](https://pypi.org/project/mcp/1.26.0/)

```toml
[mcp_servers.atomui_manual]
command = "uv"
args = ["run", "/absolute/samples/AiAssistedDevelopment/tools/query_api.py",
        "--docs", "/absolute/samples/artifacts/ai-assisted-development/agentdocs-6.3.3",
        "serve"]
```

连接后在工具列表中查找 `read_control`，传入以下参数。成功时返回与 CLI 相同的成员信息，版本不匹配时返回工具错误。该工具只读知识包，界面操作在下一节完成。

```json
{
  "version": "6.3.3",
  "control": "ProgressBar",
  "member": "IsProgressInfoVisible"
}
```

## 37.5 编译运行与界面回验

「核对下一项」查找第一条未勾选记录并更新复选框。`IsCheckedChanged` 仍负责更新进度、文字和按钮状态，所以用鼠标手工取消后，下一次点击可以重新补上该项。[完整窗口代码](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/samples/AiAssistedDevelopment/MainWindow.axaml.cs)

```csharp
var next = Array.Find(_checks, check => check.IsChecked != true);
if (next is not null)
{
    next.IsChecked = true;
}
```

在示例目录编译并启动原生窗口。本例在 macOS arm64 验证。若后续需要让助手检查运行中的视觉树，可按 Avalonia 的说明接入 DevTools MCP，确认客户端、运行宿主和有效的 Avalonia Plus 许可。[Avalonia DevTools MCP](https://docs.avaloniaui.net/tools/developer-tools/mcp)

```sh
dotnet build -c Release
dotnet run -c Release --no-build
```

| 操作 | 预期结果 |
| --- | --- |
| 启动并点击两次「核对下一项」 | 从 `0 / 3` 到 `1 / 3`，再到 `2 / 3`，前两项按顺序勾选。 |
| 手动取消第一项，再点击「核对下一项」 | 先回到 `1 / 3`，再重新勾选第一项并回到 `2 / 3`。 |
| 核对最后一项 | `3 / 3`，进度条填满，「核对下一项」禁用。 |
| 点击「重新核对」 | 三项清空，进度回到 `0 / 3`，重置按钮禁用。 |

![第 2 章的发货核对单在已核对两项时显示进度 2 / 3](../get-started/images/first-app-progress.webp)

*第 2 章的基线画面。本章新增「核对下一项」，并保留相同的核对项和进度含义。*
