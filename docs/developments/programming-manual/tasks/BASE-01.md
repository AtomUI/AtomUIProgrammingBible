# BASE-01 确定本轮 AtomUI 写作快照

| 字段 | 值 |
| --- | --- |
| 类型与负责方 | 共享。主编与技术审校。 |
| 状态 | 完成 |
| 需求 | [R01](../requirements.md) |
| 前置产物 | 现有规范和定稿目录 |

## 交付

每轮撰写或修订开始时，在实际维护的 AtomUI 源仓库核对 `release/6.0` 分支最新提交。本地分支可用 `git rev-parse --verify 'refs/heads/release/6.0^{commit}'` 读取完整 SHA。从远端取材时核对远端同名分支当时的提交。在本卡按轮次登记 SHA 与取证日期，各章引用所用记录。

从该提交核对 Avalonia、消费 TFM、SDK、控件包、取值包与可用宿主。记录示例实际使用的快照包及其与 SHA 的对应依据。使用源码构建时，登记同一 SHA 的构建入口及产物。

## 验收

审校者能定位同一框架提交，按记录还原对应包或从该提交构建，并用相同依赖复现示例。下一轮更新 SHA 时，记录受影响的章节与已有证据。历史升级样例 6.2.15 → 6.3.3 的源、目标继续绑定各自发行制品。

## 证据

### 2026-12-09 · 首轮撰写

| 核对项 | 结果 |
| --- | --- |
| R01 · 框架快照 | 通过。本机 AtomUI `refs/heads/release/6.0` 为 `59522218987fe677789e324a05945b19e792b6c7`。以这个维护分支的最新提交作为本轮写作基线。`git ls-remote origin refs/heads/release/6.0` 返回 `26058128edbaf83deb0116e916d0978ed78512ee`，同 `v6.3.3` 标签。两者相差一个提交，本机提交调整了 Core 的主题 XML Schema 嵌入路径，并同步 Toolchain。 |
| R01 · 依赖与目标 | 通过。`build/Versions.props` 为 AtomUI `6.3.3`、Avalonia `12.2.1`、Gallery 运行时 `10.0.14`、Gallery 参考的字体包 `6.3.2`。`global.json` 要求 SDK `10.0.300`，`rollForward` 为 `latestMajor`。`build/ProjectDefaults.props` 定义 `net10.0` 开发目标和 Release 的 `net8.0`、`net10.0`，SDK 11 以上增加 `net11.0`。共享、桌面和可选包的项目入口见下表。 |
| R01 · 同源构建 | 通过。在 macOS 27.2.1 arm64、SDK `11.0.100` 下运行下方命令，退出码 0，0 警告、0 错误。构建路径及相应项目依赖中的 Git 跟踪文件与上述 SHA 一致。Core 输出的 `AssemblyInformationalVersion` 为 `6.3.3+59522218987fe677789e324a05945b19e792b6c7`，程序集依赖元数据为 Avalonia `12.2.1`。本轮以同源项目构建为依据，历史升级仍使用 6.2.15 与 `v6.3.3` 的发行包。 |
| R01 · 宿主入口 | 通过源码核对。桌面入口为 `controlgallery/AtomUIGallery.Desktop/AtomUIGallery.Desktop.csproj`，Browser 入口为 `controlgallery/AtomUIGallery.Browser/AtomUIGallery.Browser.csproj`（`net10.0-browser`）。实际运行场景由相应章卡和平台卡签收。 |

从上述 AtomUI 提交的仓库根目录运行。输出使用仓库的 `.artifacts`，本次检验使用 Core 的 `obj/Release/net10.0/AtomUI.Core.AssemblyInfo.cs` 和目标项目的 `Release/net10.0` 产物。

```sh
dotnet build src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign.csproj -c Release -p:AtomUITargetFrameworks=net10.0 -p:ContinuousIntegrationBuild=true -v:quiet
```

