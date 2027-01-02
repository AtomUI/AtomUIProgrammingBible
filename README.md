<p align="center"><strong>English</strong> · <a href="README.zh-CN.md">简体中文</a></p>

<p align="center">
  <a href="src/zh-Hans/Index.md"><img src="src/zh-Hans/images/atomui-oss-cover.webp" width="720" alt="AtomUI OSS · Avalonia" /></a>
</p>

<h1 align="center">AtomUI Programming Bible</h1>

<p align="center">Build desktop apps for Windows, macOS, and Linux with AtomUI and Avalonia.</p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUI"><img src="https://img.shields.io/badge/AtomUI-6.x-cc1730?style=flat-square" alt="AtomUI 6.x" /></a>
  <a href="https://github.com/AvaloniaUI/Avalonia"><img src="https://img.shields.io/badge/Avalonia-12.x-6D56CF?style=flat-square" alt="Avalonia 12.x" /></a>
  <a href="src/zh-Hans/Index.md"><img src="https://img.shields.io/badge/Docs-zh--Hans-1677ff?style=flat-square" alt="简体中文" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-GPL--3.0-27845d?style=flat-square" alt="GPL-3.0" /></a>
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/graphs/contributors"><img src="https://img.shields.io/github/contributors/AtomUI/AtomUIProgrammingBible?style=flat-square" alt="Contributors" /></a>
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible"><img src="https://img.shields.io/github/stars/AtomUI/AtomUIProgrammingBible?style=flat-square" alt="GitHub stars" /></a>
</p>

<p align="center">
  <a href="src/zh-Hans/Index.md">Manual</a> ·
  <a href="src/zh-Hans/get-started/installation.md">Install</a> ·
  <a href="src/zh-Hans/appendices/control-index.md">Controls</a> ·
  <a href="samples/README.md">Samples</a> ·
  <a href="src/zh-Hans/changelog/upgrade-path.md">Upgrade</a>
</p>

## Start here

| I want to… | Start with |
| --- | --- |
| Create my first app | [Install Avalonia and AtomUI](src/zh-Hans/get-started/installation.md) → [Build the shipping checklist](src/zh-Hans/get-started/first-application.md) |
| Add AtomUI to an existing app | [Compare the two projects](samples/ExistingApplication/README.md) → [Register the packages](src/zh-Hans/get-started/existing-application.md) |
| Find a control by name | [Control index](src/zh-Hans/appendices/control-index.md) → [Packages and registration](src/zh-Hans/appendices/packages-and-registration.md) |
| Customize an application | [Design languages](src/zh-Hans/theming-and-localization/design-languages.md) → [Scoped themes](src/zh-Hans/theming-and-localization/tokens-and-scoped-theming.md) → [Control templates](src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md) |
| Work with AI | [Verify generated code](src/zh-Hans/ai-support/ai-assisted-development.md) or [build a chat interface](src/zh-Hans/ai-support/conversation-ui.md) |

### Run a desktop sample

