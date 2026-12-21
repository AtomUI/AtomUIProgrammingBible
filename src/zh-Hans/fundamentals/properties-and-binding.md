---
title: 属性与绑定
---

打开「框架原理」的「属性与绑定」，先给第二段文字清除本地前景色，再把同一笔订单分别按直接编辑和草稿编辑修改。操作完成后，应能说明界面取值来自哪里，以及按下「取消编辑」时原订单已经发生了什么。 [运行示例](./startup-and-registration.md)

## 5.1 属性值优先级

清除属性的本地值与写入默认颜色有不同效果。前者允许样式或主题重新提供取值，后者继续以本地值覆盖。这条规则也适用于[分段选择](../controls/selection/segmented.md)的指示器。

`BindingView.axaml` 里，两段文字都匹配 `TextBlock.sample-accent`。类型和类名相同，第二段另有实例上的 `Foreground`，因此两段颜色不同。删除第二段的 `Foreground="#205A47"` 后，两段会使用同一个样式值。运行时可以用 `ClearValue(TextBlock.ForegroundProperty)` 撤掉本地值。

```xml
<UserControl.Styles>
    <Style Selector="TextBlock.sample-accent">
        <Setter Property="Foreground" Value="#6941A5" />
    </Style>
</UserControl.Styles>
```

```xml
<TextBlock Classes="sample-accent" Text="样式值" />
<TextBlock Classes="sample-accent" Foreground="#205A47" Text="实例值" />
```

Avalonia 按优先级逐项计算 `StyledProperty` 的有效值。常见顺序由高到低是活动动画、本地值、条件样式、模板设置、普通样式、可继承属性的继承值，最后是属性定义的默认值。实例上的绑定按本地值参与，样式中的绑定按所在 Setter 的优先级参与。遇到相同优先级的样式，再查声明所在的层级和顺序。读 AtomUI 的属性时，可以先找注册声明，再找当前主题上的 Setter，最后确认实例有没有设置。 [属性值优先级](https://docs.avaloniaui.net/docs/properties/value-precedence) · [样式 Setter](https://docs.avaloniaui.net/docs/styling/property-setters)

## 5.2 绑定源

`BindingView.axaml.cs` 将 `BindingState` 实例设为 `DataContext`。根元素的 `x:DataType="sample:BindingState"` 告诉编译器应按哪个类型检查绑定路径。`Stored.Name` 读原始订单，`Target.Name` 读取当前编辑对象。两条路径相同的末段 `Name` 可以指向不同实例。

```csharp
public BindingView()
{
    InitializeComponent();
    DataContext = State;
}
```

```xml
<atom:LineEdit x:Name="Editor"
               Text="{Binding Target.Name, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}" />
<TextBlock x:Name="StoredName" Text="{Binding Stored.Name}"
           FontSize="18" FontWeight="SemiBold" Foreground="#205A47" />
```

改用草稿时，`BindingState` 发出 `Target` 的 `PropertyChanged`，绑定重新找到新的编辑对象。`OrderName` 再对该对象的 `Name` 变化发通知。若把 `Target.Name` 换成不存在的属性，编译绑定会在构建时定位路径错误。实际数据源仍由运行时的 `DataContext` 决定。 [Avalonia 编译绑定](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)

在项模板里，隐式数据源变成当前项，`x:DataType` 应改为项类型。控件模板里的值来自模板定义，若要读拥有模板的控件属性，用 `TemplateBinding` 或明确的 `TemplatedParent` 源。 [模板边界](./control-tree-and-hosts.md)

## 5.3 双向绑定

使用订单 `ORD-1001`，原始名称「办公耗材」来自订单样本。两次都把输入框的内容替换成「办公耗材（补单）」，都单击同一个「取消编辑」按钮。由模式按钮把示例重置到同一初值。 [订单样本](../order-workbench/order-query.md)

1. 单击「开始直接绑定」，替换名称。输入框每次更新 `Text` 就写回原订单，取消后「已保存值」仍显示「办公耗材（补单）」。
2. 单击「开始草稿绑定」，替换为相同名称。输入框以相同的时机写回草稿，取消后重新用原记录建立编辑副本，「已保存值」仍显示「办公耗材」。

```csharp
Target = useDraft ? new OrderName(Stored.Number, Stored.Name) : Stored;
```

![直接绑定时已取消编辑，ORD-1001 的已保存值仍是办公耗材（补单）](./images/binding-direct-cancel.webp)

![草稿绑定时已取消编辑，ORD-1001 的已保存值保持办公耗材](./images/binding-draft-cancel.webp)

`Mode=TwoWay` 定义数据的流动方向，`UpdateSourceTrigger=PropertyChanged` 定义该绑定何时写源。业务提交由应用决定。文本编辑需要取消语义时，可以让输入先流向编辑副本，只在确认且校验通过后显式写回原对象。使用失焦写回时，焦点移到「取消」按钮也会经过失焦流程，仍需单独设计业务边界。 [订单编辑](../order-workbench/order-editing.md)

## 5.4 项模板与选择

在同一页下方单击 `ORD-1002`。列表使用 `ItemsSource` 提供项目，`DataTemplate` 显示一条 `OrderName` 的编号与名称，外层项容器表示选择和焦点。变更列表选择会改变高亮项。上方编辑区仍由示例的 `Target` 决定。

```xml
<atom:ListBox ItemsSource="{Binding Orders}" SelectedIndex="0" Height="132">
    <atom:ListBox.ItemTemplate>
        <DataTemplate x:DataType="sample:OrderName">
            <StackPanel Orientation="Horizontal" Spacing="10">
                <TextBlock Text="{Binding Number}" />
                <TextBlock Text="{Binding Name}" />
            </StackPanel>
        </DataTemplate>
    </atom:ListBox.ItemTemplate>
</atom:ListBox>
```

若需要点选后打开编辑器，把 `SelectedItem` 绑定到专用选择属性，并用订单号从数据源取得待编辑记录。排序或刷新会改变索引，订单号仍可用于重新定位。需要调整选中态时，从列表或项容器的公开状态入手，保留内容模板的数据绑定。