| 来源 | 查找入口 |
| --- | --- |
| 基础与共享 | `src/AtomUI.Core`、`src/AtomUI.Controls.Shared`、`src/AtomUI.Controls`、`src/AtomUI.Native` |
| 桌面与可选控件 | `src/AtomUI.Desktop.Controls` 和同层 `AtomUI.Desktop.Controls.DataGrid`、`AtomUI.Desktop.Controls.ColorPicker`、`AtomUI.Desktop.Controls.Extras` |
| 设计语言与取值 | `src/DesignLanguages/{AntDesign,PrimeNG,Shadcn}`。每组有 `AtomUI.DesignLanguages.*` 和共享、桌面、DataGrid、ColorPicker 对应的 `*.Themes.*` 项目。 |

### 2026-12-09 · 订单编辑复验快照

订单编辑进程检验期间，框架本地维护线已更新到 `0255b1168cc3f7229ad15a4093c7ec77a022e31f`。`build/Versions.props` 仍为 AtomUI `6.3.3`、Avalonia `12.2.1`。在 SDK `11.0.100` 上以源码项目引用构建 Release `net10.0`，实际载入的 Core 程序集标识为 `6.3.3+0255b1168cc3f7229ad15a4093c7ec77a022e31f`。阴影前后对照使用同一框架快照，详细结果见 [CH-31](CH-31.md)。

### 2026-12-09 · 第 36 章迁移取材

