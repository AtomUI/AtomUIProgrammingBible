---
title: 二维码与水印
---

## 17.7 二维码与水印

`QRCode` 把订单编号变成可扫描的数据。附加属性 `Watermark.Glyph` 给目标区域铺设重复标识。可以将两者放在同一视图中，分别绑定内容和覆盖区域。

### 编码订单编号

将 `QRCode.Value` 绑定到订单号。示例用白色背景留出空白边缘，并设置 `CornerRadius="0"` 保留定位图案的直角。改变输入后，二维码会按新值重绘。用 `CodeBrush` 设码元画刷，`Size` 调整图案尺寸，用 `EccLevel` 选择纠错级别。嵌入标志时用 `IconBackground` 设置底色，清除 `IconSize` 可恢复自动尺寸，从 `EffectiveIconSize` 读取实际结果。增加纠错冗余会使同一内容可能需要更多码元，最终展示应以实际扫码结果为准。

```xml
<atom:LineEdit x:Name="OrderNumber" Text="ORD-1001" />
<Border Background="White" Padding="24" HorizontalAlignment="Left">
    <atom:QRCode Value="{Binding #OrderNumber.Text}" Size="126"
                 CodeBrush="Black" CornerRadius="0" IsBordered="False" />
</Border>
```

业务可以通过 `Status` 显示过期、加载中或已扫码的遮罩。收到 `RefreshRequested` 后，由应用重新取得业务值并更新状态。

### 为局部区域设置水印

将水印附到打印草稿的容器，水印图案随该区域重排。用 `TextGlyph` 设置字样、字体、旋转角和透明度，或用 `ImageGlyph.Source` 提供图像。水印装饰层允许指针输入传给原界面。

```csharp
Watermark.SetGlyph(Draft, new TextGlyph
{
    Text = "DRAFT",
    FontFamily = AlibabaSansFontConstants.FontFamily,
    Rotate = -20,
    Opacity = 0.23
});
```

![订单编号生成一个独立二维码，DRAFT 水印只铺在下方草稿容器内](./images/qr-and-watermark.webp)

### 在线操作

把 `ORD-1001` 改为 `ORD-1002`，查看二维码重绘并用扫码工具核对内容。点击 **Resize region**，水印覆盖区域增宽，旁边的内容和上方二维码保持可读。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="QrAndWatermark_Render" height="590" source="true" />
