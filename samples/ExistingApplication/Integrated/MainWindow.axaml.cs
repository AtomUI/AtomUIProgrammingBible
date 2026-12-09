using AtomUI.Controls;
using AtomUI.Desktop.Controls;

namespace ShippingChecklist;

public sealed partial class MainWindow : Window
{
    public static readonly DataGridFieldId ItemField = new(nameof(ChecklistItem.Item));
    public static readonly DataGridFieldId DetailField = new(nameof(ChecklistItem.Detail));
    public static readonly DataGridFieldId StatusField = new(nameof(ChecklistItem.Status));

    private static readonly DataGridLocalSourceDescriptor<ChecklistItem> RowDescriptor =
        DataGridLocalSourceDescriptor.For<ChecklistItem>(item => DataGridRowKey.FromString(item.Id))
            .Field(ItemField, item => item.Item)
            .Field(DetailField, item => item.Detail)
            .Field(StatusField, item => item.Status);

    private readonly DataGridLocalSource<ChecklistItem> _checklistSource;

    public MainWindow()
    {
        InitializeComponent();
        var viewModel = new ShippingChecklistViewModel();
        DataContext = viewModel;
        _checklistSource = DataGridLocalSource.Create(viewModel.Items, RowDescriptor);
        ChecklistGrid.ItemsSource = _checklistSource;
    }

    protected override void OnClosed(EventArgs e)
    {
        ChecklistGrid.ItemsSource = null;
        _checklistSource.Dispose();
        base.OnClosed(e);
    }
}
