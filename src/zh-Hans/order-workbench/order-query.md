---
title: 订单查询
---

从一个已启用 AtomUI 的 Avalonia 桌面项目开始，把三笔示例订单接入订单工作台。完成本章后，你可以按名称、订单号及日期筛选，在两页之间切换，并用同一组条件重新查询。查询期间可提交新条件，窗口会显示加载、无结果或失败状态。 [安装 Avalonia 和 AtomUI](../get-started/installation.md)

## 30.1 定义订单模型

这里使用的订单号和名称均为合成样本。

| 订单号 | 订单名称 | 订单日期 |
| --- | --- | --- |
| `ORD-1001` | 办公耗材 | 2026-12-01 |
| `ORD-1002` | 包装耗材 | 2026-12-03 |
| `ORD-1003` | 设备标签 | 2026-12-08 |

> [!IMPORTANT]
> 用 `OrderNumber` 作为行键。列表排序会改变行的位置，编辑也可能改变名称，订单号始终用于定位同一笔订单。

用 `DateOnly` 表示订单日期，按日筛选时直接比较日期。名称会在编辑练习里修改，因此 `Name` 提供变更通知，让桌面列表可以刷新同一行的显示。

在订单工作台项目中添加 `Models/Order.cs`。若项目使用不同命名空间，把本页两个文件中的 `OrderWorkbench.Models` 一同改成项目所用的命名空间。

```csharp
using System;
using System.ComponentModel;

namespace OrderWorkbench.Models;

public sealed class Order : INotifyPropertyChanged
{
    private string _name;

    public Order(string orderNumber, string name, DateOnly orderDate)
    {
        OrderNumber = orderNumber;
        _name = name;
        OrderDate = orderDate;
    }

    public string OrderNumber { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (_name == value)
            {
                return;
            }

            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    public DateOnly OrderDate { get; }

    public event PropertyChangedEventHandler? PropertyChanged;
}
```

再添加 `Models/OrderSamples.cs`。每次开始新的练习时调用 `OrderSamples.Create()`，即可得到三笔初始订单。

```csharp
using System;

namespace OrderWorkbench.Models;

public static class OrderSamples
{
    public static Order[] Create() =>
    [
        new Order("ORD-1001", "办公耗材", new DateOnly(2026, 12, 1)),
        new Order("ORD-1002", "包装耗材", new DateOnly(2026, 12, 3)),
        new Order("ORD-1003", "设备标签", new DateOnly(2026, 12, 8))
    ];
}
```

把这组三笔订单接入表格时，第一列绑定 `OrderNumber`，后两列分别显示 `Name` 和 `OrderDate`。在参与编辑的页面中，用 `ORD-1001` 找到「办公耗材」，将草稿的名称改为「办公耗材（补单）」。取消时，列表仍显示「办公耗材」；保存时，只有这笔订单的名称改变，订单号和另外两笔订单保持原值。

## 30.2 筛选与分页

在线例复用 30.1 的三笔订单和下方的查询服务，使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 与 Ant Design。界面英文用 Alibaba Sans，订单名称中的汉字用阿里巴巴普惠体回退。

在 **Start date** 和 **End date** 分别选择并确认 2026 年 12 月 1 日和 8 日。搜索 `ORD`，再翻到第 2 页，表格显示 `ORD-1003`「设备标签」。可继续用 **Reload submitted filters** 恢复上一次提交的筛选条件与页码，或用 **Simulate query failure** 和 **Retry** 练习失败恢复。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="OrderWorkbench_Query" height="510" source="true" />

沿用[第一个应用](../get-started/first-application.md)的 `AtomUIQuickStart` 项目和 Ant Design 主题。本例用 `net10.0`、Avalonia `12.2.2` 和 AtomUI 预览包 `6.4.0-preview.1` 复现。在 `AtomUIQuickStart.csproj` 所在目录运行以下命令，安装 DataGrid 的 Ant Design 取值包。

```sh
dotnet add package AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign --version 6.4.0-preview.1
```

在 `Program.cs` 的 `UseAtomUI` 回调中，保留 `builder.UseDesktopControls()` 与 `builder.UseAntDesign(...)`，并加入 `builder.UseDesktopDataGrid()`。将 30.1 的两个文件放到项目的 `Models/` 目录，保留各自的命名空间。

窗口用搜索框（`SearchEdit`）提交查询，用日期范围选择器（`RangeDatePicker`）限定订单日期，用分页器（`Pagination`）选页。`DataGrid` 每次接收查询返回的一页，分页器接收筛选后的订单总数。每页两笔，未筛选时第一页有两笔，第二页有一笔。依次选择并确认起止日期，再点击搜索框的「查询」或按 Enter 提交。起止日期都计入范围，空白端点表示该侧不限。只提交 12 月 3 日这个开始日时，表格应显示 `ORD-1002` 和 `ORD-1003`。这里接受单端，与[完整区间练习](../controls/date-and-time/date-picker.md)的提交策略不同。

