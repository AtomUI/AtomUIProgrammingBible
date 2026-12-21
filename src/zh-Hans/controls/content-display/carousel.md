---
title: 轮播
---

## 18.7 轮播

把打单和交接说明分别放进 `CarouselPage`。`Carousel.SelectedIndex` 从 0 开始，读取业务对象时优先看 `SelectedItem`。自定义过渡可用 `PageTransitionOverride`。替换模板时保留 `PART_ItemsPresenter`，按 `IsPreviousButtonVisible` 和 `IsNextButtonVisible` 控制两端按钮。

`CarouselNavButton` 是上一页和下一页按钮使用的图标按钮类型。检查边界行为时，从第一页后退、从末页前进，分别记录当前页与指示器，核对循环设置。

```xml
<atom:Carousel x:Name="Slides" Height="200" IsShowNavButtons="True"
               IsInfinite="True" IsSwipeEnabled="True"
               AutoPlaySpeed="0:0:2" IsShowTransitionProgress="True">
    <atom:CarouselPage>Print the label and confirm the seal.</atom:CarouselPage>
    <atom:CarouselPage>Hand off the parcel at Dock B.</atom:CarouselPage>
</atom:Carousel>
```

按钮和分页指示之外，应用可调用 `Next()`、`Previous()` 或设置 `SelectedIndex`。开启 `IsInfinite` 后，末页继续前进可回到首页。通过 `IsAutoPlay` 启用自动轮播，`AutoPlaySpeed` 指定间隔。示例允许按住页面内容进入拖动交互，自动轮播在这一期间暂停，释放后恢复。

![轮播显示 Loading dock 页，左右箭头和当前页指示均可见](./images/carousel-active-slide.webp)

### 在线操作

点击下一页箭头，核对内容和分页指示同时变化，再用上一页返回。勾选 **Enable autoplay**，观察自动切页。按住页面中部超过两秒，观察当前页保持；松开后观察轮播恢复。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Carousel_Navigation" height="420" source="true" />
