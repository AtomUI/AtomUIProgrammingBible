# Contributing to the AtomUI Programming Bible

[English README](README.md) · [中文首页](README.zh-CN.md) · [编写与交付规范](docs/manual-guidelines.md)

The manual is written in Simplified Chinese. Corrections, clearer explanations, reproducible examples, and reports of broken steps are welcome in English or Chinese.

## Report a problem

Open a [documentation issue](https://github.com/AtomUI/AtomUIProgrammingBible/issues) with a link to the page, the step you followed, and the expected and actual results. For build or runtime issues, include the OS, .NET SDK, AtomUI and Avalonia versions, and the sample name. Use synthetic data in reports and screenshots.

## Propose a change

1. Fork the repository and target `release/6.0` in your pull request for the 6.x manual. Keep each change focused on one reader task.
2. Locate the page in [the navigation file](src/zh-Hans/docs-nav.json). Update the article, its links, and any affected sample instructions together. Register new pages in the same change.
3. Follow your revised steps from the stated starting point. For a code change, run the affected sample with the versions specified in its README. Include one observable result and any untested platform in the pull request.
4. Check relative links, filename case, code fences, and image readability on wide and narrow screens. Keep the English and Chinese repository homepages in sync when changing their links or counts.

See the [authoring guidelines](docs/manual-guidelines.md) for version evidence, screenshots, and publication checks. The [desktop samples](samples/README.md) live here. Browser projects and their source lists live in [AtomUI.ManualExamples](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0). Link the two pull requests if a change spans both repositories.

## 中文投稿说明

手册正文使用简体中文。发现遗漏或错误时，请在 [Issues](https://github.com/AtomUI/AtomUIProgrammingBible/issues) 中提供文章链接、操作步骤、预期结果和实际现象。涉及构建或运行时，请附上操作系统、.NET SDK、AtomUI、Avalonia 版本及示例名称。

向 6.x 手册投稿时，请从自己的 Fork 向 `release/6.0` 提交拉取请求。每次修改围绕一个读者任务展开，并说明如何验证。

- **文章与导航**　正文放在 [src/zh-Hans](src/zh-Hans/)。新文章要在 [docs-nav.json](src/zh-Hans/docs-nav.json) 中登记。子节点路径相对父节点解析。检查相对链接与文件名大小写，保留已有文章入口。
- **代码与示例**　从文章约定的起点运行操作，写明可观察的结果和未验证的平台。[桌面工程](samples/README.md)随手册维护。Browser 工程和公开源码清单在[示例库](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0)中维护。跨库修改请互相链接拉取请求。
- **配图**　使用合成数据和真实运行界面。只截取相关示例窗口或浏览器示例视口，检查边缘、阴影和透明区域，排除其他应用、通知和私人信息。正式截图用 WebP，示意图用 SVG，存放在文章同级的 `images/` 目录，并填写替代文本。
- **提交前检查**　检查桌面和窄屏排版、代码围栏、配图及示例入口。更改首页链接或统计数字时，同步更新中英文 README。详细要求见[手册规范](docs/manual-guidelines.md)。

## DocsKit configuration / 站点配置

AtomIdea DocsKit reads the manual from `src/`. Root README files, contributor guidance, and sample projects sit outside the published article tree.

```text
src/
├── docs-langs.json
└── zh-Hans/
    ├── Index.md
    ├── docs-nav.json
    ├── docs-params.json
    └── …
```

- `RepositoryRootPath` → `src`
- `LanguageConfigDocumentName` → `docs-langs.json`
- `TableOfContentDocumentName` → `docs-nav.json`
- `ParametersDocumentName` → `docs-params.json`
- `DefaultDocumentName` → `Index`
- `DefaultLanguageCode` → `zh-Hans`

手册键为 `AtomUIProgrammingBible`。简体中文首页是 [Index.md](src/zh-Hans/Index.md)。根目录的两份 README 负责仓库导览，正文、导航和语言配置由 DocsKit 从 `src/` 读取。