替换项目根目录的 `MainWindow.axaml`。表格的 `x:DataType` 指向行模型，三列直接绑定其属性。

> [!IMPORTANT]
> 布局需要 30.3 的事件处理函数和字段 ID。完成两节的文件修改后，再运行项目。

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:atom="https://atomui.net"
        xmlns:local="using:AtomUIQuickStart"
        xmlns:models="using:OrderWorkbench.Models"
        x:Class="AtomUIQuickStart.MainWindow"
        Title="订单工作台"
        Width="960" Height="510" MinWidth="820" MinHeight="420">
    <Grid Margin="28" RowDefinitions="Auto,Auto,Auto,*,Auto,Auto" RowSpacing="16">
        <TextBlock Text="订单查询" FontSize="25" FontWeight="SemiBold" />

        <Grid Grid.Row="1" ColumnDefinitions="*,310,Auto" ColumnSpacing="12">
            <atom:SearchEdit x:Name="OrderSearch"
                             PlaceholderText="订单号或订单名称"
                             SearchButtonContent="查询"
                             SearchButtonStyle="Primary"
                             SearchRequested="OnSearchRequested" />
            <atom:RangeDatePicker x:Name="OrderDates" Grid.Column="1"
                                   PlaceholderText="开始日期"
                                   SecondaryPlaceholderText="结束日期"
                                   Format="yyyy-MM-dd" IsNeedConfirm="True" />
            <atom:Button Grid.Column="2" Content="重新查询" Click="OnReloadClicked" />
        </Grid>

        <StackPanel Grid.Row="2" Orientation="Horizontal" Spacing="12">
            <TextBlock x:Name="QueryStatus" Text="准备查询订单" VerticalAlignment="Center" />
            <atom:Button x:Name="RetryButton" Content="重试" IsVisible="False"
                         Click="OnReloadClicked" />
        </StackPanel>

        <atom:DataGrid x:Name="OrdersGrid" Grid.Row="3" x:DataType="models:Order"
                       IsReadOnly="True" IsColumnAutoGenerationEnabled="False">
            <atom:DataGrid.Columns>
                <atom:DataGridTextColumn Header="订单号" Width="180"
                                         FieldId="{x:Static local:MainWindow.NumberField}"
                                         Binding="{Binding OrderNumber}" />
                <atom:DataGridTextColumn Header="订单名称" Width="*"
                                         FieldId="{x:Static local:MainWindow.NameField}"
                                         Binding="{Binding Name}" />
                <atom:DataGridTextColumn Header="订单日期" Width="200"
                                         FieldId="{x:Static local:MainWindow.DateField}"
                                         Binding="{Binding OrderDate, StringFormat='{}{0:yyyy-MM-dd}'}" />
            </atom:DataGrid.Columns>
        </atom:DataGrid>

        <atom:Pagination x:Name="OrderPages" Grid.Row="4" PageSize="2" Align="Start"
                         IsShowSizeChanger="False" CurrentPageChanged="OnPageChanged" />
        <atom:Button Grid.Row="5" Content="模拟查询失败" HorizontalAlignment="Left"
                     Click="OnSimulateFailureClicked" />
    </Grid>
</Window>
```

在项目中添加 `Services/OrderQueries.cs`。查询先筛选完整订单列表，再按页截取。用 `OrderNumber` 固定顺序，保证同样的条件得到同样的页。`OrderQuery` 保存一次提交的关键字、日期和页码，供翻页、重试和重新查询共同使用。

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OrderWorkbench.Models;

namespace OrderWorkbench.Services;

public sealed record OrderQuery(string Keyword, DateOnly? Start, DateOnly? End, int Page);

public sealed record OrderPage(Order[] Rows, int Total, int Page);

public sealed class OrderQueryFailedException : Exception
{
    public OrderQueryFailedException() : base("示例服务暂时不可用。")
    {
    }
}

public sealed class OrderQueries
{
    private const int PageSize = 2;
    private readonly Order[] _orders = OrderSamples.Create();

    public async Task<OrderPage> FindAsync(OrderQuery query, bool simulateFailure,
                                           CancellationToken cancellationToken)
    {
        if (query.Keyword.Equals("ORD", StringComparison.OrdinalIgnoreCase))
        {
            // 用于复现旧请求迟到，模拟服务无法中断已经发出的回包。
            await Task.Delay(1500);
        }
        else
        {
            await Task.Delay(400, cancellationToken);
        }

        if (simulateFailure)
        {
            throw new OrderQueryFailedException();
        }

        var matches = _orders
            .Where(order =>
                (order.OrderNumber.Contains(query.Keyword, StringComparison.OrdinalIgnoreCase) ||
                 order.Name.Contains(query.Keyword, StringComparison.OrdinalIgnoreCase)) &&
                (query.Start is null || order.OrderDate >= query.Start.Value) &&
                (query.End is null || order.OrderDate <= query.End.Value))
            .OrderBy(order => order.OrderNumber, StringComparer.Ordinal)
            .ToArray();

        var lastPage = Math.Max(1, (matches.Length + PageSize - 1) / PageSize);
        var page = Math.Clamp(query.Page, 1, lastPage);
        var rows = matches.Skip((page - 1) * PageSize).Take(PageSize).ToArray();
        return new OrderPage(rows, matches.Length, page);
    }
}
```

