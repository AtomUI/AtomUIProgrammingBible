# AtomUI 6.3.5 Browser 表单全选后按退格仍提交旧值

2026-12-12 · 第 16 章 `Form_Basics` · 交接给 AtomUI 输入控件维护者

**问题归属为 AtomUI 输入框模板。** 鼠标点击文字时，内部装饰框获得键盘焦点。全选和退格都没有交给编辑器执行，导致原值通过必填校验并被提交。独立的 `LineEdit`、`SearchEdit` 和 `TextArea` 也能复现。相同 Avalonia 版本下的原生 `TextBox` 对照正常。

**当前状态**　AtomUI 仓库的 `release/6.0` 分支已有未提交的模板修正，基线为 `4f4c7fb5b`。本地验证包已通过原场景。NuGet 正式包 6.3.5 仍含原问题。当前手册示例为兼容该包加了局部样式，直接运行会掩盖原故障。

## 复现路径

| 项目 | 已验证条件 |
| --- | --- |
| 工程 | `AtomUIManualExamples/entries/controls/forms/basics/`，入口为 `MainView.axaml` 与 `MainView.axaml.cs` |
| 宿主 | macOS arm64、无头 Chromium 158、640 × 450、缩放 1 倍 |
| 依赖 | AtomUI 6.3.5、Avalonia.Browser 12.2.1、Ant Design、Alibaba Sans 6.3.2 |
| 构建 | .NET SDK 11.0.100、`wasm-tools-net10`、`net10.0-browser`、单线程 Release 裁剪发布 |
| 数据 | 订单 `ORD-1001`，名称 `Office supplies`，备注 `Check quantities`。名称必填，最多 24 个字符，提交时校验 |

**复现原问题和验收框架修复时，两轮都要排除示例的局部兼容样式。** 在复现用的 `MainView.axaml` 中暂时移除 `UserControl.Styles` 下匹配 `atom|LineEdit:not(:disabled) /template/ :is(Control)#PART_AddOnDecoratedBox` 的规则。保留两个输入框、初值、校验、提交和重置逻辑。完成对照后恢复正式包示例原有规则。

在案例目录用正式包建立失败基线。启动静态服务器后打开 [本地示例](http://127.0.0.1:8080/)。

```sh
dotnet restore --locked-mode
dotnet publish -c Release --no-restore
python3 -m http.server 8080 --bind 127.0.0.1 --directory bin/Release/net10.0-browser/publish/wwwroot
```

1. 重新打开示例，确认结果区显示 `No submission yet.`。
2. **用鼠标点击 Order name 中的文字**。原始点击位置为画布内 `(111, 148)`。直接调用 `Focus()` 或用 Tab 进入可能改变焦点归属。
3. 按 Command+A，松开组合键，再按 Backspace。不要点击清除按钮或直接写入 `Text`。
4. 点击 Submit，原始点击位置为画布内 `(101, 289)`。查看名称框、验证提示和底部提交结果。

| 观察点 | 6.3.5 原始结果 | 修复后预期及本地实测 |
| --- | --- | --- |
| 点击后 | 指针命中 `PART_TextPresenter`，焦点在 `AddOnDecoratedBox#PART_AddOnDecoratedBox` | 焦点在 `LineEdit#OrderName`，焦点边框可见 |
| 全选后 | 浏览器输入元素的选区为 0–15，托管编辑器仍为 6–6 | 托管编辑器的选区为 0–15 |
| 退格后 | DOM 值为空，画布仍显示旧文字，`LineEdit.Text` 仍为 `Office supplies` | 画布和编辑器文本均为空，选区为 0–0 |
| 提交后 | 触发 `Submitted`，`e.Values["name"]` 仍为 `Office supplies` | 触发 `SubmitFailed`，字段为空，显示 `Enter an order name.`，名称框重新获得焦点，尚无成功快照 |

## 归因证据

- 在原表单记录焦点、隧道与冒泡阶段的 `KeyDown`。全选和退格均到达托管层，`e.Source` 指向装饰框，冒泡结束时 `Handled=False`。退格后的浏览器默认编辑只改变了隐藏输入元素。
- 在同一表单点击名称后先按 Shift+Tab，把焦点从装饰框移回 `LineEdit`。重复全选、退格和提交，两次按键均由编辑器处理，必填校验正确失败。这个步骤仅用于定位。
- 脱离表单的三个 AtomUI 输入控件均失败。在同一 Browser 宿主中以原生 Avalonia `TextBox` 和 Fluent 主题对照，关闭 AtomUI 输入桥后，两次按键均被处理，文本清空。
- 保留 AtomUI 输入桥和表单处理逻辑，只改三个模板的装饰框焦点属性，四个失败场景均通过。记录字段值时应在表单通知完成后或提交校验时读取，避免把按键回调内的瞬时值当成提交结果。

## AtomUI 修复位置

以下路径均相对 AtomUI 仓库。工作区已有对应修改，可先用 `git diff -- src/AtomUI.Desktop.Controls/Input/Themes` 查看。

| 文件 | 核对内容 |
| --- | --- |
| `src/AtomUI.Desktop.Controls/Input/Themes/LineEditTheme.axaml:35` | `AddOnDecoratedBox` 的 `Focusable` 从 `True` 改为 `False` |
| `src/AtomUI.Desktop.Controls/Input/Themes/SearchEditTheme.axaml:40` | `SearchEditDecoratedBox` 同样取消装饰框聚焦 |
| `src/AtomUI.Desktop.Controls/Input/Themes/TextAreaTheme.axaml:44` | `TextAreaDecoratedBox` 同样取消装饰框聚焦，保留 `IsTabStop="False"` |
| `src/AtomUI.Controls/Input/AbstractTextInput.Editing.cs:203` | 保留 `OnKeyDown` 的事件来源检查，防止附件按钮的按键误改正文 |

`IsTabStop=False` 只影响键盘导航，鼠标仍可能让装饰框获得焦点。装饰框可通过 `:input-focus-within` 显示焦点样式。点击文字或内边距应让编辑器获得焦点，交互附件仍应独立处理按键。无需修改 Avalonia、浏览器输入桥或表单取值逻辑。

## 验收与发布衔接

1. 用隔离的本地包缓存构建修复版，保持 Avalonia、主题、生成工具和宿主配置一致。确认消费端加载了修复后的 `AtomUI.Desktop.Controls`，不要覆盖正式包缓存。以无局部样式的原表单重放上述步骤。
2. 检查名称为空和输入 25 个字符的两种失败。将名称、备注分别改为 `Office supplies (rush)`、`Ready for review` 并成功提交。再次删除名称并提交应保留上次成功快照。Reset 恢复初始值。
3. 复验独立输入框、内边距点击、局部退格、Delete、选区替换、输入法单次提交、搜索回车和附件按键隔离。确认名称与备注之间的 Tab、Shift+Tab 顺序正常。
4. 含修复的正式包发布后，更新 `Form_Basics` 的引用和锁文件，移除局部兼容样式，再用发布物复验。当前已完成本地框架验证及锁定 6.3.5 的示例明暗主题验证，尚未发布新版框架包。

关联材料见[第 16 章任务卡](tasks/CH-16.md)、[字段校验](../../../src/zh-Hans/controls/forms/validation.md)和[提交与重置](../../../src/zh-Hans/controls/forms/submit-and-reset.md)。
