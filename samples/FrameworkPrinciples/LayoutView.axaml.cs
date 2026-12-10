using AtomUI.Controls.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Interactivity;

namespace FrameworkPrinciples;

public sealed partial class LayoutView : UserControl
{
    private GestureAttachment? _drag;
    private GestureAttachment? _hold;

    public LayoutView()
    {
        InitializeComponent();
        for (var index = 1; index <= 20; index++)
        {
            Rows.Children.Add(new AtomUI.Desktop.Controls.Button
            {
                Content = $"内层第 {index:00} 行",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Height = 34
            });
        }

        Outer.ScrollChanged += OnScrollChanged;
        Inner.ScrollChanged += OnScrollChanged;
        UpdateOffsets();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _drag = HorizontalDragGesture.Attach(DragSurface,
            offset => DragStatus.Text = $"横拖 {offset:F0} DIP",
            result => DragStatus.Text = result.CancellationReason == GestureCancellationReason.None
                ? $"横拖结束 {result.Offset:F0} DIP"
                : $"横拖取消 {result.CancellationReason}");
        InputElement.SetIsHoldWithMouseEnabled(HoldSurface, false);
        _hold = HoldGesture.Attach(HoldSurface, new HoldGestureOptions(TimeSpan.FromMilliseconds(650)),
            result => HoldStatus.Text = result.CancellationReason == GestureCancellationReason.None
                ? "长按确认"
                : $"长按取消 {result.CancellationReason}",
            progress => HoldStatus.Text = $"长按进度 {progress:P0}");
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _drag?.Dispose();
        _hold?.Dispose();
        _drag = null;
        _hold = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void ToggleChaining(object? sender, RoutedEventArgs e)
    {
        Inner.IsScrollChainingEnabled = !Inner.IsScrollChainingEnabled;
        UpdateOffsets();
    }

    private void OnScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateOffsets();

    private void UpdateOffsets() => Offsets.Text =
        $"内层 {Inner.Offset.Y:F0} · 外层 {Outer.Offset.Y:F0} DIP · 接力{(Inner.IsScrollChainingEnabled ? "开" : "关")}";
}
