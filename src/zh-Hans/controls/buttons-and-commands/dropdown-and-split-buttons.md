---
title: 下拉与分裂按钮
---

## 9.4 下拉与分裂按钮

一组操作需要先选一项时，用 `AtomUI.Desktop.Controls.DropdownButton`。已经有常用动作且仍想保留其他选择时，用 `SplitButton`，把常用动作绑定到主区命令，把其他操作放在右侧触发区打开的菜单里。

```xml
<atom:DropdownButton Content="更多操作" TriggerType="Click">
    <atom:DropdownButton.DropdownFlyout>
        <atom:MenuFlyout>
            <atom:MenuItem Header="预览订单" Command="{Binding Preview}" />
        </atom:MenuFlyout>
    </atom:DropdownButton.DropdownFlyout>
</atom:DropdownButton>

<atom:SplitButton Content="保存草稿" Command="{Binding Save}"
                  TriggerType="Click" Focusable="True">
    <atom:SplitButton.Flyout>
        <atom:MenuFlyout>
            <atom:MenuItem Header="另存副本" Command="{Binding SaveCopy}" />
        </atom:MenuFlyout>
    </atom:SplitButton.Flyout>
</atom:SplitButton>
```

`DropdownButton.DropdownFlyout` 使用 `MenuFlyout`。分裂按钮用 `Flyout` 声明右侧触发区内容，用 `Command` 和可选的 `CommandParameter` 描述主操作。主操作是否可执行取决于命令的 `CanExecute`。菜单项各自绑定独立命令。 [DropdownButton 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Desktop.Controls/DropdownButton/DropdownButton.cs) · [SplitButton 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs)

Browser 中弹层由窗口内的覆盖层承载。独立运行本例时，入口按 AtomUI Browser Gallery 的做法配置弹层宿主。桌面例可沿用标准的 AtomUI Window。 [Browser Gallery 宿主源码](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Toolkits.GalleryBase/Shell/GalleryBrowserShellView.cs)

在案例里分别操作 More actions、Save draft 主区和右侧菜单触发器。观察菜单打开时计数保持，执行主命令或选择菜单项各增加 1。示例为 SplitButton 设置 `Focusable="True"`。用 Tab 将焦点移到分裂按钮后，按 Enter 执行默认项，按 Alt+向下键或 F4 打开菜单，按 Esc 关闭并检查焦点。默认命令与菜单动作应该可以单独辨认和重复执行。

![更多操作和分裂按钮同屏，分裂按钮的主区与右侧触发区可区分](./images/dropdown-and-split-action.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="SplitButton_Actions" height="320" source="true" />
