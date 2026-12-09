# BASE-03 按框架快照建立公开能力归属

| 字段 | 值 |
| --- | --- |
| 类型与负责方 | 共享。技术审校。 |
| 状态 | 完成 |
| 需求 | [R03](../requirements.md) |
| 前置产物 | [BASE-01](BASE-01.md) |

## 交付

核对BASE-01 所记框架快照中的共享控件、桌面控件、DataGrid、ColorPicker、Extras、图标、弹层与消息入口。逐项记录包、公开类型、适用宿主、唯一主讲节和验证入口。由各章作者补充场景并供附录 A、B 消费。快照盘点发现定稿尚未归属的可用能力时，先找现有主讲节，涉及目录变更则按审定流程处理。

## 验收

从该 SHA 的包与公开类型清单及 Gallery 双向抽查。重复出现的控件选唯一主讲节。DataGrid 主讲为 20.1，其余主题节按读者任务回链。用同一快照的公开类型清单对账[控件参考覆盖表](../control-media-coverage.md)，补上当前可见控件对应的图或对照场景。如需改定稿目录，仅相关未决项进入评审。

## 证据

### 2026-12-09 · 控件归属交付

- **通过 R03。** 用 [BASE-01](BASE-01.md) 的 `59522218987fe677789e324a05945b19e792b6c7` 核对 [公开控件与用法归属](../public-control-inventory.md)。在 macOS arm64、SDK `11.0.100` 上，对桌面主包和 Ant Design 取值构建复用 BASE-01 结果。DataGrid、ColorPicker、Extras 分别按同一 Release `net10.0` 配置执行 `dotnet build`，三项均退出 0，各 0 警告、0 错误。
- **程序集与主讲节。** 临时 .NET 文件程序经 `Assembly.GetExportedTypes()` 读取 Release `net10.0` 的 Core、Controls.Shared、Controls、Desktop.Controls、DataGrid、ColorPicker、Extras、Icons.AntDesign 八个实际程序集。逐个校验 `AssemblyInformationalVersion` 与完整框架 SHA 一致。定稿 90 节的 154 个标识都能解析，结合补充类型，284 个名称有唯一主讲节，涵盖图标包之外 241 个具体公开控件。`DataGrid` 主讲为 20.1，`Form` 主讲为 16.1。图标字形共用 17.3 的检索与示例入口。
- **抽查与媒体。** 可选包、图标、消息和通知的代表 Gallery 页面在该 SHA 中可读。Extras 的公开注册在 Desktop 和 Browser 的 Gallery 配置中均可定位。补充应用类型和可观察状态已挂到[配图判据](../control-media-coverage.md#本轮快照补充判据)。相关图、脚本运行及平台结论由相应章卡和平台卡验收。
