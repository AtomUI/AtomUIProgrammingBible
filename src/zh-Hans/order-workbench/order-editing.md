---
title: 订单编辑
---

从[第 30 章的订单查询窗口](./order-query.md)继续。按一笔订单的「编辑」按钮，在右侧详情区打开抽屉。名称校验通过后保存，左侧原行应更新，焦点回到它的「编辑」按钮。取消时，左侧订单维持打开前的内容。

## 31.1 创建编辑草稿

本章沿用第 30 章的工程、依赖和三笔示例订单。用 `OrderDates.SelectedRange` 保留查询区间，`OrderForm.InitialValues` 则只跟随正在编辑的订单。首次验证时保留空筛选条件，确保第 1 页显示 `ORD-1001`「办公耗材」。

> [!IMPORTANT]
> 用 AtomUI 的 `Window` 承载抽屉。在 `MainWindow.axaml` 中把根标签改为 `<atom:Window>`、结束标签改为 `</atom:Window>`，并在 `MainWindow.axaml.cs` 中把窗口类型别名改为 `using Window = AtomUI.Desktop.Controls.Window;`。

把窗口的 `Title` 设为「订单编辑工作台」，将 `Width`、`Height`、`MinWidth`、`MinHeight` 分别设为 `1200`、`590`、`1100`、`500`。启动入口沿用第 30 章的 `UseAtomUIPlatformDetect()` 和控件注册。

在原有根 `Grid` 外再包一层两列的 `Grid`。外层只保留左右各 28 DIP 的边距，让右侧抽屉贴齐窗口工作区的上下边缘。左侧查询区单独保留上下各 12 DIP 的留白，原有行和查询控件保持原顺序。下面是布局层级，注释处保留第 30 章的查询界面与本节的右侧详情片段。

```xml
<Grid Margin="28,0,28,0" ColumnDefinitions="*,380">
    <Grid Margin="0,12,0,12" RowDefinitions="Auto,Auto,Auto,*,Auto,Auto" RowSpacing="16">
        <!-- 第 30 章查询窗口的原有子元素。 -->
    </Grid>
    <!-- 在这里添加 DrawerScope 和 OrderDrawer。 -->
</Grid>
```

在左侧 `OrdersGrid` 的 `<atom:DataGrid.Columns>` 中追加「操作」列。数据模板沿用 `models:Order`，按钮的可访问名称带上订单号，键盘和辅助功能用户可以区分每一行的编辑入口。

```xml
<atom:DataGridTemplateColumn Header="操作" Width="96">
    <atom:DataGridTemplateColumn.CellTemplate>
        <DataTemplate x:DataType="models:Order">
            <atom:Button Content="编辑"
                         AutomationProperties.Name="{Binding OrderNumber, StringFormat='编辑订单 {0}'}"
                         Click="OnEditRowClicked" />
        </DataTemplate>
    </atom:DataGridTemplateColumn.CellTemplate>
</atom:DataGridTemplateColumn>
```

把以下片段放在左侧内层 `Grid` 之后、外层 `Grid` 结束标签之前。`DrawerScope` 是右侧 380 DIP 宽的裁剪区域，`OpenOn` 指向它。360 DIP 宽的详情区与抽屉都靠右放置，左侧保留原来两列之间的 20 DIP 间隙。抽屉投向左侧的阴影显示在这段间隙中，列表继续位于宿主范围之外。

