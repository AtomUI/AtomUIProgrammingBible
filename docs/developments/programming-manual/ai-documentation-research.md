# UI 框架 AI 文档调研

2026-12-09 核对官方开发文档。下文记录导航位置、内容组织及其在 AtomUI 手册中的落点。数字 37.x 和 38.x 是写作任务的小节标识。

## 官方导航位置

| 文档 | AI 入口放在哪里 |
| --- | --- |
| Flutter | 文档全站主导航有独立的「AI」入口，与「Get started」「User interface」等并列。AI 首页同时链接辅助开发、聊天工具包和 GenUI。 [Flutter & AI](https://docs.flutter.dev/ai) |
| Angular | 文档侧栏将「Build with AI」单列在「In-depth Guides」之后、「Developer Tools」之前，包含应用集成入门、IDE 规则、Skills 与 CLI MCP。 [Angular Build with AI](https://angular.dev/ai) |
| Material UI | 把 MCP 和 `llms.txt` 放在「Getting started」下，紧接「Usage」，位于示例项目之前。 [Material UI 入门侧栏](https://mui.com/material-ui/getting-started/mcp/) |
| shadcn/ui | 「AI Elements」在文档 Sections 中紧接「Components」。Skills 和 `llms.txt` 列在「Get Started」，MCP Server 在 Registry 下。 [shadcn/ui 文档侧栏](https://ui.shadcn.com/docs/ai-elements) |
| Avalonia 与 Qt Creator | Avalonia 将「AI Tools」列在工具文档中，和 Dev Tools、Hot reload 等并列。Qt Creator 首页从「Use tools and extensions」进入「Using AI」。 [Avalonia Tools 导航](https://docs.avaloniaui.net/tools/ai-tools/) · [Qt Creator 文档首页](https://doc.qt.io/qtcreator/) |

AtomUI 采用 Flutter 的一级入口，将「AI 支持」排在「项目入门」之后。读者完成第一个应用便可进入「AI 辅助开发」。参考 shadcn/ui 把会话界面放在控件导航附近的做法，「控件参考」直达同一篇「开发 AI 会话界面」。

## 内容组织

| 框架或组件库 | 官方文档怎么做 | AtomUI 手册对应内容 |
| --- | --- | --- |
| Avalonia | AI Tools 总览按任务分开介绍 Build、DevTools、Charts 和 Parcel。Build MCP 面向文档与开发规则，DevTools MCP 面向运行中应用和 AXAML 预览器，后者写明许可、安装条件及用视觉树确认连接的方法。 [AI Tools](https://docs.avaloniaui.net/tools/ai-tools/) · [DevTools MCP](https://docs.avaloniaui.net/tools/developer-tools/mcp) | 37.4 说明 AtomUI 自己的知识查询，37.5 说明如何从编译走到界面检查。使用 Avalonia DevTools 时列在宿主工具下，并注明适用条件。 |
| Flutter 与 Angular | Flutter 区分项目规则、按需 Skills、官方文档查询 MCP 和本机 SDK MCP。Angular 将提示词、项目规则、Skills 和 CLI MCP 放进 Build with AI 栏目，CLI 页给出客户端配置和实际编译、测试等工具。 [Flutter AI 工具](https://docs.flutter.dev/ai/tools) · [Flutter 接入](https://docs.flutter.dev/ai/get-started) · [Angular CLI MCP](https://angular.dev/ai/mcp) | 37.1–37.4 依次说明版本、规则、可用技能、CLI 与 MCP。每种入口配一个能核对结果的最小任务。 |
| Material UI 与 shadcn/ui | Material UI 把 MCP 和 `llms.txt` 放进入门目录，给助手官方 API 和示例。shadcn/ui 将 Skills、项目配置和组件 Registry 连起来，MCP 可以查找并安装所选目录的组件。 [Material UI MCP](https://mui.com/material-ui/getting-started/mcp/) · [Material UI 文档索引](https://mui.com/material-ui/llms.txt) · [shadcn Skills](https://ui.shadcn.com/docs/skills) · [shadcn MCP](https://ui.shadcn.com/docs/mcp) | 37.2、37.4 用同一版本的 DataGrid 或 Button 示例核对包、成员和源码引用。AtomUI CLI 与 MCP 的使用说明按实际验证过的入口写。 |
| .NET MAUI | 实验性的 DevFlow MCP 文档给出从检查视觉树、定位按钮、点击到截图和断言的闭环。 [MAUI DevFlow MCP](https://learn.microsoft.com/dotnet/maui/developer-tools/devflow/mcp-server) | 37.5 复用手册入门应用，用真实运行和预期状态回验修改。界面调试工具按各自实际能力注明归属。 |
| Ant Design X、shadcn/ui 与 Vercel AI SDK | Ant Design X 分开呈现会话控件与 X SDK 数据流。shadcn 的 AI Elements 用可组合模式讲聊天、消息、来源和工具状态。Vercel Chatbot 教程把流式状态、错误、停止和重新生成放进同一个可运行例子。 [Ant Design X 控件](https://x.ant.design/components/overview/) · [X SDK](https://x.ant.design/x-sdks/introduce/) · [AI Elements](https://ui.shadcn.com/docs/ai-elements) · [Vercel 会话教程](https://ai-sdk.dev/docs/ai-sdk-ui/chatbot) | 「开发 AI 会话界面」从一个会话窗口开始，用同一数据源贯穿输入、流式回复、停止、失败重试和会话切换。消息、附件与引用在相应控件或应用处理处讲解。 |
| Flutter GenUI | 官方概念页把实验性的生成式 UI 单列，以组件目录和字段结构约束模型输出，再用已登记的 Flutter 控件渲染。 [Flutter GenUI 概念](https://docs.flutter.dev/ai/genui/components) | 作为产品和文档结构对标。「开发 AI 会话界面」聚焦已能实现并验证的桌面会话界面。 |

## AtomUI 取证依据

- AgentDocs 的 `README.zh-CN.md` 给出了按产品和版本读取 `llms.txt` 及知识包的契约。AtomUI 的 `agent-docs.json` 登记了框架产品和项目。落稿时逐项验证读者实际能访问的版本索引和 API 事实。
- AtomUI.Skills 的 `catalog.json` 用于核对可用技能。AtomUI.Cli 的 `README.zh-CN.md`、`docs/commands/mcp/overview.md` 和对应源码用于核对开发中的命令与 MCP 契约。安装、接入与查询步骤按写作时可取得并实测的版本撰写。
- AtomUI.AI.Controls 的 `README.nuget.md`、控件状态文档和源码用于区分注册工程基础、已实现能力和设计条目。首个会话示例用确定性数据覆盖关键状态，按目标制品支持的控件完成。
