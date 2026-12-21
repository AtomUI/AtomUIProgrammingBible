---
title: 面包屑
---

## 10.3 面包屑

用 `AtomUI.Desktop.Controls.Breadcrumb` 显示订单详情所在的父级路径。路径来源是应用当前路由，例如从订单到发货再到 `ORD-1001`。父级能返回，末项只呈现当前位置。

```xml
<atom:Breadcrumb NavigateRequest="GoToAncestor">
    <atom:BreadcrumbItem Content="订单" NavigateContext="orders" />
    <atom:BreadcrumbItem Content="发货" NavigateContext="shipping" />
    <atom:BreadcrumbItem Content="ORD-1001" />
</atom:Breadcrumb>
```

`NavigateContext` 适合携带应用内部目的地。路由处理器从 `e.BreadcrumbItem.NavigateContext` 读取数据，确认路径仍有效后切到父级，并重新生成可见路径。有外部地址时也可设置 `NavigateUri`，它使用宿主的地址启动逻辑。示例由固定路径数组生成节点，只在当前位置之前设置内部导航数据，使末项无导航行为。 [Breadcrumb 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Breadcrumb/Breadcrumb.cs) · [BreadcrumbItem 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Breadcrumb/BreadcrumbItem.cs)

点击 Shipping，页面读数和路径末项都应切到 Shipping。此时点路径最后一项没有变化，可继续点击 Orders 返回。Open ORD-1001 恢复原来的三段路径。

![父级 Orders、Shipping 可返回，末项显示当前位置 ORD-1001](./images/breadcrumb-path.webp)

每个 `BreadcrumbItem` 可以单独指定模板。该项模板优先于容器的 `ItemTemplate`。只为当前页加特殊外观时，切换页面后清除旧项的本地模板，让它重新使用公共样式。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Breadcrumb_Path" height="285" source="true" />
