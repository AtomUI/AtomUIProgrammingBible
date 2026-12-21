---
title: 框架原理
---

打开 `samples/FrameworkPrinciples`，用同一组订单对照四种行为。先确认控件能启动并取得主题，再检查属性写回、滚动接力和抽屉边界。每次只改一个条件，比较运行结果。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 `net10.0`。

| 遇到的问题 | 从哪里读 |
| --- | --- |
| 应用能启动，控件主题在哪里登记？ | [启动与注册](./startup-and-registration.md) |
| 清除本地值后会显示什么，为什么取消编辑仍改了记录？ | [属性与绑定](./properties-and-binding.md) |
| 滚轮为什么有时滚动列表，有时滚动整页？ | [布局与输入](./layout-and-input.md) |
| 同一个抽屉怎样覆盖不同区域，页面移除时该释放什么？ | [控件树与宿主](./control-tree-and-hosts.md) |
