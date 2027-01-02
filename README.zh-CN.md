<p align="center"><a href="README.md">English</a> · <strong>简体中文</strong></p>

<p align="center">
  <a href="src/zh-Hans/Index.md"><img src="src/zh-Hans/images/atomui-oss-cover.webp" width="720" alt="AtomUI OSS · Avalonia" /></a>
</p>

<h1 align="center">AtomUI 编程手册</h1>

<p align="center">使用 AtomUI 和 Avalonia 开发 Windows、macOS 和 Linux 桌面应用。</p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUI"><img src="https://img.shields.io/badge/AtomUI-6.x-cc1730?style=flat-square" alt="AtomUI 6.x" /></a>
  <a href="https://github.com/AvaloniaUI/Avalonia"><img src="https://img.shields.io/badge/Avalonia-12.x-6D56CF?style=flat-square" alt="Avalonia 12.x" /></a>
  <a href="src/zh-Hans/Index.md"><img src="https://img.shields.io/badge/Docs-zh--Hans-1677ff?style=flat-square" alt="简体中文" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-GPL--3.0-27845d?style=flat-square" alt="GPL-3.0" /></a>
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/graphs/contributors"><img src="https://img.shields.io/github/contributors/AtomUI/AtomUIProgrammingBible?style=flat-square" alt="贡献者" /></a>
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible"><img src="https://img.shields.io/github/stars/AtomUI/AtomUIProgrammingBible?style=flat-square" alt="GitHub 星标" /></a>
</p>

<p align="center">
  <a href="src/zh-Hans/Index.md">阅读手册</a> ·
  <a href="src/zh-Hans/get-started/installation.md">安装</a> ·
  <a href="src/zh-Hans/appendices/control-index.md">控件索引</a> ·
  <a href="samples/README.md">示例</a> ·
  <a href="src/zh-Hans/changelog/upgrade-path.md">升级</a>
</p>

## 从哪里开始

| 开发任务 | 推荐阅读 |
| --- | --- |
| 创建第一个应用 | [安装 Avalonia 和 AtomUI](src/zh-Hans/get-started/installation.md) → [制作发货核对单](src/zh-Hans/get-started/first-application.md) |
| 为已有应用接入 AtomUI | [对照接入前后的工程](samples/ExistingApplication/README.md) → [配置项目与复用命令](src/zh-Hans/get-started/existing-application.md) |
| 按名称查找控件 | [控件索引](src/zh-Hans/appendices/control-index.md) → [包与注册](src/zh-Hans/appendices/packages-and-registration.md) |
| 定制应用外观 | [设计语言](src/zh-Hans/theming-and-localization/design-languages.md) → [局部主题](src/zh-Hans/theming-and-localization/tokens-and-scoped-theming.md) → [控件模板](src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md) |
| 使用 AI 开发 | [核对编程助手生成的代码](src/zh-Hans/ai-support/ai-assisted-development.md)，或[开发会话界面](src/zh-Hans/ai-support/conversation-ui.md) |

### 运行一个桌面示例