完成下一节的窗口代码后运行 `dotnet run`。在日期控件中确认 `2026-12-01` 至 `2026-12-08`，输入 `ORD` 并提交查询，再翻到第 2 页。已提交的关键字、日期范围与页码仍可见，列表只显示 `ORD-1003`「设备标签」。

![订单查询界面，日期范围已生效，第 2 页显示 ORD-1003 设备标签](./images/order-search-page.webp)

*Browser 案例视口。日期范围包含全部三笔订单，每页两笔，第 2 页显示最后一笔。*

## 30.3 查询状态

新的查询会向上一条请求发出取消信号。每条请求持有独立的 `CancellationTokenSource`，并且只有仍被窗口选为当前请求的结果可以更新表格、分页器和状态文字。这个判断也保护了服务无法及时取消的情况。窗口关闭时取消当前请求，替换表格数据时释放旧数据源。

替换项目根目录的 `MainWindow.axaml.cs`。`DataGridLocalSource` 将当前页的订单适配为表格数据源。字段描述符和列共用字段 ID，用 `OrderNumber` 生成行键。首次加载由窗口的 `Opened` 主动发起。更新分页器总数或页码可能引发 `CurrentPageChanged`，因此回填时用 `_updatingPager` 避免再次请求。

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using OrderWorkbench.Models;
using OrderWorkbench.Services;
using Window = Avalonia.Controls.Window;

namespace AtomUIQuickStart;

public partial class MainWindow : Window
{
    public static readonly DataGridFieldId NumberField = new(nameof(Order.OrderNumber));
    public static readonly DataGridFieldId NameField = new(nameof(Order.Name));
    public static readonly DataGridFieldId DateField = new(nameof(Order.OrderDate));

    private static readonly DataGridLocalSourceDescriptor<Order> RowDescriptor =
        DataGridLocalSourceDescriptor.For<Order>(row => DataGridRowKey.FromString(row.OrderNumber))
            .Field(NumberField, row => row.OrderNumber)
            .Field(NameField, row => row.Name)
            .Field(DateField, row => row.OrderDate);

    private readonly OrderQueries _queries = new();
    private OrderQuery _submitted = new(string.Empty, null, null, 1);
    private CancellationTokenSource? _activeRequest;
    private DataGridLocalSource<Order>? _visibleSource;
    private bool _updatingPager;

    public MainWindow()
    {
        InitializeComponent();
        Opened += async (_, _) => await LoadAsync(_submitted);
    }

    private async void OnSearchRequested(object? sender, SearchRequestedEventArgs e)
    {
        DateOnly? start = OrderDates.SelectedRange?.Start is DateTime startDate
            ? DateOnly.FromDateTime(startDate)
            : null;
        DateOnly? end = OrderDates.SelectedRange?.End is DateTime endDate
            ? DateOnly.FromDateTime(endDate)
            : null;
        await LoadAsync(new OrderQuery(e.Query.Trim(), start, end, 1));
    }

    private async void OnPageChanged(object? sender, PageChangedEventArgs e)
    {
        if (_updatingPager || _activeRequest is not null || e.PageIndex == _submitted.Page)
        {
            return;
        }

        await LoadAsync(_submitted with { Page = e.PageIndex });
    }

    private async void OnReloadClicked(object? sender, RoutedEventArgs e)
    {
        await ReloadAsync();
    }

    private async void OnSimulateFailureClicked(object? sender, RoutedEventArgs e)
    {
        await ReloadAsync(simulateFailure: true);
    }

