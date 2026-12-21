---
title: 头像
---

## 17.6 头像

在订单页显示审核人时，用 `Avatar` 显示图片、姓名首字母或用户图标。多个审核人可以用 `AvatarGroup` 排成一行，并把超出数量上限的成员折叠进浮层。

头像加载 `Source` 时可先显示 `Text` 或 `Icon`。将 `FallbackSource` 指向备用头像可在主图失败时加载另一张图；没有可显示的图像时，控件保留文本或图标占位。若同时提供文本和图标，占位优先使用文本。

```xml
<atom:Avatar Size="48" Text="MS" Source="avares://MyApp/Assets/reviewer.png" />
<atom:Avatar Size="48" Text="LC" />
<atom:Avatar Size="48" Icon="{antdicons:AntDesignIconProvider UserOutlined}" />
```

把 `MyApp` 换成应用实际的程序集名。`Size` 直接指定直径或边长，设置它不会改写 `SizeType`，用 `Shape` 选择圆形或方形。组内尺寸和形状由 `AvatarGroup` 统一控制。`MaxVisibleCount` 限制可见数量，`OverflowBackground` 和 `OverflowForeground` 只影响溢出入口。点开浮层再核对隐藏成员。

```xml
<atom:AvatarGroup Size="40" MaxVisibleCount="2" OverflowTrigger="Click">
    <atom:Avatar Text="LC" />
    <atom:Avatar Text="MS" />
    <atom:Avatar Text="AJ" />
    <atom:Avatar Text="DK" />
</atom:AvatarGroup>
```

两位成员直接显示，另外两位收在 `+2` 入口中。省略 `MaxVisibleCount` 时会显示所有成员。

![图像、首字母、图标和缺图回退并列显示，头像组展开两位折叠成员](./images/avatar-types-and-group.webp)

### 在线操作

核对第一项显示内嵌图片，第四项请求缺失资源后仍显示 `MS`。点击 **+2** 查看折叠成员 `AJ` 与 `DK`。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Avatar_Variants" height="365" source="true" />