安装 [.NET SDK 10.0.403](https://dotnet.microsoft.com/download/dotnet/10.0) 或符合 [global.json](samples/global.json) 要求的更高修补版本。在本仓库根目录运行侧栏示例。

```sh
cd samples/LayoutSidebar
dotnet run -c Release
```

点击 **显示／关闭侧栏**。在 `Inline` 模式下，订单列表为侧栏让出 176 DIP。保持侧栏打开，点击 **切换覆盖／留位**。切到 `Overlay` 后，列表恢复完整宽度，侧栏覆盖在左侧。参见 [8.7 侧栏](src/zh-Hans/controls/layout-containers/split-view.md)。

## 跟着一笔订单做完整练习

第 30–32 章围绕同一笔订单展开。先[筛选和分页查询](src/zh-Hans/order-workbench/order-query.md)，再[打开抽屉编辑草稿](src/zh-Hans/order-workbench/order-editing.md)，最后[处理保存失败与重试](src/zh-Hans/order-workbench/async-operations-and-feedback.md)。第一次编辑时可以先点取消，看看列表里的订单名称是否保持原值。

[![订单工作台在右侧抽屉中编辑 ORD-1001，左侧保留订单列表和查询条件](src/zh-Hans/get-started/images/workbench-overview.webp)](src/zh-Hans/order-workbench/order-editing.md)

<details>
<summary><strong>示例预览</strong> · 点击截图进入对应章节</summary>

<table>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md">定制按钮文字<br /><img src="src/zh-Hans/theming-and-localization/images/button-content-part.webp" alt="对两个相邻的按钮，仅定制第一个按钮的文字样式" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/forms/validation.md">表单校验<br /><img src="src/zh-Hans/controls/forms/images/form-validation-error.webp" alt="名称为空时，输入框获得焦点并显示必填错误" /></a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/data-grid/row-editing.md">表格行编辑<br /><img src="src/zh-Hans/controls/data-grid/images/datagrid-row-edit.webp" alt="订单表格首行进入编辑状态，显示保存与取消操作" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/lists-and-trees/tree-view.md">按需加载树节点<br /><img src="src/zh-Hans/controls/lists-and-trees/images/tree-expanded-selection.webp" alt="子节点加载后选中 East dock" /></a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/theming-and-localization/design-languages.md">切换设计语言<br /><img src="src/zh-Hans/theming-and-localization/images/save-ant-design-light.webp" alt="同一份草稿可切换 Ant Design、Shadcn 和 PrimeNG" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/ai-support/conversation-ui.md">流式会话<br /><img src="src/zh-Hans/ai-support/images/conversation-workbench.webp" alt="发货复核会话显示样本附件和带引用的回复" /></a></td>
  </tr>
</table>

</details>

## 全书目录

展开各篇查看章节。AI 支持专题紧接项目入门，保留第 37、38 章的编号。

<details>
<summary><strong>第一篇　项目入门 · 第 1–3 章</strong></summary>

- [1. 项目概览](src/zh-Hans/get-started/project-overview.md) — 了解 AtomUI 与 Avalonia 的分工和平台支持范围。
- [2. 第一个应用](src/zh-Hans/get-started/first-application.md) — 让发货核对单随勾选更新进度，并支持重置。
- [3. 接入已有项目](src/zh-Hans/get-started/existing-application.md) — 保留现有视图模型和命令，逐步接入 AtomUI 控件。

</details>

<details>
<summary><strong>AI 支持专题 · 第 37–38 章</strong></summary>

- [37. AI 辅助开发](src/zh-Hans/ai-support/ai-assisted-development.md) — 用 AgentDocs、CLI 和 MCP 核对助手生成的代码。
- [38. 开发 AI 会话界面](src/zh-Hans/ai-support/conversation-ui.md) — 分段显示回复，停止生成，在原消息上重试。

</details>

<details>
<summary><strong>第二篇　框架原理 · 第 4–7 章</strong></summary>

- [4. 启动与注册](src/zh-Hans/fundamentals/startup-and-registration.md) — 从应用启动顺序理解控件包与主题注册。
- [5. 属性与绑定](src/zh-Hans/fundamentals/properties-and-binding.md) — 对照直接绑定与草稿绑定，观察取消后的原始订单。
- [6. 布局与输入](src/zh-Hans/fundamentals/layout-and-input.md) — 跟踪测量、命中、手势与嵌套滚动。
- [7. 控件树与宿主](src/zh-Hans/fundamentals/control-tree-and-hosts.md) — 沿控件树定位资源作用域与弹层宿主。

</details>

<details>
<summary><strong>第三篇　控件参考 · 第 8–23 章</strong></summary>

- [8. 布局容器](src/zh-Hans/controls/layout-containers/index.md) — 用栅格、弹性布局和侧栏适配窗口宽度。
- [9. 按钮与命令](src/zh-Hans/controls/buttons-and-commands/index.md) — 绑定保存命令，处理加载状态与重复提交。
- [10. 导航](src/zh-Hans/controls/navigation/index.md) — 用菜单、侧栏、标签页和分页组织导航。
- [11. 文本与数值输入](src/zh-Hans/controls/text-and-numeric-input/index.md) — 处理搜索候选、验证码与数值范围。
- [12. 选择控件](src/zh-Hans/controls/selection/index.md) — 在列表、级联、树选择和穿梭框之间做选择。
- [13. 日期与时间](src/zh-Hans/controls/date-and-time/index.md) — 选择日期范围，区分时间候选值和确认值。
- [14. 颜色选择](src/zh-Hans/controls/color-selection/index.md) — 在弹层或内嵌面板中编辑纯色与渐变。
- [15. 文件上传](src/zh-Hans/controls/file-upload/index.md) — 检查文件准入、上传进度、取消和重试。
- [16. 表单](src/zh-Hans/controls/forms/index.md) — 校验字段、提交快照并重置草稿。
- [17. 文本与图像](src/zh-Hans/controls/text-and-images/index.md) — 处理长文本、图标、异步图像和预览。
- [18. 内容展示](src/zh-Hans/controls/content-display/index.md) — 用卡片组织详情，用徽标和时间线呈现状态。
- [19. 列表与树](src/zh-Hans/controls/lists-and-trees/index.md) — 处理分组、行详情与子节点延迟加载。
- [20. 数据表格](src/zh-Hans/controls/data-grid/index.md) — 配置列与查询，验证行编辑和远端取数。
- [21. 加载与反馈](src/zh-Hans/controls/loading-and-feedback/index.md) — 按操作时长和处理方式选择进度、消息与通知。
- [22. 浮层与对话框](src/zh-Hans/controls/overlays-and-dialogs/index.md) — 定位弹层、打开抽屉，在关闭后归还焦点。
- [23. 桌面窗口](src/zh-Hans/controls/desktop-windows/index.md) — 配置标题栏、启动屏与窗口生命周期。

</details>

<details>
<summary><strong>第四篇　主题与本地化 · 第 24–29 章</strong></summary>

- [24. 设计语言](src/zh-Hans/theming-and-localization/design-languages.md) — 在运行时切换 Ant Design、Shadcn 与 PrimeNG。
- [25. 令牌与局部主题](src/zh-Hans/theming-and-localization/tokens-and-scoped-theming.md) — 只改变指定区域的品牌色。
- [26. 语义部件与模板](src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md) — 定制控件的局部部件，必要时替换模板。
- [27. 动效与过渡](src/zh-Hans/theming-and-localization/motion-and-transitions.md) — 处理过渡中断与减少动效设置。
- [28. 字体与图标](src/zh-Hans/theming-and-localization/fonts-and-icons.md) — 注册字体、设置缺字回退并核对图标尺寸。
- [29. 本地化](src/zh-Hans/theming-and-localization/localization.md) — 切换语言、区域格式和布局方向。

</details>

<details>
<summary><strong>第五篇　订单工作台 · 第 30–32 章</strong></summary>

- [30. 订单查询](src/zh-Hans/order-workbench/order-query.md) — 按订单号和日期筛选，翻页后保留查询条件。
- [31. 订单编辑](src/zh-Hans/order-workbench/order-editing.md) — 保留左侧列表，在抽屉中校验、保存或取消草稿。
- [32. 异步操作与反馈](src/zh-Hans/order-workbench/async-operations-and-feedback.md) — 确认删除、防止重复写入并重试失败的保存。

</details>

<details>
<summary><strong>第六篇　扩展与发布 · 第 33–36 章</strong></summary>

- [33. 自定义控件包](src/zh-Hans/extensions-and-deployment/custom-control-package.md) — 封装草稿保存栏，再用独立应用安装和验证。
- [34. 设计语言与资源包](src/zh-Hans/extensions-and-deployment/design-language-and-resource-packs.md) — 打包设计语言、主题取值、字体、图标和译文。
- [35. 发布与裁剪](src/zh-Hans/extensions-and-deployment/deployment-and-trimming.md) — 对照自包含、裁剪和 NativeAOT 发布物。
- [36. 迁移与兼容性](src/zh-Hans/extensions-and-deployment/migration-and-compatibility.md) — 转换旧版草稿，验证升级、重启和回退。

</details>

**附录**　[A 包与注册](src/zh-Hans/appendices/packages-and-registration.md) · [B 控件索引](src/zh-Hans/appendices/control-index.md) · [C 平台与宿主](src/zh-Hans/appendices/platforms-and-hosts.md) · [D 故障诊断](src/zh-Hans/appendices/troubleshooting.md) · [E 术语与版本](src/zh-Hans/appendices/terms-and-versions.md) · [F 手册修订](src/zh-Hans/changelog/manual-revisions.md)

## 配套示例

**浏览器示例** · 安装 .NET 11 SDK 和 `wasm-tools` 工作负载后，在[示例库](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0)根目录执行 `./scripts/build-entry.sh Button_SaveCommand`，再通过 HTTP 访问发布目录下的 `wwwroot`，即可试用保存命令。

[保存命令](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/controls/button/save-command) · [订单编辑](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/order-workbench/edit) · [流式会话](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/ai-support/conversation-stream) · [完整示例清单](https://github.com/AtomUI/AtomUI.ManualExamples/blob/release/6.0/catalog.json)

<details>
<summary><strong>桌面示例</strong> · 源码与运行说明</summary>

- [AtomUIQuickStart](samples/AtomUIQuickStart/README.md) — 运行第 2 章的发货核对单。
- [MigrationFrom5](samples/MigrationFrom5/README.md) — 用同一窗口对照 5.1.4 和 6.x 的启动与注册。
- [ExistingApplication](samples/ExistingApplication/README.md) — 对照发货核对单接入 AtomUI 前后的变化。
- [FrameworkPrinciples](samples/FrameworkPrinciples/README.md) — 试验绑定、焦点、嵌套滚动和弹层宿主。
- [LayoutSidebar](samples/LayoutSidebar/README.md) — 比较侧栏留位和覆盖两种布局。
- [OtpEntryWorkbench](samples/OtpEntryWorkbench/README.md) — 粘贴验证码，检查数字过滤与完成事件。
- [DraftSaveWorkbench](samples/DraftSaveWorkbench/README.md) — 构建控件包并在消费应用中测试。
- [DesignLanguageAndResources](samples/DesignLanguageAndResources/README.md) — 发布后切换主题，验证打包资源。
- [MigrationAndCompatibility](samples/MigrationAndCompatibility/README.md) — 将草稿从 6.2.15 迁至 6.4.0-preview.1，再验证回退。
- [AiAssistedDevelopment](samples/AiAssistedDevelopment/README.md) — 在同版 AgentDocs 中查证进度条属性。
- [ConversationUI](samples/ConversationUI/README.md) — 用本地回复测试流式生成与重试，无需 API 密钥。

</details>

## 版本与升级

`release/6.0` 分支维护 **AtomUI 6.x** 手册。当前教程按 [AtomUI 6.4.0-preview.1 预览版](src/zh-Hans/changelog/releases/6-4-0-preview-1.md) 与 Avalonia **12.2.2** 编写。桌面示例使用 .NET 10。手册在线示例使用 AtomUI 6.4.2 和 .NET 11，点击 **运行** 后启动。迁移练习保留 6.2.15 起点，AgentDocs 用 6.3.3 历史知识包演示版本校验。

[变更日志](src/zh-Hans/changelog/index.md)列出最近三个正式版的详细变化。跨多个版本升级时，先看[升级路线](src/zh-Hans/changelog/upgrade-path.md)。如果旧属性无法编译，可以用原名称查[变更索引](src/zh-Hans/changelog/by-component.md)。

[版本一览](src/zh-Hans/changelog/release-notes.md) · [5.x 历史手册](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/5.0/src/zh_CN/index.md)

## 相关项目

[AtomUI](https://github.com/AtomUI/AtomUI) 为 [Avalonia](https://github.com/AvaloniaUI/Avalonia) 应用提供控件与主题。[AtomUI.AgentDocs](https://github.com/AtomUI/AtomUI.AgentDocs) 为编程助手提供按版本组织的 API 资料。

#### 赞助与孵化

感谢通明湖中心为 AtomUI OSS 提供赞助与孵化支持。

<div style="margin-top: 50px">
  <img src="./resources/images/TLAIC.svg" width="400" alt="通明湖中心" />
</div>

#### 社区交流

<div align="center">
    <table>
      <tr>
        <th>Telegram</th>
        <th>WhatsApp</th>
        <th>微信交流群</th>
        <th>QQ 交流群</th>
      </tr>
      <tr>
        <td><img src="resources/images/atomui-telegram.png" width="240" alt="Telegram二维码" /> </td>
        <td><img src="resources/images/atomui-whatsapp.png" width="240" alt="WhatsApp二维码" /> </td>
        <td><img src="resources/images/atomui-wechat.png" width="240" alt="微信交流群二维码" /></td>
        <td><img src="resources/images/atomui-qq.png" width="240" alt="QQ 交流群二维码" /></td>
      </tr>
    </table>
</div>

如果步骤有遗漏，或示例运行结果与文中描述不符，欢迎[提交文档问题](https://github.com/AtomUI/AtomUIProgrammingBible/issues)。请附上页面链接、依赖版本和实际现象。参与修订请阅读[贡献指南](CONTRIBUTING.md)。

感谢参与撰写、审校、运行示例和反馈问题的每一位开发者。

## 许可证

本仓库采用 [GNU 通用公共许可证第 3 版](LICENSE)。示例中附带的 Inter 字体使用独立的 [SIL 开放字体许可证](samples/DesignLanguageAndResources/Workbench.Extensions.Resources/FONT-LICENSE.txt)。