Install [.NET SDK 10.0.403](https://dotnet.microsoft.com/download/dotnet/10.0) or a later patch in the [same SDK feature band](samples/global.json). From the repository root, run the sidebar example.

```sh
cd samples/LayoutSidebar
dotnet run -c Release
```

Open the sidebar with **显示／关闭侧栏**. In `Inline` mode the order list gives up 176 DIP. Press **切换覆盖／留位** to switch to `Overlay` and watch the list regain its full width beneath the sidebar. [Read the layout explanation](src/zh-Hans/controls/layout-containers/split-view.md).

## Inside the order workbench

Follow one order through three chapters. [Filter the list](src/zh-Hans/order-workbench/order-query.md), [edit a draft without losing your place](src/zh-Hans/order-workbench/order-editing.md), then [retry a failed save](src/zh-Hans/order-workbench/async-operations-and-feedback.md). Try cancelling an edit first. The original row should keep its name.

[![The order list stays visible while order ORD-1001 is edited in a drawer on the right](src/zh-Hans/get-started/images/workbench-overview.webp)](src/zh-Hans/order-workbench/order-editing.md)

<details>
<summary><strong>Explore more examples</strong> · Select a screenshot to open its chapter</summary>

<table>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md">Style a button label<br /><img src="src/zh-Hans/theming-and-localization/images/button-content-part.webp" alt="A scoped style changes only the first of two button labels" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/forms/validation.md">Validate a form<br /><img src="src/zh-Hans/controls/forms/images/form-validation-error.webp" alt="The empty order name receives focus and shows a required-field error" /></a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/data-grid/row-editing.md">Edit a DataGrid row<br /><img src="src/zh-Hans/controls/data-grid/images/datagrid-row-edit.webp" alt="The first row of the order grid offers Save and Cancel" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/controls/lists-and-trees/tree-view.md">Load a tree on demand<br /><img src="src/zh-Hans/controls/lists-and-trees/images/tree-expanded-selection.webp" alt="East dock selected after the child nodes load" /></a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/theming-and-localization/design-languages.md">Switch design languages<br /><img src="src/zh-Hans/theming-and-localization/images/save-ant-design-light.webp" alt="Ant Design, Shadcn and PrimeNG choices share one draft" /></a></td>
    <td align="center" valign="top" width="50%"><a href="src/zh-Hans/ai-support/conversation-ui.md">Stream a chat reply<br /><img src="src/zh-Hans/ai-support/images/conversation-workbench.webp" alt="A shipping conversation shows a sample attachment and a reply with a source link" /></a></td>
  </tr>
</table>

</details>

## Chapters

Expand a section to browse its chapters. The AI chapters follow Getting Started and retain their chapter numbers, 37 and 38.

<details>
<summary><strong>I · Getting started · Chapters 1–3</strong></summary>

- [1. Project overview](src/zh-Hans/get-started/project-overview.md) — See how AtomUI builds on Avalonia and which platforms it supports.
- [2. Your first application](src/zh-Hans/get-started/first-application.md) — Build a shipping checklist with progress and reset actions.
- [3. Integrating an existing application](src/zh-Hans/get-started/existing-application.md) — Reuse view models and commands alongside Avalonia controls.

</details>

<details>
<summary><strong>AI support · Chapters 37–38</strong></summary>

- [37. AI-assisted development](src/zh-Hans/ai-support/ai-assisted-development.md) — Check generated code against versioned AgentDocs, CLI, and MCP results.
- [38. Building a chat interface](src/zh-Hans/ai-support/conversation-ui.md) — Stream replies, stop generation, and retry without duplicating messages.

</details>

<details>
<summary><strong>II · How AtomUI works · Chapters 4–7</strong></summary>

- [4. Startup and registration](src/zh-Hans/fundamentals/startup-and-registration.md) — Connect the application lifetime, control packages, and themes.
- [5. Properties and binding](src/zh-Hans/fundamentals/properties-and-binding.md) — Compare editing an order directly with editing a draft.
- [6. Layout and input](src/zh-Hans/fundamentals/layout-and-input.md) — Trace measurement, hit testing, gestures, and nested scrolling.
- [7. Control trees and hosts](src/zh-Hans/fundamentals/control-tree-and-hosts.md) — Find the resource scope and popup host for a control.

</details>

<details>
<summary><strong>III · Control reference · Chapters 8–23</strong></summary>

- [8. Layout containers](src/zh-Hans/controls/layout-containers/index.md) — Arrange responsive columns, flexible rows, and sidebars.
- [9. Buttons and commands](src/zh-Hans/controls/buttons-and-commands/index.md) — Bind a save command and prevent duplicate submissions.
- [10. Navigation](src/zh-Hans/controls/navigation/index.md) — Choose between menus, side navigation, tabs, and pagination.
- [11. Text and numeric input](src/zh-Hans/controls/text-and-numeric-input/index.md) — Handle search suggestions, verification codes, and numeric limits.
- [12. Selection controls](src/zh-Hans/controls/selection/index.md) — Choose a list, a cascading path, a tree, or a transfer view.
- [13. Dates and times](src/zh-Hans/controls/date-and-time/index.md) — Select a date range and distinguish a candidate from a confirmed value.
- [14. Color selection](src/zh-Hans/controls/color-selection/index.md) — Edit solid colors and gradients in a popup or an embedded panel.
- [15. File uploads](src/zh-Hans/controls/file-upload/index.md) — Check files, track progress, and retry or cancel a transfer.
- [16. Forms](src/zh-Hans/controls/forms/index.md) — Validate named fields, submit a snapshot, and reset the draft.
- [17. Text and images](src/zh-Hans/controls/text-and-images/index.md) — Load and preview images, draw icons, and handle overflow.
- [18. Content display](src/zh-Hans/controls/content-display/index.md) — Group details in cards and show status with badges and timelines.
- [19. Lists and trees](src/zh-Hans/controls/lists-and-trees/index.md) — Keep selection stable while grouping rows or loading child nodes.
- [20. DataGrid](src/zh-Hans/controls/data-grid/index.md) — Query, select, and edit rows from local or remote data sources.
- [21. Loading and feedback](src/zh-Hans/controls/loading-and-feedback/index.md) — Choose progress indicators, messages, or persistent notifications.
- [22. Overlays and dialogs](src/zh-Hans/controls/overlays-and-dialogs/index.md) — Anchor popups, open a drawer, and return focus after closing.
- [23. Desktop windows](src/zh-Hans/controls/desktop-windows/index.md) — Configure title bars, splash screens, and window lifetimes.

</details>

<details>
<summary><strong>IV · Themes and localization · Chapters 24–29</strong></summary>

- [24. Design languages](src/zh-Hans/theming-and-localization/design-languages.md) — Switch between Ant Design, Shadcn, and PrimeNG at runtime.
- [25. Tokens and scoped themes](src/zh-Hans/theming-and-localization/tokens-and-scoped-theming.md) — Apply a brand color to just one part of a page.
- [26. Semantic parts and templates](src/zh-Hans/theming-and-localization/semantic-parts-and-templates.md) — Style one part of a control or replace its template.
- [27. Motion and transitions](src/zh-Hans/theming-and-localization/motion-and-transitions.md) — Handle interrupted transitions and reduced motion.
- [28. Fonts and icons](src/zh-Hans/theming-and-localization/fonts-and-icons.md) — Register fonts, configure fallback, and check icon sizing.
- [29. Localization](src/zh-Hans/theming-and-localization/localization.md) — Change language, regional formats, and layout direction.

</details>

<details>
<summary><strong>V · Order workbench · Chapters 30–32</strong></summary>

- [30. Querying orders](src/zh-Hans/order-workbench/order-query.md) — Filter orders and keep the active query across pages.
- [31. Editing orders](src/zh-Hans/order-workbench/order-editing.md) — Validate a draft in a drawer while keeping the list visible.
- [32. Async operations and feedback](src/zh-Hans/order-workbench/async-operations-and-feedback.md) — Confirm deletion, prevent duplicate writes, and retry failed saves.

</details>

<details>
<summary><strong>VI · Extensions and deployment · Chapters 33–36</strong></summary>

- [33. Custom control packages](src/zh-Hans/extensions-and-deployment/custom-control-package.md) — Build and test a reusable draft toolbar in a separate application.
- [34. Design languages and resource packages](src/zh-Hans/extensions-and-deployment/design-language-and-resource-packs.md) — Package theme values, fonts, icons, and translations.
- [35. Publishing and trimming](src/zh-Hans/extensions-and-deployment/deployment-and-trimming.md) — Compare self-contained, trimmed, and NativeAOT builds.
- [36. Migration and compatibility](src/zh-Hans/extensions-and-deployment/migration-and-compatibility.md) — Convert an old draft and verify that a rollback still works.

</details>

**Appendices**　[A Packages and registration](src/zh-Hans/appendices/packages-and-registration.md) · [B Control index](src/zh-Hans/appendices/control-index.md) · [C Platforms and hosts](src/zh-Hans/appendices/platforms-and-hosts.md) · [D Troubleshooting](src/zh-Hans/appendices/troubleshooting.md) · [E Terms and versions](src/zh-Hans/appendices/terms-and-versions.md) · [F Manual revisions](src/zh-Hans/changelog/manual-revisions.md)

## Example code

**Browser examples** · To try the save command, install the .NET 11 SDK and the `wasm-tools` workload and run `./scripts/build-entry.sh Button_SaveCommand` from the root of the [companion repository](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0). Serve the published `wwwroot` directory over HTTP.

[Save command](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/controls/button/save-command) · [Order editor](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/order-workbench/edit) · [Streaming chat](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0/entries/ai-support/conversation-stream) · [Full catalog](https://github.com/AtomUI/AtomUI.ManualExamples/blob/release/6.0/catalog.json)

<details>
<summary><strong>Desktop samples</strong> · Source and run instructions</summary>

- [AtomUIQuickStart](samples/AtomUIQuickStart/README.md) — Run the shipping checklist from Chapter 2.
- [MigrationFrom5](samples/MigrationFrom5/README.md) — Compare startup and registration in 5.1.4 and 6.x with the same window.
- [ExistingApplication](samples/ExistingApplication/README.md) — Compare a shipping checklist before and after adopting AtomUI.
- [FrameworkPrinciples](samples/FrameworkPrinciples/README.md) — Experiment with binding, focus, nested scrolling, and popup hosts.
- [LayoutSidebar](samples/LayoutSidebar/README.md) — Compare inline and overlay layouts.
- [OtpEntryWorkbench](samples/OtpEntryWorkbench/README.md) — Paste a code and inspect digit filtering and completion events.
- [DraftSaveWorkbench](samples/DraftSaveWorkbench/README.md) — Build a control package and test it in a consumer app.
- [DesignLanguageAndResources](samples/DesignLanguageAndResources/README.md) — Switch themes and load packaged resources after publishing.
- [MigrationAndCompatibility](samples/MigrationAndCompatibility/README.md) — Migrate a draft from 6.2.15 to 6.4.0-preview.1 and roll back.
- [AiAssistedDevelopment](samples/AiAssistedDevelopment/README.md) — Verify a ProgressBar property against matching AgentDocs.
- [ConversationUI](samples/ConversationUI/README.md) — Test streaming and retries with local replies and no API key.

</details>

## Versions and upgrades

The `release/6.0` branch covers **AtomUI 6.x**. The tutorials target the [AtomUI 6.4.0-preview.1 preview](src/zh-Hans/changelog/releases/6-4-0-preview-1.md) and Avalonia **12.2.2**. Desktop samples use .NET 10. The live examples use AtomUI 6.4.2 on .NET 11. Click **Run** to start an example. The migration exercise starts at 6.2.15. The AgentDocs exercise uses a 6.3.3 bundle to demonstrate version checks.

Read the [changelog](src/zh-Hans/changelog/index.md) for the three most recent stable releases. If you are upgrading across releases, follow the [upgrade path](src/zh-Hans/changelog/upgrade-path.md). If a property no longer compiles, look up its old name in the [change index](src/zh-Hans/changelog/by-component.md).

[All releases](src/zh-Hans/changelog/release-notes.md) · [5.x manual](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/5.0/src/zh_CN/index.md)

## Related projects

[AtomUI](https://github.com/AtomUI/AtomUI) provides the controls and themes for [Avalonia](https://github.com/AvaloniaUI/Avalonia). [AtomUI.AgentDocs](https://github.com/AtomUI/AtomUI.AgentDocs) provides versioned API references for coding assistants.

#### Sponsor and Incubator

Thank you to Tongming Lake Center for sponsoring and incubating AtomUI OSS.

<div style="margin-top: 50px">
  <img src="./resources/images/TLAIC.svg" width="400" alt="Tongming Lake Center" />
</div>

#### Community

<div align="center">
    <table>
      <tr>
        <th>Telegram</th>
        <th>WhatsApp</th>
        <th>WeChat Group</th>
        <th>QQ Group</th>
      </tr>
      <tr>
        <td><img src="resources/images/atomui-telegram.png" width="240" alt="Telegram QR code" /> </td>
        <td><img src="resources/images/atomui-whatsapp.png" width="240" alt="WhatsApp QR code" /> </td>
        <td><img src="resources/images/atomui-wechat.png" width="240" alt="WeChat Group QR code" /></td>
        <td><img src="resources/images/atomui-qq.png" width="240" alt="QQ Group QR code" /></td>
      </tr>
    </table>
</div>

Found a missing step or a broken example? [Report a documentation issue](https://github.com/AtomUI/AtomUIProgrammingBible/issues) with the page link, package versions, and what you observed. To propose an edit, see [Contributing](CONTRIBUTING.md).

Thanks to the authors, reviewers, and developers who test these examples and report what they find.

## License

This repository uses the [GNU General Public License v3.0](LICENSE). The bundled Inter font has its own [SIL Open Font License](samples/DesignLanguageAndResources/Workbench.Extensions.Resources/FONT-LICENSE.txt).
