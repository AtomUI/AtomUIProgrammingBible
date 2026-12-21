---
title: 异步操作与反馈
---

从[第 31 章的订单编辑工作台](./order-editing.md)继续，把即时保存改成异步保存。当请求还在执行时，重复点击只发出一次保存。保存失败后，用户可以保留草稿并重试；删除订单前会先确认。最后，用启动屏把订单数据交给主窗口。

本章沿用 `AtomUIQuickStart`、`net10.0`、Avalonia 12.2.2 和 AtomUI 6.4.0-preview.1 的 Ant Design 取值。三笔合成订单保留在进程内，重启会重新生成初始数据。

## 32.1 防止重复提交

第 31 章在校验通过后立即修改订单。加入延迟后，第二次点击可能在第一次完成前到达。本章在开始校验前设置 `_operationInProgress`，直到这次保存或删除完成才释放。保存按钮同时进入加载状态，重置和取消暂时禁用，正在保存的名称也暂时禁止编辑。

先让查询、保存和删除共用同一组订单。在 `Services/OrderQueries.cs` 中添加 `using System.Collections.Generic;`，把 `OrderQueries` 声明改为 `public sealed partial class OrderQueries`。然后把原来直接用 `OrderSamples.Create()` 初始化的 `_orders` 字段替换为下面的列表和构造函数。该文件中的查询逻辑继续使用 `_orders`。

```csharp
private readonly List<Order> _orders;

public OrderQueries(IEnumerable<Order> orders)
{
    _orders = orders.ToList();
}
```

新建 `Services/OrderQueries.Operations.cs`。延迟用于复现等待状态，保存和删除都按稳定订单号定位数据。`FailNextSave()` 只影响下一次实际进入保存服务的提交，所以校验不通过时仍可修正再试。

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderWorkbench.Services;

public sealed class OrderOperationException : Exception
{
    public OrderOperationException(string message) : base(message)
    {
    }
}

public sealed partial class OrderQueries
{
    private bool _failNextSave;

    public void FailNextSave() => _failNextSave = true;

