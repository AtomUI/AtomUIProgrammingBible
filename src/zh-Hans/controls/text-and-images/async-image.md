---
title: 异步图像
---

## 17.4 异步图像

在固定的图像区加载包裹正面图。加载过程中换成侧面图，先前的响应即使晚到也不应覆盖当前图片。`AsyncImage.IsImageLoading`、`IsImageLoaded` 和 `IsImageLoadFailed` 分别适合绑定等待、成功和失败界面。只有失败时才给读者重试入口。

```xml
<atom:AsyncImage x:Name="Preview" Height="245" Stretch="Uniform">
    <atom:AsyncImage.LoadingContent>
        <TextBlock Text="Loading parcel image..." HorizontalAlignment="Center" VerticalAlignment="Center" />
    </atom:AsyncImage.LoadingContent>
    <atom:AsyncImage.ErrorContent>
        <TextBlock Text="Parcel image could not be decoded." HorizontalAlignment="Center" VerticalAlignment="Center" />
    </atom:AsyncImage.ErrorContent>
</atom:AsyncImage>
```

`Source` 接收 `ImageSource`。使用 `avares://` 指向内嵌资源，使用 HTTP 或 HTTPS 指向远程图源，也可以在代码中提供本地字节或流。示例使用两张随项目编译的合成图片。在 `MainView.axaml.cs` 中导入 `AtomUI.Controls` 和 `Avalonia.Platform`，将 `FrontUri` 指向内嵌的正面图。以下代码用流模拟等待，并将取消令牌传给延迟操作。流工厂每次返回新的可读流。

```csharp
Preview.Source = new StreamImageSource(async cancellationToken =>
{
    await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);
    return AssetLoader.Open(FrontUri);
});
```

| 应用需要观察的结果 | 接口 |
| --- | --- |
| 等待、成功、失败或没有图源 | 读取 `LoadState`，分别对应 `Loading`、`Loaded`、`Failed`、`Idle`。 |
| 加载成功或失败的详情 | 处理 `ImageOpened`、`ImageFailed`，失败原因也可从 `LoadError` 读取。 |
| 主图失败时显示备用图片 | 设置 `FallbackSource`。备用图成功时为 `Loaded`，通过 `ImageOpenedEventArgs.IsFallback` 识别。 |
| 重试或换图 | 用 `Reload()` 重试当前来源，或赋予 `Source` 新的值。 |

![延迟流尚未完成时，图像区显示加载提示](./images/async-image-loading.webp)

![解码无效数据后，同一图像区显示失败原因和重试入口](./images/async-image-failed.webp)

### 在线操作

1. 等待初始正面图显示。点击 **Load slowly**，观察 4 秒等待过程，再看正面图恢复。
2. 点击 **Fail decoding**，观察错误。点击 **Retry**，同一份无效数据再次失败。
3. 再点 **Load slowly**，等待期间点击 **Load side**。侧面图加载后，等到原延迟结束并核对当前图仍是侧面。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="AsyncImage_Load" height="445" source="true" />
