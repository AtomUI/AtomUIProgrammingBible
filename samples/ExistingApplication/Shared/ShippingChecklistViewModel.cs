using System.ComponentModel;
using System.Windows.Input;

namespace ShippingChecklist;

public sealed record ChecklistItem(string Id, string Item, string Detail, string Status);

public sealed class ShippingChecklistViewModel : INotifyPropertyChanged
{
    private readonly ChecklistCommand _saveCommand;
    private string _draftNote = "运单号待确认";

    public ShippingChecklistViewModel()
    {
        _saveCommand = new ChecklistCommand(Save, () => !string.IsNullOrWhiteSpace(DraftNote));
        ClearCommand = new ChecklistCommand(() => DraftNote = string.Empty, () => true);
    }

    public IReadOnlyList<ChecklistItem> Items { get; } =
    [
        new("recipient", "收件信息", "收件人及地址", "已核对"),
        new("quantity", "货品数量", "办公耗材 · 3 箱", "已核对"),
        new("waybill", "运单", "承运商运单号", "待确认")
    ];

    public string DraftNote
    {
        get => _draftNote;
        set
        {
            if (_draftNote == value)
            {
                return;
            }

            _draftNote = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DraftNote)));
            _saveCommand.NotifyCanExecuteChanged();
        }
    }

    public ICommand SaveCommand => _saveCommand;

    public ICommand ClearCommand { get; }

    public string? SavedNote { get; private set; }

    public int SaveCount { get; private set; }

    public string SaveStatus => SaveCount == 0 ? "备注尚未保存" : $"已保存 {SaveCount} 次 · {SavedNote}";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Save()
    {
        SavedNote = DraftNote.Trim();
        SaveCount++;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SaveStatus)));
    }

    private sealed class ChecklistCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => canExecute();

        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                execute();
            }
        }

        public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
