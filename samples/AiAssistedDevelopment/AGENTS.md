# 发货核对单示例

此工程使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 与 `net10.0`。修改控件前先从项目文件和实际还原结果核对版本，再查同版 AgentDocs 的控件页。若没有同版知识包，直接以 [v6.4.0-preview.1 声明](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/ProgressBar/AbstractProgressBar.cs)为准。下面的 6.3.3 资料仅供演练版本检查。对继承属性保留声明类型，必要时到相同发行标签核对属性注册。

- 版本索引：https://raw.githubusercontent.com/AtomUI/AtomUI.AgentDocs/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3/llms.txt
- 进度条资料：https://github.com/AtomUI/AtomUI.AgentDocs/blob/50e29147a4bde295d874e65ebe3209e138ce27c1/AtomUI/6.3.3/controls/progress-bar/index-en.md

用 `UpdateChecklist()` 同步进度值、计数和按钮状态。保留手工勾选、核对下一项和重置三个入口。从本目录编译运行，检查初始 0 / 3，核对下一项后递增，全部完成时禁用下一项，以及重置后恢复初始状态。
