---
title: 图标
---

## 17.3 图标

把同一个搜索符号放到工具栏和输入框时，可以共用一份 `IconTemplate`。每个位置创建自己的图标实例，避免把一个控件同时挂到两个父元素上。下面使用 `AtomUI.Icons.AntDesign` 的 `SearchOutlined`，将三种入口的颜色和尺寸设为相同值。

| 入口 | 用法 |
| --- | --- |
| 具体图标类型 | 在 AXAML 中放入由 `AntDesignIcon` 派生的 `SearchOutlined`，可设置尺寸和 `StrokeBrush`。 |
| `IconPresenter` | 接收一个 `PathIcon` 实例，以 presenter 的尺寸和 `IconBrush` 呈现。用 `AntDesignIconProvider` 按名创建实例。 |
| `IconTemplatePresenter` | 从 `IconTemplate` 创建图标实例。多个位置可以引用同一模板资源，各自获得一个图标。 |

在视图根元素声明 `xmlns:antdicons="https://atomui.net/icons/antdesign"`。先把模板放到 `UserControl.Resources`。

```xml
<atom:IconTemplate x:Key="SearchGlyph">
    <antdicons:SearchOutlined />
</atom:IconTemplate>
```

再把三个图标放到布局中。下面使用共享的 `ColorPrimary`，对应颜色会随主题取值。

```xml
<antdicons:SearchOutlined Width="24" Height="24"
                          StrokeBrush="{atom:SharedTokenResource ColorPrimary}" />
<atom:IconPresenter Width="24" Height="24"
                    Icon="{antdicons:AntDesignIconProvider SearchOutlined}"
                    IconBrush="{atom:SharedTokenResource ColorPrimary}" />
<atom:IconTemplatePresenter Width="24" Height="24"
                            IconTemplate="{StaticResource SearchGlyph}"
                            IconBrush="{atom:SharedTokenResource ColorPrimary}" />
```

![同一个搜索图标通过具体类型、IconPresenter 和模板呈现，三者大小和颜色一致](./images/icon-rendering.webp)

### 在线操作

点击 **Change size** 在 24 与 40 DIP 之间切换，观察三个图标同时改变尺寸。把图标放进只有图形的按钮时，在按钮上设置可访问名称。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Icon_Presentation" height="320" source="true" />
