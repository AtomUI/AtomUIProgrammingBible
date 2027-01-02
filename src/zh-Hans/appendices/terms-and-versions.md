---
title: 附录 E　术语与版本
---

本手册维护线为 `release/6.0`，覆盖 AtomUI 6.x，简体中文目录为 `zh-Hans`。维护线名不等于 NuGet 包版本。排查兼容性时，先定位本地还原的包，再选择对应的[升级路线](../changelog/upgrade-path.md)。

## 版本配对

| 场景 | AtomUI | Avalonia | 说明 |
| --- | --- | --- | --- |
| 手册在线示例 | 6.4.2 | 12.2.2 | 使用 `net11.0-browser`。拉丁文字使用 Alibaba Sans 6.3.2，中文优先使用系统字形，缺字时按需加载子集。 |
| 教程与桌面工程 | 6.4.0-preview.1 | 12.2.2 | 桌面示例使用 `net10.0`，字体包独立发布。 |
| 6.4 正式版 | [6.4.1](../changelog/releases/6-4-1.md)、[6.4.0](../changelog/releases/6-4-0.md) | 12.2.2 | 运行时支持 .NET 8、10、11。桌面教程仍以预览版为基准，升级时请按实际起点核对迁移步骤。 |
| 6.3 系列、旧导航迁移 | 6.3.5、6.3.4 | 12.2.1 | `SideNav` 与 `TopNav` 取代旧导航模式。 |
| 第 37 章的历史知识包 | 6.3.3 | 12.2.1 | 仅用于演练 CLI 和 MCP 的版本检查，示例应用仍用预览版。 |
| 字体注册与 Flex 迁移 | 6.3.1–6.3.2 | 12.2.0 | 跨版本时同时核对附加属性与字体包。 |
| 迁移起点与引入设计语言的版本 | 6.2.15、6.3.0 | 12.1.6 | 旧草稿先另存，再转换明暗和密度。 |

完整逐版配对见[发布记录](../changelog/release-notes.md)。`AtomUI.Desktop.Controls` 在 6.2.2 和 6.2.3 只提供 `net10.0`。6.2.4 恢复 `net8.0` 资产，6.2.14 起另有 `net11.0` 资产。构建工具执行所需的 SDK 与应用的目标框架分别核对。

## 阅读代码时的术语

| 术语 | 如何理解 | 对照 |
| --- | --- | --- |
| TFM 与 RID | TFM 表示编译目标框架，RID 说明发布物面向的运行系统和架构。 | [35.1 桌面发布](../extensions-and-deployment/deployment-and-trimming.md) |
| 顶层与宿主 | `TopLevel` 提供显示和输入边界。窗口和单视图可能采用不同的弹层宿主。 | [7.3 弹层宿主](../fundamentals/control-tree-and-hosts.md) |
| 逻辑树与可视树 | 资源和数据上下文的继承路径，与实际绘制、命中路径可能不同。 | [7.1 资源查找](../fundamentals/control-tree-and-hosts.md) |
| 设计语言与取值包 | 设计语言定义视觉规则，取值包把这些规则应用到具体控件。 | [24.1 包的组成](../theming-and-localization/design-languages.md) |
| 令牌与种子 | 种子是品牌配置等输入，控件使用由规则计算出的有效令牌。 | [25.1 令牌层级](../theming-and-localization/tokens-and-scoped-theming.md) |
| Semantic PART | 控件为局部样式提供的公开部件契约。模板内部的名称不自动成为公开契约。 | [26.2 部件契约](../theming-and-localization/semantic-parts-and-templates.md) |
| 业务键与显示位置 | 键标识业务记录。页码、行号和容器随筛选、排序、回收改变。 | [19.2 内容列表](../controls/lists-and-trees/list-view.md) |
| Catalog | 本地化语境指语言资源目录。在线示例的 `catalog.json` 用于定位工程、预览和公开代码。 | [29.1 语言包与回退](../theming-and-localization/localization.md) |
| 裁剪与 NativeAOT | 裁剪移除静态分析判断不需要的内容，NativeAOT 在发布时编译成本机代码。 | [35.2 NativeAOT](../extensions-and-deployment/deployment-and-trimming.md) |
| AgentDocs | 与具体产品版本配套的 API 检索资料。核对属性时还要确认声明类型。 | [37.2 使用 AgentDocs 与项目规则](../ai-support/ai-assisted-development.md) |

## 对照源码与旧手册

- [预览版发行源码](https://github.com/AtomUI/AtomUI/tree/30eb16d1bfcbda37ad285b98356d87fb1c86ced3)与本轮维护线快照相同，对应 `v6.4.0-preview.1`。文中的旧版截图用于辨认操作和数据，外观以当前主题和宿主为准。旧平台实测在[附录 C](./platforms-and-hosts.md)注明版本。
- [手册维护线](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0)保存 6.x 的滚动修订。本轮修改前的手册提交为 `88ec09463c7ac28bea33ffe870bf4bfcb915261a`。示例库同用 `release/6.0`，嵌入标记中的 `version` 指它的源码分支。
- [5.x 手册](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/5.0/src/zh_CN/index.md)与[5.1.4 框架记录](https://github.com/AtomUI/AtomUI/blob/v5.1.4/CHANGELOG.md)用于查旧写法。从 5.1.4 升到本书预览版可运行[迁移对照](../extensions-and-deployment/migration-and-compatibility.md#从-5x-迁移)。核对早期变化时，从[6.0.0 的接入说明](../changelog/releases/6-0-0.md)开始。
