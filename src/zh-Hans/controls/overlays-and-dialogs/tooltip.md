---
title: 工具提示
---

## 22.1 工具提示

给 **Seal help** 补充封签核对方法。在按钮上设置 `ToolTip.Tip`，通过 `Placement` 选边。本例悬停 400 毫秒后显示提示，离开时关闭。延迟不能为负。禁用按钮仍需要解释时用 `ToolTip.IsShownWhenDisabled`，也要为键盘用户提供可达的说明。

```xml
<atom:Button x:Name="SealHelp" Content="Seal help"
             atom:ToolTip.Tip="Compare the seal code with the manifest."
             atom:ToolTip.Placement="Right" atom:ToolTip.ShowDelay="400"
             atom:ToolTip.IsUseOverlayHost="True"
             GotFocus="ShowKeyboardTip" LostFocus="HideKeyboardTip" />
```

如果键盘用户也需要同一说明，示例在 Tab 聚焦时调用 `ToolTip.SetIsOpen(SealHelp, true)`，失焦时设为 `false`。悬停仍由工具提示服务处理。把必要的操作文字保留在按钮、表单或正文中，工具提示可作为解释入口。

Browser 示例通过覆盖层显示提示，`VisualLayerManager` 为当前视图提供弹出层。原生工具提示窗口的裁剪和贴近屏幕边缘的布局走桌面宿主验收。

![Seal help 按钮右侧显示封签核对说明，箭头指向按钮](./images/tooltip-anchor.webp)

### 在线操作

将指针停在 **Seal help** 上，等待右侧提示出现，然后移开。也可以按 Tab 聚焦该按钮观察提示，再按 Tab 移到 **Next control** 并确认提示消失。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ToolTip_Trigger" height="325" source="true" />

在 macOS 上使用原生窗口时，还要把触发控件移到屏幕边缘，检查提示在可用区域内重新定位。见[平台与宿主](../../appendices/platforms-and-hosts.md)。
