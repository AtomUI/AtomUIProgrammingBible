---
title: 附录 D　故障诊断
---

先记录首次失败的操作、预期值与实际值。保留项目文件、实际还原版本、目标框架、宿主、RID 和原错误输出。先用原始输入复现，再逐项改变一个条件。

## 按症状查找

| 症状 | 先查什么 | 修改与回验 |
| --- | --- | --- |
| 升级后出现 `AVLN2000`，提示无法解析属性 | 先看报错元素的完整类型。`Select` 使用 `IsSearchEnabled`，可编辑 `ComboBox` 仍使用 `IsFilterEnabled`。 | 按[迁移表](../changelog/releases/6-4-0-preview-1.md)检查旧成员及其所属类型。同步修正样式、绑定和代码隐藏，重新编译引用该视图的应用。 |
| AXAML 不能解析类型 | 查看第一条编译错误，检查根元素、命名空间和类型所在的程序集。 | 按[附录 B](./control-index.md)查当前类型名，核对 `xmlns:atom="https://atomui.net"`。编译含该控件的最小视图，再恢复原模板。 |
| 按钮正常，表格没有预期外观 | 确认引用了对应语言的 DataGrid 取值包。 | 同时调用 `UseDesktopDataGrid()` 与 `AddDesktopDataGrid()`。用同一数据源切换主题，核对表头与单元格。见 [20.1 基础表格](../controls/data-grid/basic.md)。 |
| 启动报告未启用设计语言 | 从 `Program.cs` 跟到实际执行的 `UseAtomUI` 回调。 | 在控件注册后启用一种设计语言，使用 [24.2 启用设计语言](../theming-and-localization/design-languages.md) 的配对入口。冷启动时无需先切换主题即可显示主窗口。 |
| 编辑后点取消仍改了原值 | 查双向绑定的目标对象及更新时机。 | 要支持取消时先复制草稿，保存成功后再写回。用相同名字分别执行直接绑定和草稿绑定，对照 [5.3 双向绑定](../fundamentals/properties-and-binding.md)。 |
| 组合框有内容但搜索为空 | 区分搜索文本、匹配字段、已选对象和业务键。 | 在 [12.5 组合框与选择器](../controls/selection/combo-box-and-select.md) 中用 `FilterValueSelector` 返回显示文字。树形数据还须保证目标节点已加载。输入 `dock` 后能找到两项，只有选择后才改变键。 |
| 局部主题影响错误区域 | 找到提供资源的祖先、当前语言，以及控件上优先级更高的本地值。 | 把 `ThemeConfigProvider` 放到实际目标子树上，分别打开区域内外的按钮与浮层。恢复设置时两组应再次一致。见 [25.3 局部主题](../theming-and-localization/tokens-and-scoped-theming.md)。 |
| 主题部件样式无效 | 核对该控件是否生成了对应的专用 Style，以及可选部件是否已创建。 | 从 [26.3 部件样式](../theming-and-localization/semantic-parts-and-templates.md) 的最小样式开始，只改一个可见属性，确认目标改变、相邻控件不变。自定义模板须保留约定部件。 |
| 弹层偏移或阴影被截断 | 记录放置目标、实际宿主、缩放、内容边界和祖先裁剪。 | 在原视口和原滚动位置重放。按 [7.3 弹层宿主](../fundamentals/control-tree-and-hosts.md) 选择宿主，靠屏幕边缘再测一次。确认可见区域可点击，关闭后焦点有归属。 |
| 取消上传后文件还在 | 查看 `UploadFile.Status` 和 `Files` 集合。 | `CancelAsync` 保留已取消项，需要移出列表时调用 `RemoveAsync`，用 `FileRemoved` 核对。见 [15.2 上传任务](../controls/file-upload/upload-tasks.md)。 |
| 打包后出现方框或字体变化 | 对照实际发布目录、字体包版本、注册顺序及缺字回退。 | 按 [28.1 字体注册与回退](../theming-and-localization/fonts-and-icons.md) 显式注册使用的字体。用同一行中英文在干净环境复验。 |
| 会话停止后仍有新文字 | 对照正在显示的会话、当前请求、取消令牌和迟到片段。 | 等待、读取及追加前均处理取消。切会话后给新请求独立身份，旧请求结束时不得清空新请求。见 [38.4 停止生成、失败与重试](../ai-support/conversation-ui.md)。 |

## 鼠标点进文本框，退格后仍提交旧值

先用鼠标点到名称文字，按 Command+A（Windows 使用 Ctrl+A），再按 Backspace。分别记录画布里的文字、`LineEdit.Text`、本轮校验结果和 `Submitted` 提供的值。浏览器隐藏输入元素清空并不能证明托管控件完成了删除。

预览版的 `LineEdit` 模板已把装饰容器设为不可聚焦。若自定义模板仍把焦点留在 `PART_AddOnDecoratedBox`，检查 `FocusManager.GetFocusedElement()` 和 `KeyDown` 的 `Source`，再对照原模板中装饰框和可交互附件的 `Focusable`。分别在[表单](../controls/forms/fields-and-layout.md)和[表格编辑器](../controls/data-grid/row-editing.md)中提交空名称并修正。

## 开发版正常，裁剪后启动或操作失败

在项目目录分别记录 SDK 和依赖，再对出问题的 RID 展开诊断。下例选用 macOS arm64。

```sh
dotnet --version
dotnet list package --include-transitive
dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishTrimmed=true -p:TrimmerSingleWarn=false
```

1. `IL2104` 汇总程序集中的警告。按展开后的成员和调用链定位影响范围。6.3.5 的 `IL2075` 若指向 `ListCollectionView.ItemType`，检查集合类型的接口信息需求，并在裁剪产物中复验排序与空集合新增首行。
2. 若缺少主题或翻译，比较开发目录和发布目录实际加载的控件包、取值包、语言目录及生成登记身份。更新旧扩展包，再用同一配置发布。
3. Browser 需要同时部署运行时、程序集、脚本和静态资源。确认初始化器没有缺失或重复加载，再用真实输入法组合与确认。检查 [35.3 发布资源](../extensions-and-deployment/deployment-and-trimming.md) 和 [36.2 6.x 系列升级](../extensions-and-deployment/migration-and-compatibility.md) 的版本边界。