```xml
<Grid x:Name="DrawerScope" Grid.Column="1">
    <Border x:Name="DetailsHost" Margin="20,0,0,0" Padding="20">
        <StackPanel Spacing="8">
            <TextBlock FontSize="20" FontWeight="SemiBold" Text="订单详情" />
            <TextBlock x:Name="EditResult" Text="从左侧订单选择「编辑」。" TextWrapping="Wrap" />
        </StackPanel>
    </Border>
</Grid>

<atom:Drawer x:Name="OrderDrawer" Title="编辑订单" Placement="Right"
             OpenOn="{Binding #DrawerScope}" DialogSize="360" IsMaskVisible="False"
             Opened="OnOrderDrawerOpened" Closed="OnOrderDrawerClosed">
    <ScrollViewer VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Disabled">
        <StackPanel Spacing="16">
            <TextBlock x:Name="EditOrderInfo" />
            <atom:Form x:Name="OrderForm" FormLayout="Vertical" IsColonVisible="False"
                       ValidateTrigger="OnSubmit" Submitted="OnOrderSubmitted"
                       SubmitFailed="OnOrderSubmitFailed">
                <atom:FormItem x:Name="OrderNameItem" FieldName="name"
                               LabelText="订单名称" IsRequired="True">
                    <atom:FormItem.Validators>
                        <atom:FormValidatorProvider>
                            <atom:FormStringNotEmptyValidator Message="请输入订单名称。" />
                            <atom:FormStringLengthValidator MaximumLength="24"
                                                            Message="订单名称最多 24 个字符。" />
                        </atom:FormValidatorProvider>
                    </atom:FormItem.Validators>
                    <atom:LineEdit x:Name="OrderName" HorizontalAlignment="Stretch"
                                   AutomationProperties.Name="订单名称" />
                </atom:FormItem>
            </atom:Form>
        </StackPanel>
    </ScrollViewer>
    <atom:Drawer.Footer>
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Spacing="8">
            <atom:Button Content="重置" Click="OnEditResetClicked" />
            <atom:Button Content="取消" Click="OnEditCancelClicked" />
            <atom:Button Content="保存" ButtonType="Primary" Click="OnEditSaveClicked" />
        </StackPanel>
    </atom:Drawer.Footer>
</atom:Drawer>
```

> [!IMPORTANT]
> 这里的事件处理函数在 31.3 的 `MainWindow.OrderEditing.cs` 中。布局和该文件都保存后再运行。

打开抽屉时，把订单现有名称放入表单的 `InitialValues`。核对、重置和校验都发生在表单草稿中。左侧原订单在表单成功提交时才会收到新名称。 [局部抽屉](../controls/overlays-and-dialogs/drawer.md)

## 31.2 字段校验

「订单名称」绑定到表单字段 `name`。`FormStringNotEmptyValidator` 要求名称包含非空白字符，`FormStringLengthValidator` 将长度限制为 24 个字符。`ValidateTrigger="OnSubmit"` 使校验在提交时发生，适合读者先完成一轮输入再处理错误。两条规则的行为与错误提示见[字段校验](../controls/forms/validation.md)。

桌面示例的按钮与下方 Browser 示例使用同一套字段规则。下图是 Browser 的空值反馈，提示语为英文。

点击或通过键盘激活「保存」会调用 `OrderForm.Submit()`。空名称会在字段下显示「请输入订单名称。」；长度超过上限时会显示对应长度错误。`SubmitFailed` 把焦点放回可访问名称为「订单名称」的输入框，便于从错误处直接修正。

![订单编辑抽屉显示空名称的校验错误，左侧 ORD-1001 仍为办公耗材](../controls/forms/images/form-validation-error.webp)

*提交空名称后，错误显示在输入框下方，左侧订单保留原值。*

## 31.3 保存与取消

在线例沿用第 30 章的查询区、订单模型和三笔样本。它使用 AtomUI 6.4.0-preview.1、Avalonia 12.2.2 与 Ant Design，界面英文使用 Alibaba Sans，样本汉字回退到阿里巴巴普惠体。

打开 `ORD-1001` 行的 **Edit**，清空 **Order name** 后选 **Save**，查看错误提示及返回到名称字段的焦点。输入任一临时名称后选 **Cancel**，核对列表仍为「办公耗材」。再次打开同一行，改成「办公耗材（补单）」后保存。用右侧的 **Reset sample orders** 可恢复初始订单。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Order_Edit" height="540" source="true" />

在项目根目录新增 `MainWindow.OrderEditing.cs`。它与第 30 章中的 `MainWindow.axaml.cs` 同属一个 `partial` 类，继续使用原查询结果中的 `Order` 对象。成功提交时更新 `Name`，已有的变更通知让当前行刷新。若修改后的名称影响筛选范围，重新查询时会按新名称筛选。

