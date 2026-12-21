---
title: 变更日志
---

维护稳定版应用时，先看 [6.3.5](./releases/6-3-5.md) 的上传、列表与输入变化。准备试用本书的 [6.4.0-preview.1](./releases/6-4-0-preview-1.md) 时，先查旧 API 和二进制兼容性，再决定是否升级应用及其扩展。

| 你手头有什么线索 | 从这里开始 |
| --- | --- |
| 一个版本号，想知道增加了什么、修过哪些故障 | [发布记录](./release-notes.md)按版本倒序列出主要变化和升级动作 |
| 一个消失的属性、事件或构建诊断 | [变更索引](./by-component.md)可搜索旧名称，例如 `IsWaveSpiritEnabled`、`InputBatchCompleted`、`ATOMUIREG016` |
| 两个相隔多版的版本号 | [跨版本升级](./upgrade-path.md)按最终目标合并包引用和代码修改，先处理依赖旧数据的转换 |
| 同一框架版本下，教程或示例与之前不同 | [手册修订](./manual-revisions.md)记录示例更新和勘误 |

刚接触 AtomUI 可以直接从[安装 Avalonia 和 AtomUI](../get-started/installation.md)开始。需要确认项目实际使用的版本，查[附录 E　术语与版本](../appendices/terms-and-versions.md)。

## 最近三个稳定版本

- **[6.3.5](./releases/6-3-5.md)**　文件队列由 Upload 管理，`Files` 变为只读。列表翻页改走集合视图或分页器。Browser 恢复输入法组合输入，支持侧栏、验证码和默认树浮层。
- **[6.3.4](./releases/6-3-4.md)**　旧 `NavMenu` 拆为 `SideNav` 和 `TopNav`。有些按钮和引导令牌的整数值改变，升级前先保留原始定义。
- **[6.3.3](./releases/6-3-3.md)**　新增三种文字动效、鼠标长按和横向拖动。使用 Avalonia 12.2.1，修复穿梭框在 Browser Mono AOT 下的初始化问题。

## 资料范围

收录 [NuGet 桌面包版本表](https://api.nuget.org/v3-flatcontainer/atomui.desktop.controls/index.json) 中从 6.0.0 到 6.3.5 的 41 个正式版本，另列本书使用的预览版。发布日期取桌面包的 NuGet 发布时间，按北京时间显示。框架公告可能采用不同的发布日。

6.0.0–6.0.4 依据包元数据、仓库提交与相邻源码变化整理。6.0.4 和 6.1.2 按包内提交定位，不要求存在同名标签。后续各页给出[框架日志](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/CHANGELOG.zh-CN.md)和已有迁移指南。旧版代码块按页首版本使用，页末的相关章节讲本书当前版本。

代码片段以已注册对应控件包的桌面应用为起点。AXAML 默认命名空间为 `https://github.com/avaloniaui`，`xmlns:atom="https://atomui.net"`，`xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"`。C# 片段按说明放入已有方法或类。文中“升级验证”是给你的复验步骤，平台范围见[平台与宿主](../appendices/platforms-and-hosts.md)。