开写时，框架本地 `release/6.0` 为 `0785e1925ebb81ac6d3e457d7efbf9535836425b`。从该提交核对 AtomUI `6.3.3`、Avalonia `12.2.1` 与 Gallery 运行时 `10.0.14`。第 36 章以发行标签和已发布 NuGet 制品为迁移端点，分别使用 `v6.2.15@690c40593971d2166308c13659b32da83e523e11` 和 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee`。实际依赖及两端运行结果见 [CH-36](CH-36.md)。

### 2026-12-09 · 第 3 章接入取材

开写时，框架本地 `release/6.0` 为 `99a964eb3e7c67fb25ccc0c2b296a8571cc25274`。从该提交核对 AtomUI `6.3.3`、Avalonia `12.2.1` 与 Gallery 运行时 `10.0.14`。接入示例使用 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 的正式 NuGet 包，实际验证环境与结果见 [CH-03](CH-03.md)。

### 2026-12-09 · 第 37 章取材

开写时，框架本地 `release/6.0` 为 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，项目属性为 AtomUI `6.3.4`、Avalonia `12.2.1`。第 37 章按第 2 章的已发布依赖接续，实际使用 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 的 NuGet 包并对照公开 6.3.3 AgentDocs。证据见 [CH-37](CH-37.md)。

### 2026-12-10 · 第 38 章取材

框架本地 `release/6.0` 仍为 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`。第 38 章接续入门应用，实际使用 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 的正式 NuGet 包和 Avalonia `12.2.1`。AI Controls 按独立的预览制品核对，见 [CH-38](CH-38.md#证据)。


### 2026-12-10 · 框架原理取材

AtomUI 本地 `release/6.0` 为 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，声明 AtomUI 6.3.4、Avalonia 12.2.1。依框架源码、公开开发文档及 tag 对照启动挂接、桌面／Browser 宿主、Ant Design 取值、共享手势、滚动和 Drawer 呈现层。书稿和可运行示例固定到已发布的 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee`，以 Avalonia 12.2.1、SDK 10.0.403、`net10.0` 构建。验证记录见 CH-04 至 CH-07，各记录按实际宿主区分原生与 Headless／Skia。


### 2026-12-10 · 第 8 章取材

AtomUI 本地及远端 `release/6.0` 为 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，声明 AtomUI 6.3.4、Avalonia 12.2.1。对照当前源码与发布标签 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee`，核对布局控件、Ant Design 取值与 Gallery 示例。正式书稿、Browser 项目和桌面侧栏例继续使用发行包 6.3.3 与 Avalonia 12.2.1。 [第 8 章证据](CH-08.md#证据)


### 2026-12-10 · 第 9 章取材

AtomUI 本地及远端 `release/6.0` 仍是 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，声明 AtomUI 6.3.4、Avalonia 12.2.1。对照该快照及发行标签 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 的按钮、命令、语义部件、浮层和 Browser Gallery 入口。第 9 章使用 AtomUI 6.3.3 发行包，桌面取值按示例登记，比较样章使用同版本 Ant Design 与 Shadcn。 [第 9 章证据](CH-09.md#证据)


### 2026-12-10 · 第 10 章取材

AtomUI 本地及远端 `release/6.0` 为 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，发行标签 `v6.3.4` 指向同一提交。NuGet.org 可取得 6.3.4 的桌面控件、Ant Design 取值及生成器，案例按该版本锁定 Avalonia 12.2.1。依据 6.3.4 的导航迁移说明和源码编写 SideNav、TopNav，另对照 6.3.3 标签确定旧 NavMenu 的字段与事件位置。 [第 10 章证据](CH-10.md#证据)

### 2026-12-10 · 第 11 章取材

对照 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的输入控件源码、Ant Design 取值、异步加载指南和 Browser 注册表。Browser 与桌面样例均使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2 的发行包。 [第 11 章证据](CH-11.md#证据)

### 2026-12-10 · 第 12 章取材

对照 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的选择组、候选过滤、级联、TreeSelect 与 Transfer 源码、Gallery 和开发指南。8 项 Browser 示例锁定 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2。Select 单选的搜索入口与匹配谓词按实际运行核对。 [第 12 章证据](CH-12.md#证据)

### 2026-12-10 · 第 13 章取材

按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的日期、时间和日历源码及开发文档核对候选、确认值、内嵌面板和农历投影。四项 Browser 工程锁定 AtomUI 6.3.4、Avalonia 12.2.1 与 Alibaba Sans 6.3.2，农历例增加同版本的中文回退字体。 [第 13 章证据](CH-13.md#证据)

### 2026-12-10 · 第 14 章取材

按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的颜色组件源码、确认与取消开发文档和 Gallery 核对入口。两个 Browser 工程锁定 6.3.4 的 ColorPicker 可选包及 Ant Design 取值包，使用 Avalonia 12.2.1 和 Alibaba Sans 6.3.2。 [第 14 章证据](CH-14.md#证据)

### 2026-12-10 · 第 15 章取材

从 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的 Upload、拖放设计、准入和队列源码核对文件入口与传输责任。Browser 工程锁定 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2。 [第 15 章证据](CH-15.md#证据)

### 2026-12-10 · 第 16 章取材

本地 `release/6.0` 和 `v6.3.4` 均指向 `6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`。按该快照的 Form、表单项、规则、操作按钮和 Gallery 核对公开契约。Browser 工程锁定 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2。 [第 16 章证据](CH-16.md#证据)

### 2026-12-10 · 第 17 章取材

按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的文本、图像加载、预览、头像、二维码、水印和动效源码核对公开契约。以 `v6.3.3@26058128edbaf83deb0116e916d0978ed78512ee` 核对文本动效的首次正式版本。八个 Browser 工程使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2。 [第 17 章证据](CH-17.md#证据)

### 2026-12-10 · 第 18 章取材

本地及远端跟踪的 `release/6.0` 指向 `87c9b3d901ab007622002945800223a0bb1e42ec`。对照 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed`，本章涉及的内容展示控件实现在两次修订之间一致。九个 Browser 工程使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2 发行包。 [第 18 章证据](CH-18.md#证据)

### 2026-12-10 · 第 19 章取材

本地及远端跟踪的 `release/6.0` 指向 `87c9b3d901ab007622002945800223a0bb1e42ec`，其中调整了默认树浮层呈现器的 Browser 声明及主题继承。章稿和四个 Browser 工程固定到 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 对应的发行包，使用 Avalonia 12.2.1 与 Alibaba Sans 6.3.2。19.4 按 6.3.4 的平台契约构建浮层内容。 [第 19 章证据](CH-19.md#证据)

### 2026-12-10 · 第 20 章取材

本地 `release/6.0` 为 `6db499ab4e8d858e25e36028bffbc5981c220e71`，远端跟踪修订为 `59f4ac22a4600065f0bc57af9747f7c0ae77bc63`。以 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的 DataGrid 列、查询、编辑和范围数据源为文稿契约。NuGet.org 的 DataGrid 与 Ant Design 取值包 6.3.4 均可还原，案例配套 Avalonia 12.2.1 与 Alibaba Sans 6.3.2。 [第 20 章证据](CH-20.md#证据)

### 2026-12-10 · 第 21 章取材

本地及远端跟踪的 `release/6.0` 为 `6db499ab4e8d858e25e36028bffbc5981c220e71`。按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的加载控件、进度、消息与通知管理器及 Tour 契约编写。六个 Browser 工程使用 AtomUI 6.3.4、Avalonia 12.2.1 和 Alibaba Sans 6.3.2。 [第 21 章证据](CH-21.md#证据)

### 2026-12-10 · 第 22 章取材

本地及远端跟踪的 `release/6.0` 为 `6db499ab4e8d858e25e36028bffbc5981c220e71`。按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的 ToolTip、Popup、浮层呈现、Drawer 和 Dialog 宿主契约编写。六个 Browser 工程和原生对话框复验使用 AtomUI 6.3.4、Avalonia 12.2.1 与 Alibaba Sans 6.3.2。 [第 22 章证据](CH-22.md#证据)

### 2026-12-10 · 第 23 章取材

本地框架 `release/6.0` 为 `aa1bc5e0825e53d3e2510f1d562bdecfe08db79c`，远端跟踪为 `6db499ab4e8d858e25e36028bffbc5981c220e71`。窗口、标题栏、启动屏与 ReactiveUI 激活采用 `v6.3.4` 的公开接口，实测使用相应发布包。 [CH-23](CH-23.md#证据)

### 2026-12-10 · 第 24 章取材

设计语言登记、具名主题、视觉变体及切换使用 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的公开接口。Browser 示例以同版本的控件、生成工具与三种发布取值包校验。 [CH-24](CH-24.md#证据)

### 2026-12-10 · 第 25 章取材

品牌种子、`ThemeConfigProvider.Config`、恢复继承及 Popup 资源范围依据 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的公开接口和同版本发布包。Browser 用实际两区和覆盖层验证。 [CH-25](CH-25.md#证据)

### 2026-12-10 · 第 26 章取材

按钮和确认浮层的语义部件声明、专用 Style、Ant Design 与 Shadcn 模板均按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 取材，并用同版本发布包验收。 [CH-26](CH-26.md#证据)

### 2026-12-10 · 第 27 章取材

状态过渡、弹层动效、播放结果、减少动效与卸载使用 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的公开契约，采用同版本发布包在 Browser 实测。 [CH-27](CH-27.md#证据)

### 2026-12-10 · 第 28 章取材

字体选择、字体 Token 与图标设置按 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的公开接口取材，使用 6.3.2 的 Alibaba Sans 和 Alibaba PuHuiTi 独立字体包验证字形。 [CH-28](CH-28.md#证据)

### 2026-12-10 · 第 29 章取材

语言选择、XLIFF 回退、区域文化、应用方向设置和 Popup 镜像定位依据 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 的公开接口和发布包，在同一 Browser 订单案例上核对。 [CH-29](CH-29.md#证据)

### 2026-12-10 · 第 30 章在线取材

沿用第 30 章的订单模型和查询服务。Browser 复验采用 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 对应发布包的搜索框、日期选择、分页器和 DataGrid 数据源。 [CH-30](CH-30.md#在线例与截图复验)

### 2026-12-10 · 第 31 章在线取材

沿用第 30 章已验的订单模型、样本和查询服务，使用 `v6.3.4@6f0aa1dc9d8f1dc70fc78e17f5679198d5a9c6ed` 对应发布包的局部 Drawer、Form、字段校验和 DataGrid。Browser 实测与 Headless 辅助功能名称核验见 [CH-31](CH-31.md#在线例与截图复验)。

### 2026-12-12 · 6.3.5 Browser 增量基线

从 `v6.3.5@3d1a78e4d2fe5c42464c1c2799c50146ed158cce` 起，侧栏、验证码与默认树呈现器的 Browser 宿主结论取自本次发行，并以发表的 NuGet 包在同一视图复验。章内样例的实际版本见各章与案例锁文件。 [平台差异及运行证据](BASE-03.md)

### 2026-12-12 本地交稿

本轮开始核对 AtomUI `release/6.0` 提交 `4f4c7fb5bb4a206b16c63fdb0bcbb1c391180c0b`。发布事实按正式包及其仓库提交核对。未将框架工作区未提交修改计入正式包。[本轮技术核对](BOOK-02.md#本轮技术核对)。
