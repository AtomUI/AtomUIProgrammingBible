using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FrameworkPrinciples;

public sealed class OrderName(string number, string name) : INotifyPropertyChanged
{
    private string _name = name;

    public string Number { get; } = number;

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

    public event PropertyChangedEventHandler? PropertyChanged;
}

public sealed class BindingState : INotifyPropertyChanged
{
    public const string OriginalName = "办公耗材";

    private OrderName _target;

    public BindingState()
    {
        Orders =
        [
            new("ORD-1001", OriginalName),
            new("ORD-1002", "包装耗材"),
            new("ORD-1003", "设备标签")
        ];
        _target = Stored;
    }

    public OrderName Stored => Orders[0];

    public OrderName[] Orders { get; }

    public OrderName Target
    {
        get => _target;
        private set
        {
            _target = value;
            Notify();
        }
    }

    public string Mode { get; private set; } = "直接绑定";
    public string Result { get; private set; } = "开始编辑订单名称。";

    public bool UsesDraft { get; private set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Begin(bool useDraft)
    {
        Stored.Name = OriginalName;
        UsesDraft = useDraft;
        Mode = useDraft ? "草稿绑定" : "直接绑定";
        Target = useDraft ? new OrderName(Stored.Number, Stored.Name) : Stored;
        Result = "开始编辑订单名称。";
        Notify(nameof(Mode));
        Notify(nameof(Result));
    }

    public void Cancel()
    {
        if (UsesDraft)
        {
            Target = new OrderName(Stored.Number, Stored.Name);
        }

        Result = "已取消编辑";
        Notify(nameof(Result));
    }

    private void Notify([CallerMemberName] string? property = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
