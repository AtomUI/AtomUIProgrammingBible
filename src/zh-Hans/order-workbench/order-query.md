---
title: 订单查询
---

先为订单工作台准备三笔固定的示例订单。查询时用订单日期筛选，用订单号识别结果中的每一行。后续的表格、绑定和订单编辑示例继续使用同一组初始数据。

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