    public async Task SaveNameAsync(string number, string name, CancellationToken cancellationToken)
    {
        await Task.Delay(700, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        if (_failNextSave)
        {
            _failNextSave = false;
            throw new OrderOperationException("示例服务暂时不可用。");
        }

        var order = _orders.SingleOrDefault(item => item.OrderNumber == number)
            ?? throw new OrderOperationException("该订单已不存在。");
        order.Name = name;
    }

    public async Task DeleteAsync(string number, CancellationToken cancellationToken)
    {
        await Task.Delay(450, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var removed = _orders.RemoveAll(order => order.OrderNumber == number);
        if (removed == 0)
        {
            throw new OrderOperationException("该订单已不存在。");
        }
    }
}
```

在 `MainWindow.axaml.cs` 中添加 `using System.Collections.Generic;`，移除 `_queries` 字段原来的初始化表达式，并替换构造函数。保留其他字段和事件处理流程。

```csharp
private readonly OrderQueries _queries;

public MainWindow() : this(OrderSamples.Create())
{
}

public MainWindow(IEnumerable<Order> orders)
{
    _queries = new OrderQueries(orders);
    InitializeComponent();
    Opened += async (_, _) => await LoadAsync(_submitted);
}
```

在同一文件的 `OnClosed` 开头增加 `StopOrderOperations();`。这个方法在 32.3 的窗口代码中提供，负责取消仍在进行的操作并释放消息管理器。原有的查询取消和清理保留在它后面。

## 32.2 确认删除

在 `MainWindow.axaml` 中，把 `OrdersGrid` 的「操作」列换成下面的内容。每行保留「编辑」，新增带订单号可访问名称的「删除」。

```xml
<atom:DataGridTemplateColumn Header="操作" Width="172">
    <atom:DataGridTemplateColumn.CellTemplate>
        <DataTemplate x:DataType="models:Order">
            <StackPanel Orientation="Horizontal" Spacing="8">
                <atom:Button Content="编辑"
                             AutomationProperties.Name="{Binding OrderNumber, StringFormat='编辑订单 {0}'}"
                             Click="OnEditRowClicked" />
                <atom:Button Content="删除" IsDanger="True"
                             AutomationProperties.Name="{Binding OrderNumber, StringFormat='删除订单 {0}'}"
                             Click="OnDeleteOrderClicked" />
            </StackPanel>
        </DataTemplate>
    </atom:DataGridTemplateColumn.CellTemplate>
</atom:DataGridTemplateColumn>
```

使用消息框（`MessageBox`）显示目标订单号和名称。`ShowMessageBoxModalAsync()` 以当前 AtomUI `Window` 为宿主，等待用户作出决定。显式组合 `Ok` 和 `Cancel` 两个按钮。`MessageBoxKind.Confirm` 选择提示类型，只有模态方法返回 `DialogCode.Accepted` 才调用删除服务。取消后订单列表和页码保持不变。

> [!CAUTION]
> 删除以对话框中显示的订单为准。确认后，该订单会从本次运行的工作台移除。先核对订单号，再按「删除」。

删除成功后用已提交的条件重新查询。若删掉最后一页的最后一条，由第 30 章的查询规则将页码回夹到仍存在的页。保存和删除成功后的短消息统一由当前窗口的 `WindowMessageManager` 显示，查询结果仍由表格和详情区呈现。

## 32.3 失败重试

保存失败时，抽屉保持打开，名称输入框保留当前草稿。处理程序显示错误，把按钮改成「重试保存」并恢复可用。重试仍从校验开始，用户可先修正名称再提交。只有成功写回后，才关闭抽屉并回到原行。

在 `MainWindow.axaml` 中进行以下修改。

1. 从 `OrderForm` 移除 `Submitted="OnOrderSubmitted"` 和 `SubmitFailed="OnOrderSubmitFailed"`。保留 `ValidateTrigger="OnSubmit"` 与现有校验规则，改由保存处理程序等待 `ValidateAsync()` 的结果。
2. 在 `EditOrderInfo` 后加入 `<TextBlock x:Name="SaveFeedback" IsVisible="False" TextWrapping="Wrap" />`。
3. 将装有重置、取消和保存按钮的 `Drawer.Footer` 换成下方代码。

```xml
<atom:Drawer.Footer>
    <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Spacing="8">
        <atom:Button x:Name="ResetOrderButton" Content="重置" Click="OnEditResetClicked" />
        <atom:Button x:Name="CancelOrderButton" Content="取消" Click="OnEditCancelClicked" />
        <atom:Button x:Name="SaveOrderButton" Content="保存" ButtonType="Primary" Click="OnEditSaveClicked" />
    </StackPanel>
</atom:Drawer.Footer>
```

在左侧查询区将末行的「模拟查询失败」按钮替换为下方操作组。「模拟下次保存失败」只为读者提供稳定的重试场景。

```xml
<StackPanel Grid.Row="5" Orientation="Horizontal" Spacing="8">
    <atom:Button Content="模拟查询失败" Click="OnSimulateFailureClicked" />
    <atom:Button Content="模拟下次保存失败" Click="OnFailNextSaveClicked" />
</StackPanel>
```

用以下内容完整替换 `MainWindow.OrderEditing.cs`。`OnEditSaveClicked` 在校验前占用操作状态，校验失败时把焦点放回订单名称。保存与删除均在 `finally` 中恢复按钮状态；窗口结束时通过取消令牌通知尚未完成的操作。

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using OrderWorkbench.Models;
using OrderWorkbench.Services;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace AtomUIQuickStart;

public partial class MainWindow
{
    private readonly CancellationTokenSource _operationLifetime = new();
    private WindowMessageManager? _messages;
    private Order? _editingOrder;
    private Button? _editTrigger;
    private bool _operationInProgress;

    private void OnEditRowClicked(object? sender, RoutedEventArgs e)
    {
        if (_operationInProgress || _editingOrder is not null ||
            sender is not Button { DataContext: Order order } trigger)
        {
            return;
        }

        _editingOrder = order;
        _editTrigger = trigger;
        EditOrderInfo.Text = $"{order.OrderNumber} · {order.OrderDate:yyyy-MM-dd}";
        OrderForm.InitialValues = new FormValues { ["name"] = order.Name };
        SaveFeedback.IsVisible = false;
        SaveOrderButton.Content = "保存";
        OrderDrawer.IsOpen = true;
    }

    private void OnOrderDrawerOpened(object? sender, EventArgs e)
    {
        OrderForm.Reset();
        OrderName.Focus();
    }

    private void OnEditResetClicked(object? sender, RoutedEventArgs e)
    {
        if (_operationInProgress)
        {
            return;
        }

        OrderForm.Reset();
        SaveFeedback.IsVisible = false;
        SaveOrderButton.Content = "保存";
        OrderName.Focus();
    }

    private void OnEditCancelClicked(object? sender, RoutedEventArgs e)
    {
        if (!_operationInProgress)
        {
            OrderDrawer.IsOpen = false;
        }
    }

    private async void OnEditSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (_operationInProgress || _editingOrder is not { } order || !OrderDrawer.IsOpen)
        {
            return;
        }

        var token = _operationLifetime.Token;
        SetOperationBusy(true);
        SaveFeedback.IsVisible = false;
        try
        {
            var report = await OrderForm.ValidateAsync(new FormValidateOptions(), token);
            if (report.Result == FormValidateResult.Error ||
                !report.Values.TryGetValue("name", out var value) || value is not string name)
            {
                OrderName.Focus();
                return;
            }

            OrderName.IsEnabled = false;
            await _queries.SaveNameAsync(order.OrderNumber, name.Trim(), token);
            EditResult.Text = $"已保存 {order.OrderNumber} · {order.Name}";
            OrderDrawer.IsOpen = false;
            ShowMessage("订单已保存。", MessageType.Success);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (OrderOperationException ex)
        {
            SaveFeedback.Text = $"保存失败。{ex.Message}";
            SaveFeedback.IsVisible = true;
            SaveOrderButton.Content = "重试保存";
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                SetOperationBusy(false);
            }
        }
    }

    private async void OnDeleteOrderClicked(object? sender, RoutedEventArgs e)
    {
        if (_operationInProgress || _editingOrder is not null ||
            sender is not Button { DataContext: Order order })
        {
            return;
        }

        var token = _operationLifetime.Token;
        SetOperationBusy(true);
        try
        {
            var result = await MessageBox.ShowMessageBoxModalAsync(
                new TextBlock { Text = $"确认从列表中删除 {order.OrderNumber}「{order.Name}」？" },
                options: new MessageBoxOptions
                {
                    Title = "删除订单",
                    Type = MessageBoxKind.Confirm,
                    StandardButtons = DialogStandardButton.Ok | DialogStandardButton.Cancel,
                    OkButtonText = "删除",
                    CancelButtonText = "取消",
                    OkButtonType = ButtonType.Default
                },
                topLevel: this,
                cancellationToken: token);
            if (result is not DialogCode.Accepted)
            {
                return;
            }

            await _queries.DeleteAsync(order.OrderNumber, token);
            await ReloadAsync();
            token.ThrowIfCancellationRequested();
            OrderSearch.Focus();
            ShowMessage("订单已删除。", MessageType.Success);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (OrderOperationException ex)
        {
            ShowMessage($"删除失败。{ex.Message}", MessageType.Error);
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                SetOperationBusy(false);
            }
        }
    }

    private void OnFailNextSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (!_operationInProgress)
        {
            _queries.FailNextSave();
            ShowMessage("下一次通过校验的保存将模拟失败。", MessageType.Information);
        }
    }

    private void SetOperationBusy(bool busy)
    {
        _operationInProgress = busy;
        OrderDrawer.IsPinnedOpen = OrderDrawer.IsOpen && busy;
        SaveOrderButton.IsLoading = OrderDrawer.IsOpen && busy;
        SaveOrderButton.IsEnabled = !busy;
        ResetOrderButton.IsEnabled = !busy;
        CancelOrderButton.IsEnabled = !busy;
        if (!busy)
        {
            OrderName.IsEnabled = true;
        }
    }

    private void ShowMessage(string text, MessageType type)
    {
        _messages ??= new WindowMessageManager(this);
        _messages.Show(new Message(text) { Type = type });
    }

    private void StopOrderOperations()
    {
        _operationLifetime.Cancel();
        _operationLifetime.Dispose();
        _messages?.Dispose();
    }

    private void OnOrderDrawerClosed(object? sender, EventArgs e)
    {
        var orderNumber = _editingOrder?.OrderNumber;
        var trigger = _editTrigger;
        _editingOrder = null;
        _editTrigger = null;

        if (trigger?.DataContext is Order row && row.OrderNumber == orderNumber && trigger.Focus())
        {
            return;
        }

        OrderSearch.Focus();
    }
}
```

修改完成后，在 `AtomUIQuickStart.csproj` 所在目录执行 `dotnet run`。从初始订单数据开始，验证下面几个路径。

| 操作 | 预期结果 |
| --- | --- |
| 打开 `ORD-1001` 编辑抽屉，提交空名称 | 显示名称校验错误，订单原名保持「办公耗材」。 |
| 点击「模拟下次保存失败」，将名称改为「办公耗材（补单）」并连续尝试保存 | 保存按钮进入等待状态。失败返回后，输入框保留「办公耗材（补单）」，左侧原订单仍为「办公耗材」，按钮显示「重试保存」。 |
| 点击「重试保存」 | 同一草稿保存成功，抽屉关闭，列表更新该行，并显示保存成功消息。 |
| 翻到第 2 页，对 `ORD-1003` 选择「删除」，先在对话框中取消 | `ORD-1003` 仍在第 2 页。再次打开确认框并选择「删除」，列表刷新到第 1 页，总数变为两笔。 |

![保存失败时，右侧抽屉保留新名称和重试按钮，左侧订单依然显示原名](./images/order-save-retry.webp)

*macOS 桌面运行画面。一次模拟失败结束后，名称仍保留在抽屉内。*

## 32.4 启动工作台

让启动屏承载示例订单的准备阶段。在 `MainWindow.axaml` 中把窗口标题改为「订单工作台」，再将左侧查询区原来的「订单查询」标题替换为下方标题块。点击面包屑中的「订单工作台」会沿用当前已提交的查询条件刷新列表。

```xml
<StackPanel Spacing="5">
    <atom:Breadcrumb>
        <atom:BreadcrumbItem Content="订单工作台" Click="OnReloadClicked" />
        <atom:BreadcrumbItem Content="订单查询" />
    </atom:Breadcrumb>
    <TextBlock Text="订单查询" FontSize="25" FontWeight="SemiBold" />
</StackPanel>
```

将 `Program.cs` 替换为下面的入口。`UseSplash` 配置启动屏，`UseMainWindow` 在桌面启动过程中准备初始订单并创建主窗口。进度值使用 `0` 到 `1`。示例的短延迟用于观察启动交接，窗口打开后依然使用第 30 章的查询流程。

```csharp
using System;
using System.Threading.Tasks;
using AtomUI;
using AtomUI.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using Avalonia;
using OrderWorkbench.Models;

namespace AtomUIQuickStart;

internal class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseAtomUIPlatformDetect()
        .WithAtomUIDefaultOptions()
        .WithInterFont()
        .UseAtomUI(builder =>
        {
            builder.UseDesktopControls();
            builder.UseDesktopDataGrid();
            builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
            builder.UseSplash(SplashMode.Always, splash => splash
                .WithTitle("订单工作台")
                .WithMessage("正在启动…"));
            builder.UseMainWindow(async context =>
            {
                context.Progress.Report(new StartupProgress("正在载入示例订单…", 0.25));
                await Task.Delay(900, context.CancellationToken);
                var orders = OrderSamples.Create();
                context.Progress.Report(new StartupProgress("正在打开工作台…", 0.8));
                return new MainWindow(orders);
            });
        })
        .LogToTrace();
}
```

> [!IMPORTANT]
> `UseMainWindow` 的工厂创建窗口，启动流程负责交接。按下方内容替换 `App.axaml.cs`，移除原有的主窗口创建逻辑，并保留 `App` 的 `partial` 声明。

```csharp
using Avalonia;
using Avalonia.Markup.Xaml;

namespace AtomUIQuickStart;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
}
```

从项目目录执行 `dotnet run`。先出现「订单工作台」启动屏和加载提示，随后主窗口接管，启动屏关闭。未筛选时共有三笔订单，第一页显示 `ORD-1001` 和 `ORD-1002`，第二页显示 `ORD-1003`。回到第一页打开办公耗材后，可在同一窗口中看到筛选条件、列表和编辑详情。完整运行画面见[项目概览](../get-started/project-overview.md)。
