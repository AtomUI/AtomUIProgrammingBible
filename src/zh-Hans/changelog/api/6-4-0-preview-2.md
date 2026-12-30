---
title: AtomUI 6.4.0-preview.2 · API 变更清单
---

[版本说明](../releases/6-4-0-preview-2.md) · [迁移指南](../guides/6-4-0-preview-2.md) · [原始 JSON](https://github.com/AtomUI/AtomUI/blob/v6.4.1/docs/releases/6.4.0-preview.2-api-breaks.json)

本页列出 preview.1 到 preview.2 的差异。从 6.3.5 升级时，请先核对 [preview.1 的清单](./6-4-0-preview-1.md)。

“需核对”表示要结合迁移指南检查用法。对照项为“未指定”或与旧成员同名时，请查阅所属主题，不能据此判断成员已删除或完全兼容。

## 从 6.4.0-preview.1 升级

5 个主题 · 3 项需核对 · 5 项验证

<!-- docskit:table stack -->

| 迁移主题 | 适用包或成员范围 | 验证重点 |
| --- | --- | --- |
| [裁剪和 NativeAOT 发布](../guides/6-4-0-preview-2.md#裁剪和-nativeaot-应用) | `AtomUI.Core` | 从发布目录检查控件注册与主题加载 |
| [生成代码的可空标注](../guides/6-4-0-preview-2.md#类库生成的公共-api) | `AtomUI.Generator` | 核对签名中的可空标注 |
| [图标与目录签名](../guides/6-4-0-preview-2.md#ant-design-图标签名) | `AtomUI.Icons.AntDesign` | 检查图标目录的可空标注 |
| [紧凑布局与自定义高度](../guides/6-4-0-preview-2.md#自定义高度与指针交互) | 3 个成员 | 紧凑高度下检查文字、标签与附加内容 |
| [页签关闭权限](../guides/6-4-0-preview-2.md#数据绑定页签的关闭权限) | `AtomUI.Desktop.Controls` | 批量关闭时保留受保护的页签 |

### 6.4.0-preview.1 的成员对照

<!-- docskit:table stack -->

| 主题 | 类型 | 旧成员 | 对照项 |
| --- | --- | --- | --- |
| 紧凑布局与自定义高度 | 需核对 | `M:AtomUI.Desktop.Controls.Window.OnResized(Avalonia.Controls.WindowResizedEventArgs)` | 未指定 |
| 紧凑布局与自定义高度 | 需核对 | `T:AtomUI.Desktop.Controls.ComboBox` | `T:AtomUI.Desktop.Controls.ComboBox` |
| 紧凑布局与自定义高度 | 需核对 | `T:AtomUI.Desktop.Controls.DataGrid` | `T:AtomUI.Desktop.Controls.DataGrid` |
