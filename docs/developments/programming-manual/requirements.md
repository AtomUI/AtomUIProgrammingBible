# AtomUI 编程手册需求覆盖

本表登记首版成稿、技术验证与交接的可验收要求。任务卡中的需求编号指回本表，具体章节、小节和逐版详情由对应任务卡维护。

## 来源

| 来源 | 核对版本与用途 |
| --- | --- |
| [本仓库编写与交付规范](../../manual-guidelines.md) | SHA-256 `4098fcee201a7b1ac9f192b3d3456b45da10a89c6fa065bffc2bde4a16885e64`。用于写作、资源、验收和站点交付。 |
| AtomUI 本手册内容方案与独立目录 | `docs/developments/specs/2026-12-07-atomui-programming-manual.md` 和同目录 `2026-12-07-programming-manual-table-of-contents.md`，目录已定稿。以两者的篇章和小节逐项对照，加上五个附录和升级资料。 |
| AtomUI 网站技术实施方案 | `docs/developments/specs/2026-12-07-atomui-manual-website-implementation.md`。用于 DocsKit、Showcase、教学图和候选联验。 |
| AtomUI 升级页面规划及发行资料 | `docs/developments/plans/2026-12-07-programming-manual-upgrade-pages.md`。以已定位的 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 下 `CHANGELOG.zh-CN.md`、版本指南和正式标签交叉核对。 |
| AtomUI 生态通用规范与本地首验 | `docs/developments/specs/2026-12-08-product-manual-content-standard.md`、`2026-12-08-product-manual-delivery-standard.md`、`2026-12-08-product-manual-acceptance-cases.md`。本地首验据实复用。 |
| 用户的旧稿处置与执行约束 | 旧手册内容全量退出新版。正文、代码片段与图重新制作，旧发布路径按新稿接入范围重写、迁移或移除。分支与工作目录按现有授权执行。 |
| 用户的目录修订 | 变更日志前移，「AI 支持」作为一级专题紧接「项目入门」。按 AgentDocs、Skills、CLI、AI Controls 的实际可用能力编写。行业依据见 [UI 框架 AI 文档调研](ai-documentation-research.md)。 |

## 覆盖矩阵

| 编号 | 依据与适用范围 | 可判定结果 | 验收归属 |
| --- | --- | --- | --- |
| R01 | 本仓规范的产品范围与版本依据 | 写作者能取得本轮包与依赖，稿件基线能追溯发行源码。区分手册、NuGet、API 和案例身份。 | [BASE-01](tasks/BASE-01.md)。附录 E 写读者入口。 |
| R02 | 六篇定稿、目录修订与旧稿处置决定 | 六篇和 AI 专题合计 38 章、182 节，按[全书目录](table-of-contents.md)落位。首页前两项直达项目介绍与变更日志。变更日志在正文之前，AI 专题紧接「项目入门」，并可从「控件参考」直达会话界面。旧正文、代码和插图全量替换或移除。 | [BOOK-01](tasks/BOOK-01.md) 验导航和清理，[BASE-02](tasks/BASE-02.md) 供旧稿台账。 |
| R03 | 内容方案的控件覆盖与包边界 | 每个适用公开类型有主讲节，使用旧名也能检索。包装类、宿主和配套取值不混淆。 | [BASE-03](tasks/BASE-03.md) 验能力映射，[APP-B](tasks/APP-B.md) 验读者检索。 |
| R04 | 正文目录和本仓规范的文种 | 182 节各有作者、读者任务、内容位置和章级签收标准。代码给出文件落点，行为注明成立条件和结果。 | [正文任务索引](plan.md#正文任务)，各章签收自己的节。 |
| R05 | 内容方案的五份样稿和全书读者路径 | 代码可据稿还原、编译并完成相应代表操作。不同验证级别据实登记。 | 各章验本章示例，[SAMPLE-01](tasks/SAMPLE-01.md) 验独立试读。 |
| R06 | 教学图规范与已定稿样稿 | 以[控件参考覆盖表](control-media-coverage.md)逐节核对 90 节的图和关键状态。其他篇按[教学图清单](media-plan.md#教学图清单)核对。截图来自声明宿主，脚本到达目标态。示意图与公开契约一致，WebP 和相对引用可读，临时材料清理完毕。 | 该图所属章节验收。[BOOK-02](tasks/BOOK-02.md) 验最终图文组合。 |
| R07 | Showcase 方案及逐控件演示 | [逐控件清单](control-demo-plan.md)登记基础演示、进阶场景、唯一主入口和原生桌面分界。对在线候选按 key 记录实际版本、预览、公开源码、操作、重置及离页。正文可本地复现。 | 控件作者验基础与进阶，平台卡验原生场景，[DEMO-01](tasks/DEMO-01.md) 按 key 签收在线结果。 |
| R08 | 定稿五个附录 | 包与注册、控件索引、宿主、诊断、术语版本各有可检索入口与真实链接。 | [APP-A](tasks/APP-A.md) 至 [APP-E](tasks/APP-E.md) 各验一项。 |
| R09 | 变更日志与升级规划 | 五个固定页、34 个已知版本详情、早期资料边界，可通过版本与控件查升级。首条示范覆盖四个目标节点，附实际升级和回退条件。 | [升级任务索引](plan.md#附录与变更日志任务)。逐版本页由对应 REL 卡签收，LOG-05 验路线。 |
| R10 | DocsKit 布局与清理要求 | 语言、导航、标题、图与深链一致。被删文稿的导航、链接、图片和仍有价值的入口已处理。 | [BOOK-01](tasks/BOOK-01.md) 验目录、相对引用与清理。站点实际读回在下游验证。 |
| R11 | 第 6、23、35 章及附录 C 的原生宿主 | Windows、Linux、macOS 各自为实际涉及的窗口、输入与发布物行为提供证据。每项缺口定位到声明的宿主结论。 | [PLAT-WIN](tasks/PLAT-WIN.md)、[PLAT-LINUX](tasks/PLAT-LINUX.md)、[PLAT-MAC](tasks/PLAT-MAC.md) 分别签收，[APP-C](tasks/APP-C.md) 写平台矩阵。 |
| R12 | 成稿与校对 | 试读者在确切版本上走完代表路径，内容、示例、图和交付范围一致。分发范围和已知缺口明确。 | [BOOK-02](tasks/BOOK-02.md)。 |
| R13 | DocsKit 候选、上线读回与恢复 | 交接提供同一不可变书稿身份，候选与正式版读回、发布授权及可恢复目标可核对。 | [BOOK-03](tasks/BOOK-03.md) 验交接完整性。真实站点结果交发布维护者验收。 |
| R14 | AI 辅助开发 | 能从项目依赖识别目标版本，核对一项真实 API，实测正文所写文档、技能或 CLI／MCP 入口，再编译、运行并回验。 | [CH-37](tasks/CH-37.md)。 |
| R15 | AI 会话界面 | 本地实例可复现发送、流式回复、停止、失败重试和会话切换。AI Controls 的接入能力逐项有版本和实际制品依据。 | [CH-38](tasks/CH-38.md)。 |
