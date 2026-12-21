---
title: 语义部件与模板
---

订单工作台有两个 **Review order** 按钮。一个需要加粗并改成紫色，另一个继续作为参照。对照沿用 [9.1 按钮](../controls/buttons-and-commands/button.md) 的内容部件示例，再切换 Ant Design、Shadcn 和应用自定义模板，观察同一条部件样式在哪里生效。示例使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 和 Alibaba Sans 6.3.2。

## 26.1 定制方式

| 要改什么 | 选用的入口 | 订单工作台示例 |
| --- | --- | --- |
| 一个实例的内容或行为 | 控件的公开属性 | 用 `Content`、`Command` 和 `ButtonType` 设置文案、操作和按钮类型。 |
| 应用或子树的设计值 | Token 与主题配置 | 用品牌种子让同一子树中的主色和相关状态一起更新。 |
| 控件中的一个公开区域 | 专用语义部件 Style | 只让标记过的按钮改变内容文字，继续使用当前设计语言的边框、间距与行为。 |
| 控件视觉树的结构 | `ControlTheme` 与 `ControlTemplate` | 需要自行组织按钮边框和内容区时，给目标按钮指定一份可复用的主题。 |

先确定改动落在哪一层。例如要改变所有主按钮的品牌色，应从主题取值入手；只想突出一个按钮的文字，则给这个实例加业务 class，再应用部件 Style。 [令牌与局部主题](./tokens-and-scoped-theming.md)

## 26.2 部件契约

虚线按钮和普通按钮都使用 `AtomUI.Button.Template`，虚线效果用 `Variant="Dashed"`。自定义图标状态颜色时设置 `IconBrush`。切换变体后应再检查图标、文字和等待状态。

`Button` 公开 `content` 和 `icon` 两个部件。内容部件的契约类型为 `ContentPresenter`，在默认 Ant Design 模板和 Shadcn 专用模板中都由 `semantic-content` 标记。两个模板可以有不同的外框和布局，同一条 `ButtonContentStyle` 仍命中当前实例实际使用的内容部件。

| 部件 | 专用 Style | 适用范围 |
| --- | --- | --- |
| `content` | `ButtonContentStyle` | 内容呈现区。设置其前景色或字重，需由呈现出来的内容消费这些属性。 |
| `icon` | `ButtonIconStyle` | 通用 `Control` 契约，可命中多个标记节点。按钮图标与加载指示符各有自己的呈现节点。 |
| `root` | 外层普通 Style 的 Setter | 控件本身。需要改按钮的 `Padding` 等根属性时，直接在外层 Style 声明。 |

排查样式时，先确认目标控件、业务 class 和当前模板。开发工具可以从 `IThemeManager.SemanticParts` 用 `TryGetControl(typeof(Button), out var descriptor)` 查询公开部件、契约类型与专用 Style。运行时仍由 Avalonia 样式系统匹配当前模板和宿主中的实际节点。

## 26.3 部件样式

点击 **Toggle content style**。左侧文字变成紫色并加粗，右侧继续使用当前语言的默认样式。切到 **Shadcn** 再观察，左侧内容定制仍然生效。点击 **Open confirmation**，确认浮层使用淡紫色表面；在浮层内取消或确认一次，可核对样式变更后的操作结果。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Theme_SemanticParts" height="450" source="true" />

![订单工作台中的两个 Review order 按钮，左侧内容部件应用紫色粗体，右侧相邻按钮保持 Ant Design 默认内容样式。](./images/button-content-part.webp)

*同一 Ant Design 模板下的内容部件对照。左侧按钮匹配业务 class，右侧作为原样参照。*

把专用 Style 放在带控件类型和业务 class 的外层 Style 里。这段 AXAML 可放进当前视图的 `UserControl.Styles`，`atom` 命名空间为 `https://atomui.net`。

```xml
<Style Selector="atom|Button.review-label">
    <atom:ButtonContentStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="Foreground" Value="#7544C6" />
        <Setter Property="FontWeight" Value="Bold" />
    </atom:ButtonContentStyle>
</Style>
```

只给目标实例添加 `Classes="review-label"`。外层选择器决定哪些按钮及哪些状态参与匹配，内层专用 Style 封装到部件的路由。`x:SetterTargetType` 为编译器解析部件的 Setter。若效果只应在悬停时出现，可将外层选择器收窄为 `atom|Button.review-label:pointerover`。

确认浮层也使用相同的分工。给 `PopupConfirm` 实例添加 `Classes="review-confirmation"`，样式作用于打开时创建的 `popup.container`。在真实呈现模式下打开再检查屏幕上的框体。

```xml
<Style Selector="atom|PopupConfirm.review-confirmation">
    <atom:PopupConfirmPopupContainerStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#F3EDFF" />
        <Setter Property="BorderBrush" Value="#7544C6" />
        <Setter Property="BorderThickness" Value="1" />
        <Setter Property="Padding" Value="16" />
    </atom:PopupConfirmPopupContainerStyle>
</Style>
```

## 26.4 替换模板

点击 **Toggle template**，示例向左侧已有按钮设置一份自定义 `ControlTheme`。替换的模板仍需有可达的 `ContentPresenter`，并在该节点保留 `Classes.semantic-content="True"`。这让 `ButtonContentStyle` 能命中新的内容部件。下面展示该主题的边框、内容和状态连接。

```xml
<ControlTheme x:Key="ReviewButtonTheme" TargetType="atom:Button">
    <Setter Property="Background" Value="{atom:SharedTokenResource ColorBgContainer}" />
    <Setter Property="BorderBrush" Value="{atom:SharedTokenResource ColorBorder}" />
    <Setter Property="Template">
        <ControlTemplate>
            <Border Background="{TemplateBinding Background}"
                    BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="1"
                    CornerRadius="8">
                <ContentPresenter Name="PART_ContentPresenter"
                                  Classes.semantic-content="True"
                                  Content="{TemplateBinding Content}"
                                  ContentTemplate="{TemplateBinding ContentTemplate}"
                                  HorizontalContentAlignment="Center"
                                  Padding="12,6" RecognizesAccessKey="True" />
            </Border>
        </ControlTemplate>
    </Setter>
    <Style Selector="^:focus-visible">
        <Setter Property="BorderBrush" Value="{atom:SharedTokenResource ColorPrimary}" />
    </Style>
    <Style Selector="^:disabled">
        <Setter Property="Opacity" Value="0.45" />
    </Style>
</ControlTheme>
```

将主题放进视图的资源，再用 `Theme="{StaticResource ReviewButtonTheme}"` 应用到目标 `atom:Button`。这里的 `PART_ContentPresenter` 用于 Avalonia 的内容呈现，AtomUI 的专用 Style 另通过语义标记命中。同一个按钮继续持有 `Command`、`CommandParameter` 和 `AutomationProperties.Name`；模板负责呈现内容和交互状态。示例的完整主题还提供悬停和按下反馈。若实际按钮使用图标或加载状态，也要保留对应部件与反馈。

用 Tab 聚焦目标按钮，确认键盘焦点可见，并用空格触发同一命令。再记录相邻按钮的表现、禁用时的交互，以及自动化节点返回的名称。若替换后仍显示文案但失去紫色样式，检查实际模板里承载文字的节点类型与 `semantic-content` 标记，并确认外层选择器仍匹配这个按钮。
