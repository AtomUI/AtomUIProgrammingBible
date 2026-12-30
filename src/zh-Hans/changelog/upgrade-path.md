---
title: 跨版本升级
---

先查应用实际还原的版本，再确定最终目标。**只读取高于当前版本、且不高于目标版本的变更。** 按版本顺序处理必须先转换的数据，其余包引用与构建动作尽量在最终版本做一次。

在已经还原的应用项目目录执行下列命令。使用集中版本管理的项目同时检查 `Directory.Packages.props`。直接引用和最终解析结果可能不同。

```sh
dotnet --version
dotnet list package --include-transitive
```

记录 AtomUI 主包、可选控件、主题、生成器、静态语言包、独立字体、Avalonia 及其平台包的实际版本。保留能工作的旧发布目录、锁文件、原始主题和业务数据，尤其要保留能解读旧整数令牌的程序集。

<!-- docskit:table stack -->

| 起点与目标 | 阅读顺序 |
| --- | --- |
| 6.4.0 → 6.4.1 | 先查 [6.4.1 模板与注册类型](./guides/6-4-1.md)，重编译应用和相关扩展。 |
| 6.3.5 → 6.4.1 | 按[两次正式发布的合并步骤](#从-635-升到-641)核对，不必安装预览版。 |
| 6.4.0-preview.1 或 6.4.0-preview.2 → 6.4.1 | 先按[起点选择 6.4.0 的检查范围](./guides/6-4-0.md)，再处理 [6.4.1](./guides/6-4-1.md) 的注册类型和模板变化。 |
| 6.3.5 → 预览版 | 直接按[预览版迁移表](./releases/6-4-0-preview-1.md)检查代码和部署方式 |
| 6.2.15 → 6.4.0-preview.1 | 先看下面七个版本的合并动作，再按实际控件打开单版详情 |
| 6.2.15 → 6.3.3 | 见[历史工作台示例](#从-6215-升到-633)，可对照启动和 Flex 的具体代码 |
| 5.x → 6.x | 先用[两个独立窗口工程](../extensions-and-deployment/migration-and-compatibility.md#从-5x-迁移)核对包和注册，再恢复业务页面 |

## 从 6.3.5 升到 6.4.1

以使用文件上传、自定义主题和独立插件的桌面应用为例。先看 [6.4.0](./guides/6-4-0.md) 的接口变化，再检查 [6.4.1](./guides/6-4-1.md) 的生成代码和控件模板。安装包和发布操作可合并到目标版本。

1. 备份主题及业务数据。若主题用整数存储资源键，先用原枚举还原名称，再迁移到 `SharedTokenKey` 等资源键。
2. 把 `BatchCompleted` 迁到 `AdmissionCompleted`。分别记录准入结果与每次传输的状态。用 `IsAutoUploadEnabled` 控制自动上传。
3. 检查自定义语义部件路由。一条路径最多使用一次 `>>`。核对窗口断点指示器和嵌套表格的样式。
4. 将控件、主题、语言包和生成器统一到 `6.4.1`，Avalonia 使用 `12.2.2`。独立字体包保持 `6.3.2`。重新生成注册代码，构建插件、主题、应用和 AXAML。使用裁剪或 NativeAOT 时重新发布。
5. 从发布目录启动，确认插件和主题正常加载。选择允许和拒绝的文件各一份，让获准文件失败后再重试。准入计数应保持不变，传输状态应反映重试结果。若需回退，先保存新增数据，再使用升级前的程序与备份副本核验。

## 目标为 6.4.0-preview.1

以 6.2.15 桌面订单应用为例。项目用 DataGrid、导航、上传和自定义主题，目标为 [6.4.0-preview.1](./releases/6-4-0-preview-1.md)。下表即使跳过中间安装也适用。如果已经是 6.3.3，就从 6.3.4 开始。未安装某个可选包、也没有实现相关扩展时，可以跳过对应操作。

<!-- docskit:table stack -->

| 首次影响 | 怎样判断项目是否命中 | 在最终版本做什么 |
| --- | --- | --- |
| [6.3.0](./releases/6-3-0.md) | 只有 `UseDesktopControls()`，或自带 v1 主题 | 登记 Ant Design 与桌面、表格取值。备份后将 v1 主题输出到新目录，保留原件 |
| [6.3.1](./releases/6-3-1.md) | `atom:Flex.Grow`、`WaveSpirit`、以数字保存的令牌 | 改用 Avalonia 的 `Flex.Grow`。交互开关直升到 `IsVisualFeedbackEnabled`。整数先用写入时的定义解码 |
| [6.3.2](./releases/6-3-2.md) | 传递引用字体、旧语言主题字符串键 | 显式引用所需的 6.3.2 字体包。把隐式主题换成类型键，再用目标生成器生成启动数据 |
| [6.3.3](./releases/6-3-3.md) | 固定了旧 Avalonia，或带预计算注册表 | 直接对齐到目标的 12.2.2，验证局部主题加载。无需为中间版本再发布 |
| [6.3.4](./releases/6-3-4.md) | `NavMenu` 和旧导航模板 | 选择 `SideNav` 或 `TopNav`。按目标 API 写入 `Entries`。有持久化的按钮或引导键时先转换名称 |
| [6.3.5](./releases/6-3-5.md) | 双向绑定 `Files`、写入 `PageIndex`、回填长文本 | 改用 `DefaultFiles` 与队列操作。由集合视图请求翻页。保存前核对是否截断 |
| [6.4.0-preview.1](./releases/6-4-0-preview-1.md) | 两端日期绑定、批次事件、旧表格列和弹层属性 | 合并日期范围，按最终准入结果和每次上传结果分别处理，显式加载首页，重编译 AXAML 与所有扩展 |

### 先迁移数据，再替换旧工具

1. **主题 XML**　按 [6.3.0 的安全转换步骤](./releases/6-3-0.md#单独转换主题文件)另设输出目录。同一主题的变体文件可能合并。校对语言、主色和明暗条件后才切换读取路径。
2. **整数令牌**　确定产生旧值的具体版本与枚举类型。按[窗口令牌](./releases/6-2-8.md)、[交互令牌](./releases/6-3-1.md)和[按钮令牌](./releases/6-3-4.md)给出的边界，先把值还原成名称。6.2.15 的旧值不能假定与 6.3.0 的枚举完全相同。
3. **订单草稿**　[第 36 章](../extensions-and-deployment/migration-and-compatibility.md)的 `samples/MigrationAndCompatibility/Before` 读取 6.2.15 示例文件，`After` 对应 6.4.0-preview.1。它的 `--migrate` 只将示例 JSON 的 `algorithms` 改成明暗与密度，不能代替主题 XML 转换器。

### 同一接口连续改名时选最终写法

<!-- docskit:table stack -->

| 查找位置 | 6.3.4 | 6.3.5 | 6.4.0-preview.1 |
| --- | --- | --- | --- |
| 上传批次事件 | `InputBatchCompleted` | `BatchCompleted` | `AdmissionCompleted` |
| 事件参数 | `UploadInputBatchCompletedEventArgs` | `UploadBatchCompletedEventArgs` | `UploadAdmissionResult` |
| 程序加入文件 | `EnqueueFilesAsync` 返回 Task | `AddFilesAsync` 返回 Task | `AddFilesAsync` 返回 `Task<UploadAdmissionResult>` |
| 列表容器准备 | 旧虚拟化回调 | `PrepareListBoxItem` | `PrepareContainerForItemOverride`，调用基类实现 |

例如从 6.3.4 直升预览版，直接替换为最后一列。添加一份允许的文件和一份禁止的文件，准入应为 1、拒绝为 1。让传输失败再重试，准入数不应翻倍。不要把同一批的事件与返回值统计两次。

### 合并构建与发布

确定最终依赖后，先构建控件及其取值包、语言包，再还原消费工程。使用锁文件时，先检查这次版本更新生成的差异，确认后让 CI 按锁定模式还原。

```sh
dotnet restore
dotnet build -c Release --no-restore
```

从实际部署目录检查主题、日期筛选、表格首屏、上传失败重试和页面关闭。Browser 一次替换整套静态文件，确认加载 `AtomUI.Native.lib.module.js`，组合输入只提交一次。桌面按[发布与裁剪](../extensions-and-deployment/deployment-and-trimming.md)重建所用 RID 的制品。

若新程序无法读回，先停止写入，保留失败版本和新增记录的副本。用旧程序打开升级前备份的拷贝，核对订单及主题，再决定怎样带回升级后发生的业务修改。不要让旧程序覆盖新文件。

## 从 6.2.15 升到 6.3.3

下面保留历史目标的完整对照。假设订单工作台使用 Ant Design、DataGrid、Flex 和 Alibaba Sans。目标是让同一订单在升级后仍能显示、筛选、保存和重新打开。

![按 6.3.0 到 6.3.3 逐版核对，在目标工程统一重建，备份副本供回退](./images/upgrade-route.svg)

<!-- docskit:table stack -->

| 经过版本 | 本项目的必要动作 | 成功现象 |
| --- | --- | --- |
| [6.3.0](./releases/6-3-0.md) | 保留桌面和表格注册，补齐语言及两个取值包 | 表头、订单行和主按钮都有目标样式 |
| [6.3.1](./releases/6-3-1.md) | 将子项 `atom:Flex.Grow` 改为 `Flex.Grow`，C# 改用 Avalonia 的 Flex 类型 | 调窄查询栏时输入框缩小，按钮仍完整 |
| [6.3.2](./releases/6-3-2.md) | 显式引用字体，迁移登记调用 | 离开开发机后英文仍使用指定字族 |
| [6.3.3](./releases/6-3-3.md) | 统一 Avalonia 12.2.1 并重建所有生成注册的消费方 | 冷启动后可查订单，切换局部主题时无 `ATOMUITHEME001` |

### 合并项目改动

在 `.csproj` 或集中版本表中使用 `AtomUI.Desktop.Controls.Themes.AntDesign`、`AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` 和 `AtomUI.Generator` 6.3.3。字体包 `AtomUI.Fonts.AlibabaSans` 使用 6.3.2。

在 `Program.cs` 的桌面构建器上接入以下代码，`app` 为已经设置宿主的 `AppBuilder`。用到的命名空间列在片段顶部。

```csharp
using AtomUI;
using AtomUI.Theme;
using AtomUI.Desktop.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaSans;

app.WithFontAlibabaSans().UseAtomUI(builder =>
{
    builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
    builder.UseDesktopControls();
    builder.UseDesktopDataGrid();
    builder.UseAntDesign(language =>
        language.AddDesktopControls().AddDesktopDataGrid());
});
```

在查询页面保留 `xmlns:atom="https://atomui.net"`，默认命名空间为 Avalonia。

```xml
<atom:FlexPanel Direction="Row">
    <atom:LineEdit Flex.Grow="1" PlaceholderText="Order number" />
    <atom:Button Content="Search" />
</atom:FlexPanel>
```

### 转换、验证和恢复

1. 在旧应用中记录 ORD-1001 的原名称、Dark、Compact 和查询条件。保留旧程序、原始草稿及一份独立备份。
2. 按上述依赖编译 6.3.3 消费工程。参照[订单查询](../order-workbench/order-query.md)验证筛选和分页。该章代码已面向预览版。目标 6.3.3 的搜索按钮使用 `SearchButtonText`，自动生成列使用 `AutoGenerateColumns`，读取日期分别用 `RangeStartSelectedDate` 和 `RangeEndSelectedDate`。
3. [第 36 章](../extensions-and-deployment/migration-and-compatibility.md)有转换及回退步骤。书中现成的 After 工程固定为预览版。要重现历史目标，须使用本节版本编译转换应用，不能把预览版的运行结果算作 6.3.3 的验证。
4. 转换到一个新文件，保留 ORD-1001、原名称、明暗和密度。再次写同一目标应被拒绝。修改并保存，退出重启后读回新值。最后让旧程序打开备份副本，原名称仍然可读。

## 继续升到 6.3.5

从 6.3.3 开始只跨两版，Avalonia 保持 12.2.1。先按 [6.3.4](./releases/6-3-4.md) 拆导航、转换令牌，再按 [6.3.5](./releases/6-3-5.md) 处理队列、集合视图、树加载与浏览器输入。目标停在稳定版时，批次事件仍用 `BatchCompleted`。

## 其他起点和目标

下列各组按数值升序排列。跳过起点及更早的版本，到目标版本停止。若只知道旧类型名，先用[变更索引](./by-component.md)。版本的来源和早期资料边界见[变更日志首页](./index.md)。

**先区分构建机与应用运行环境。** 6.1.9 起构建工具需要 .NET 10 SDK。6.2.2 与 6.2.3 的桌面包只有 net10.0。6.2.4 恢复 net8.0 运行库，6.2.14 又增加 net11.0。一个 net8.0 应用从 6.2.1 直接升到 6.2.4，可以保留应用的目标框架，但仍需满足构建宿主要求，并重建 TypeMap 扩展。NativeAOT 与 Browser 的平台范围另查目标版本说明。

### 6.0 系列

<!-- docskit:table stack -->

| 经过的版本 | 项目特征与动作 |
| --- | --- |
| [6.0.0](./releases/6-0-0.md) | **从 5.x 接入**　核对桌面包、可选包和应用初始化。 |
| [6.0.1](./releases/6-0-1.md) | **旧树筛选属性**　替换属性、枚举与 AXAML 选择器。 |
| [6.0.2](./releases/6-0-2.md) | **窗口模板或 Browser**　迁移断点指示器，清理图标动效。 |
| [6.0.3](./releases/6-0-3.md) | **NativeAOT 或重复开窗**　从发布物核对图标与会话结束时机。 |
| [6.0.4](./releases/6-0-4.md) | **自定页容量或清空导航**　保留正整数候选，用 `SelectedItem` 清除选择。 |
| [6.0.5](./releases/6-0-5.md) | **自定义响应式列数**　按公共断点替换旧尺寸映射。 |
| [6.0.6](./releases/6-0-6.md) | **封装了按钮大小**　检查尺寸枚举、固定高度与图标位置。 |
| [6.0.7](./releases/6-0-7.md) | **Tags 或表头点击**　新标签是否入库由应用决定，空数据可点表头。 |
| [6.0.8](./releases/6-0-8.md) | **预览图片和上传按钮**　先区分图源与文件输入，再按最终目标选择类型。 |

### 6.1 系列

<!-- docskit:table stack -->

| 经过的版本 | 项目特征与动作 |
| --- | --- |
| [6.1.0](./releases/6-1-0.md) | **同步弹窗和步骤条**　等待会话结束后写入当前步骤。 |
| [6.1.1](./releases/6-1-1.md) | **将选择写回记录对象**　由列表的选择快照计算业务状态。 |
| [6.1.2](./releases/6-1-2.md) | **依赖系统外观**　保存偏好而非当时显示的颜色。 |
| [6.1.3](./releases/6-1-3.md) | **自带翻译、主题、标签**　重建语言目录，迁移标签及时间线方向。 |
| [6.1.4](./releases/6-1-4.md) | **手写回车搜索**　保留一个搜索入口，移除旧 Catalog 版本参数。 |
| [6.1.5](./releases/6-1-5.md) | **模态对话框**　检查点击遮罩是否允许关闭。 |
| [6.1.6](./releases/6-1-6.md) | **头像和自定义输入模板**　换共享类型，继续升到 6.1.8 时按新来源建模。 |
| [6.1.7](./releases/6-1-7.md) | **冻结列、定高输入框**　清除只为重复线和高度错误而加的样式。 |
| [6.1.8](./releases/6-1-8.md) | **集合绑定或自制 Token**　改用范围源，密封终端令牌类，拆分图片缓存策略。 |
| [6.1.9](./releases/6-1-9.md) | **固定 SDK 8 的构建机**　安装 .NET 10 SDK 并更新任务路径。 |

### 6.2 系列

<!-- docskit:table stack -->

| 经过的版本 | 项目特征与动作 |
| --- | --- |
| [6.2.0](./releases/6-2-0.md) | **自定义管理器或分组验证码**　补接口成员，按相邻格调整分隔符。 |
| [6.2.1](./releases/6-2-1.md) | **按索引定位分页按钮**　导航池变为九个容器，改按操作定位。 |
| [6.2.2](./releases/6-2-2.md) | **使用旧静态登记**　按 TypeMap 重建控件包。目标为本版时应用需 .NET 10。 |
| [6.2.3](./releases/6-2-3.md) | **自制日期模板**　更新单元格上下文、部件与范围事件。 |
| [6.2.4](./releases/6-2-4.md) | **原来关闭即提交时间**　配置确认和滚动选项。目标为本版时桌面可保留 .NET 8。 |
| [6.2.5](./releases/6-2-5.md) | **应用带旧控件扩展**　用匹配的注册组重建，复验窗口背景。 |
| [6.2.6](./releases/6-2-6.md) | **在 App.Initialize 注册**　将入口前移并检查启动屏交接。 |
| [6.2.7](./releases/6-2-7.md) | **捕获启动异常**　让异常处理覆盖平台初始化，确认全局资源优先级。 |
| [6.2.8](./releases/6-2-8.md) | **持久化窗口令牌**　区分 Kind 和 Key 两个旧序列。 |
| [6.2.9](./releases/6-2-9.md) | **引入普惠体**　明确引用所需字族，若目标达到 6.3.2 再采用新入口。 |
| [6.2.10](./releases/6-2-10.md) | **自定义动效与 Windows 材质**　移除 Actor，检查窗口合成优先级。 |
| [6.2.11](./releases/6-2-11.md) | **字段映射和悬浮按钮组**　启用源端写入，删除点击时的重复取反。 |
| [6.2.12](./releases/6-2-12.md) | **弹层后续操作和行选择**　等 `Closed` 后清理，选择触发按业务指定。 |
| [6.2.13](./releases/6-2-13.md) | **锁定 Avalonia 12.1.4**　升级至 12.1.5 或最终配套版本，枚举增加 Row。 |
| [6.2.14](./releases/6-2-14.md) | **自有骨架与图片模板**　标记微光块，处理描述和图标的读取类型。 |
| [6.2.15](./releases/6-2-15.md) | **实现 `IForm` 或自定义输入**　补字段校验重载，重新编译虚方法覆写。 |

### 6.3 系列

<!-- docskit:table stack -->

| 经过的版本 | 项目特征与动作 |
| --- | --- |
| [6.3.0](./releases/6-3-0.md) | **旧算法或主题 XML**　先备份主题和偏好，再登记语言与取值。 |
| [6.3.1](./releases/6-3-1.md) | **Flex 和 `WaveSpirit`**　迁移附加属性、交互开关与数值键。 |
| [6.3.2](./releases/6-3-2.md) | **间接依赖字体或自编译语言主题**　补字体包、类型键与启动清单。 |
| [6.3.3](./releases/6-3-3.md) | **局部主题或生成登记**　对齐到 12.2.1 或最终配套版本，处理适配诊断。 |
| [6.3.4](./releases/6-3-4.md) | **旧导航、按钮令牌**　替换导航宿主，按原版本还原整数键。 |
| [6.3.5](./releases/6-3-5.md) | **文件上传和集合视图**　改用只读队列和视图翻页，Browser 同步更新静态资源。 |

### 6.4 系列

<!-- docskit:table stack -->

| 经过的版本 | 项目特征与动作 |
| --- | --- |
| [6.4.0](./releases/6-4-0.md) | 迁移上传事件、日期范围和主题资源键，检查表单、页签和键盘交互。 |
| [6.4.1](./releases/6-4-1.md) | 重建注册代码与扩展，检查自定义部件路径和替换模板。 |