    private Task ReloadAsync(bool simulateFailure = false)
    {
        OrderSearch.Text = _submitted.Keyword;
        OrderDates.Clear();
        OrderDates.SelectedRange = _submitted.Start is null && _submitted.End is null
            ? null
            : new DateTimeRange(_submitted.Start?.ToDateTime(TimeOnly.MinValue),
                                _submitted.End?.ToDateTime(TimeOnly.MinValue));
        return LoadAsync(_submitted, simulateFailure);
    }

    private async Task LoadAsync(OrderQuery query, bool simulateFailure = false)
    {
        _activeRequest?.Cancel();
        using var request = new CancellationTokenSource();
        _activeRequest = request;
        _submitted = query;

        QueryStatus.Text = "正在查询订单…";
        RetryButton.IsVisible = false;
        OrderPages.IsVisible = false;
        ShowRows(null);

        try
        {
            var result = await _queries.FindAsync(query, simulateFailure, request.Token);
            if (!ReferenceEquals(_activeRequest, request) || request.IsCancellationRequested)
            {
                return;
            }

            _submitted = query with { Page = result.Page };
            ShowRows(result.Rows);
            UpdatePager(result);
            QueryStatus.Text = result.Total == 0
                ? "没有符合条件的订单。"
                : $"找到 {result.Total} 笔订单";
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            // 新查询已接管窗口，或窗口已经关闭。
        }
        catch (OrderQueryFailedException ex)
        {
            if (ReferenceEquals(_activeRequest, request) && !request.IsCancellationRequested)
            {
                QueryStatus.Text = $"查询失败。{ex.Message}";
                RetryButton.IsVisible = true;
            }
        }
        finally
        {
            if (ReferenceEquals(_activeRequest, request))
            {
                _activeRequest = null;
            }
        }
    }

    private void UpdatePager(OrderPage page)
    {
        _updatingPager = true;
        try
        {
            OrderPages.Total = page.Total;
            OrderPages.CurrentPage = page.Page;
            OrderPages.IsVisible = page.Total > 0;
        }
        finally
        {
            _updatingPager = false;
        }
    }

    private void ShowRows(Order[]? rows)
    {
        var previous = _visibleSource;
        _visibleSource = rows is null ? null : DataGridLocalSource.Create(rows, RowDescriptor);
        OrdersGrid.ItemsSource = _visibleSource;
        previous?.Dispose();
    }

    protected override void OnClosed(EventArgs e)
    {
        var request = _activeRequest;
        _activeRequest = null;
        request?.Cancel();
        ShowRows(null);
        base.OnClosed(e);
    }
}
```

保存后，在项目目录运行 `dotnet run`。使用空日期范围分别复现以下操作。

| 操作 | 预期结果 |
| --- | --- |
| 提交任意查询 | 请求进行中显示「正在查询订单…」。本例在加载期间清空表格，仍可提交新的搜索条件。 |
| 提交 `ORD`，随即提交 `设备` | 先显示 `ORD-1003`。等首条查询回包后，表格仍显示设备标签，计数仍为一笔。 |
| 搜索 `不存在` | 显示「没有符合条件的订单。」，表格为空，分页器隐藏。 |
| 在有结果的条件下点击「模拟查询失败」 | 显示失败原因和「重试」按钮。点击「重试」后恢复原条件和查询结果。 |

在线例中，对应状态为 **Loading orders**、**No matching orders** 和 **Query failed**。也可在空日期范围下先提交 `ORD`，紧接着提交 `设备`，等待较慢的 `ORD` 请求结束，再核对较新的单条结果。需要为空结果加图文提示时，参照第 21 章同类状态的写法。 [空状态与结果](../controls/loading-and-feedback/empty-and-result.md)

## 30.4 保留筛选条件

把输入框里的草稿与已提交的条件分开。`_submitted` 保存最近一次提交的关键字、日期和页码。翻页只更新这份记录的页码，重新查询时则把这份记录恢复到输入控件，再执行同一次查询。后续从详情返回订单列表，也可以调用同一个 `ReloadAsync()`。

> [!NOTE]
> 本例在窗口存续期间保留查询条件。重新打开应用时，从空关键字、空日期范围和第 1 页开始。

按下表验证。每一步的预期值都可用 30.1 的样本对照。

| 操作 | 预期结果 |
| --- | --- |
| 选择 `2026-12-01` 至 `2026-12-08`，搜索 `ORD`，翻到第 2 页 | 保留关键字和日期，当前页为 2，表格首行是 `ORD-1003`。 |
| 把输入框里的 `ORD` 改成 `设备`，暂不提交，点击「重新查询」 | 输入框恢复为 `ORD`，日期和第 2 页保持，结果仍是 `ORD-1003`。 |
| 提交 `设备` | 新条件从第 1 页起查，结果为 `ORD-1003`，总数为 1。 |
