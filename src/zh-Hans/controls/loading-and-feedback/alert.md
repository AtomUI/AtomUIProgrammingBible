---
title: 页内警告
---

## 21.4 页内警告

派送前必须先核对封签。把 `Alert` 放在 `ORD-1001` 附近，`Message` 概括风险，`Description` 给出下一步，`ExtraAction` 区域放可立即执行的操作。启用关闭后，`CloseIcon` 为空时模板也能提供图标，样式中的 `:has-close-icon` 只表示显式提供了图标。

```xml
<atom:Alert x:Name="Warning" Type="Warning" IsShowIcon="True" IsClosable="True"
            Message="Seal confirmation required"
            Description="Confirm the package seal before handing off ORD-1001."
            CloseRequest="DismissWarning">
    <atom:Alert.ExtraAction>
        <atom:Button Content="Show instructions" ButtonType="Link" Click="ShowInstructions" />
    </atom:Alert.ExtraAction>
</atom:Alert>
```

`Type` 支持 `Success`、`Info`、`Warning` 和 `Error`，并随主题改变语义颜色。开启 `IsClosable` 后，关闭按钮引发 `CloseRequest`，由应用决定何时隐藏，以及是否保留警告旁的说明和订单。示例只改变警告的可见性。

```csharp
private void DismissWarning(object? sender, EventArgs e)
{
    Warning.IsVisible = false;
    Restore.IsVisible = true;
}
```

![订单上方的页内警告显示说明、查看指令动作与关闭入口](./images/alert-action-and-dismiss.webp)

### 在线操作

点击 **Show instructions**，在警告下查看 Dock B 的封签说明。点击警告右上角关闭图标，警告收起，说明和订单继续可读。点击 **Restore warning** 恢复警告。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Alert_Actions" height="372" source="true" />
