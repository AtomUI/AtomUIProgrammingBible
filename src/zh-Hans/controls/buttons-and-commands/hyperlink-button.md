---
title: 链接按钮
---

## 9.3 链接按钮

从订单进入配送说明时，用 `AtomUI.Desktop.Controls.HyperLinkButton` 把目标写在可见文字里。外部文档地址交给 `NavigateUri`。若只切换工作台内的视图，用 `Command` 或 `Click` 打开目标页，导航成功后再标记已访问。

```xml
<atom:HyperLinkButton Content="打开 AtomUI 官网"
                      NavigateUri="https://www.atomui.net/" />
```

控件激活时先走按钮点击，再请所属 `TopLevel` 的 `Launcher` 打开 `NavigateUri`。只有启动调用报告成功时，控件才把 `IsVisited` 设为 `true`。如果仅导航到应用内面板，可以省略 `NavigateUri`，在导航成功后由应用决定访问状态。 [链接行为源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Buttons/AbstractHyperLinkButton.cs)

下方 Browser 案例的目标是当前预览里的 Delivery guide 面板。按 Tab 把焦点移到 Show delivery guide，再按 Enter，面板显示配送说明并保留链接的已访问状态。上面这段 HTTPS 地址示例的实际接收应用由宿主决定。在桌面查看系统默认浏览器交接时，检查实际目标地址及键盘路径。

![获得焦点并已经激活的配送说明链接，目标面板在下方打开](./images/hyperlink-button.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="HyperLinkButton_Activate" height="275" source="true" />