```csharp
using System;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using OrderWorkbench.Models;
using Button = AtomUI.Desktop.Controls.Button;

namespace AtomUIQuickStart;

public partial class MainWindow
{
    private Order? _editingOrder;
    private Button? _editTrigger;

    private void OnEditRowClicked(object? sender, RoutedEventArgs e)
    {
        if (_editingOrder is not null || sender is not Button { DataContext: Order order } trigger)
        {
            return;
        }

        _editingOrder = order;
        _editTrigger = trigger;
        EditOrderInfo.Text = $"{order.OrderNumber} · {order.OrderDate:yyyy-MM-dd}";
        OrderForm.InitialValues = new FormValues { ["name"] = order.Name };
        OrderDrawer.IsOpen = true;
    }

    private void OnOrderDrawerOpened(object? sender, EventArgs e)
    {
        OrderForm.Reset();
        OrderName.Focus();
    }

    private void OnEditResetClicked(object? sender, RoutedEventArgs e)
    {
        OrderForm.Reset();
        OrderName.Focus();
    }

    private void OnEditCancelClicked(object? sender, RoutedEventArgs e)
    {
        OrderDrawer.IsOpen = false;
    }

    private void OnEditSaveClicked(object? sender, RoutedEventArgs e)
    {
        OrderForm.Submit();
    }

    private void OnOrderSubmitFailed(object? sender, FormValidateReport e)
    {
        OrderName.Focus();
    }

    private void OnOrderSubmitted(object? sender, FormSubmittedEventArgs e)
    {
        if (_editingOrder is not { } order || !OrderDrawer.IsOpen ||
            !e.Values.TryGetValue("name", out var value) || value is not string name)
        {
            return;
        }

        order.Name = name.Trim();
        EditResult.Text = $"已保存 {order.OrderNumber} · {order.Name}";
        OrderDrawer.IsOpen = false;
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

保存文件，从项目目录运行 `dotnet run`。先使焦点位于 `ORD-1001` 行的「编辑」按钮，然后按以下顺序验证。macOS 上用 `Command+A` 全选输入框中的内容，Windows 和 Linux 的常用全选组合键是 `Ctrl+A`。

| 操作 | 预期结果 |
| --- | --- |
| 在「编辑订单 ORD-1001」上按空格 | 打开右侧抽屉，「订单名称」获得焦点，初值为「办公耗材」。 |
| 全选并删除名称，用 Tab 移到「保存」，按空格 | 显示必填错误，焦点回到「订单名称」。左侧仍为「办公耗材」。 |
| 输入临时名称，用 Tab 移到「取消」，按空格 | 抽屉关闭，左侧原名保持，焦点回到原行的编辑按钮。 |
| 再打开抽屉，输入「办公耗材（补单）」，用 Tab 移到「保存」，按空格 | 抽屉关闭，原行更新，另外两笔订单保持原值。焦点回到「编辑订单 ORD-1001」。 |

![订单查询列表显示 ORD-1001 的名称已更新为办公耗材（补单），右侧详情区显示保存结果](./images/order-saved-row.webp)

*Browser 案例视口。保存后仍停留在当前查询页，左侧显示修改后的名称，右侧详情区显示保存结果。*

## 31.4 长表单滚动

在线例中，先在右侧勾选 **Include review notes**，再打开 **Edit**。在抽屉正文内滚动至备注底部，核对 **Reset**、**Cancel** 和 **Save** 始终在页脚，左侧仍可看见订单列表。

抽屉里的 `ScrollViewer` 承载正文，`Drawer.Footer` 承载重置、取消和保存。给表单追加一个高一些的备注字段，即可观察正文有溢出时的布局。把下面的 `FormItem` 加到现有名称字段之后，仍放在 `OrderForm` 里。

```xml
<atom:FormItem FieldName="note" LabelText="核对备注">
    <atom:TextArea PreferredLines="12" />
</atom:FormItem>
```

运行后打开抽屉，缩小窗口高度，在抽屉正文里滚动直到看到备注框的底部。底部操作按钮仍可见，左侧列表维持原位置。备注字段用于练习滚动，当前保存事件读取的业务字段仍是订单名称 `name`。
