# 手册示例

桌面教程使用 AtomUI `6.4.0-preview.1`、Avalonia `12.2.2` 与 `net10.0`。第 36 章保留旧版 `Before` 供转换对照，第 37 章使用历史知识包验证查询版本。控件库与生成器使用同一预览版本，字体包单独定版。

每个一级示例目录包含完整源码、项目文件和运行说明。需要一起构建或用于接入前后对照的工程保存在同一个示例目录。

| 示例 | 用途 |
| --- | --- |
| [AtomUIQuickStart](AtomUIQuickStart/README.md) | 第 2 章，逐项核对发货信息、取消勾选并重置进度。 |
| [MigrationFrom5](MigrationFrom5/README.md) | 安装验证与第 36.1 节，对照 5.1.4 和 6.4.0-preview.1 的包引用和启动入口。 |
| [ExistingApplication](ExistingApplication/README.md) | 第 3 章，在已有 Avalonia 发货核对单中接入 AtomUI。 |
| [AiAssistedDevelopment](AiAssistedDevelopment/README.md) | 第 37 章，核对已还原版本和 AgentDocs，并经 CLI、MCP 与桌面操作验证进度窗口。 |
| [ConversationUI](ConversationUI/README.md) | 第 38 章，以本地样本验证会话界面、流式滚动、取消和重试。 |
| [FrameworkPrinciples](FrameworkPrinciples/README.md) | 第 4–7 章，从同一窗口验证启动、绑定、滚动、手势和抽屉宿主。 |
| [LayoutSidebar](LayoutSidebar/README.md) | 第 8.7 节，在桌面窗口对照侧栏的留位和覆盖模式。 |
| [OtpEntryWorkbench](OtpEntryWorkbench/README.md) | 第 11.5 节，在桌面示例中演练分格输入、粘贴过滤和完成通知。 |
| [DraftSaveWorkbench](DraftSaveWorkbench/README.md) | 第 33 章，编写并验证草稿保存栏控件包。 |
| [DesignLanguageAndResources](DesignLanguageAndResources/README.md) | 第 34、35 章，制作设计语言及资源包，并发布消费应用。 |
| [MigrationAndCompatibility](MigrationAndCompatibility/README.md) | 第 36 章，验证两个发行版本之间的草稿迁移、保存与回退。 |

这些工程共用本目录的 `global.json` 和 `NuGet.Config`。本地样例包及发布物放在 `artifacts/`，NuGet 缓存放在 `.packages/`。
