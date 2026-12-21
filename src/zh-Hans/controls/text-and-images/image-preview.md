---
title: 图片预览
---

## 17.5 图片预览

用 `ImagePreviewer` 为一张封面提供放大入口，用 `ImageGroupPreviewer` 给多张封面提供跳转到对应图片的入口。两者都通过 `ItemsSource` 取得可预览的条目。单封面也可关联多项。样例把一张正面图交给单封面，把正面和侧面图交给图组。

```xml
<atom:ImagePreviewer x:Name="Single" CoverWidth="166" CoverHeight="108"
                     IsWheelZoomEnabled="True" />
<atom:ImageGroupPreviewer x:Name="Group" CoverWidth="166" CoverHeight="108"
                          IsWheelZoomEnabled="True" />
```

在代码隐藏中用 `using AtomUI.Controls;` 引入 `ImagePreviewItem` 和 `ImageSwitchMode`。为每个 `ImagePreviewItem` 提供图源和标题。图源支持 `AsyncImage` 所用的 `ImageSource`。如果缩略图和原图由不同地址提供，在条目上设置 `ThumbnailSource`。

```csharp
var front = new ImagePreviewItem(new AssetImageSource(frontUri)) { Title = "Parcel front" };
var side = new ImagePreviewItem(new AssetImageSource(sideUri)) { Title = "Parcel side" };
Single.ItemsSource = new[] { front };
Group.ItemsSource = new[] { front, side };
```

`CurrentIndex` 从 0 开始，表示当前预览项。用 `IsCurrentLoading`、`IsCurrentLoaded`、`IsCurrentFailed` 区分当前大图的状态。缩略图可见时大图仍可能在加载。`IsCoverMaskEnabled` 只决定封面遮罩。应用也可以先指定索引，再调用 `OpenDialog()`。在支持原生窗口的宿主中预览使用独立窗口，可设置 `IsDialogModal` 和 `IsDialogTopmost`。Browser 使用覆盖层，示例沿用 Browser Gallery 的 `VisualLayerManager` 弹出层设置。在 macOS 的模态预览里核对窗口所有者和置顶状态。程序控制关闭时，将预览控件的 `IsOpen` 设为 `false`，等关闭完成再检查焦点。具体步骤见[平台与宿主](../../appendices/platforms-and-hosts.md)。

### 在线操作

1. 点击单张封面，在预览工具栏点击放大，也可用滚轮缩放。查看图像放大后的细节。
2. 按 Esc 或点击关闭按钮，回到封面。
3. 点击图组第一张封面，通过下一张按钮切换到侧面图，再用上一张按钮返回。关闭后可以从第二张封面直接进入侧面图。

![单张包裹图已放大，预览中的缩放和关闭入口仍可用](./images/image-preview-zoom.webp)

![图组切换到包裹侧面，预览保留上一张和下一张的入口](./images/image-preview-group.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ImagePreviewer_Zoom" height="535" source="true" />
