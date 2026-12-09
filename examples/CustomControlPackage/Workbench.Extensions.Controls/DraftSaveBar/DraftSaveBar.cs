using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Button = AtomUI.Desktop.Controls.Button;

namespace Workbench.Extensions.Controls;

/// <summary>Shows the draft context and an action for submitting it.</summary>
public sealed partial class DraftSaveBar : TemplatedControl
{
    public static readonly StyledProperty<string> CaptionProperty =
        AvaloniaProperty.Register<DraftSaveBar, string>(nameof(Caption), "订单草稿");

    public static readonly StyledProperty<string> SaveTextProperty =
        AvaloniaProperty.Register<DraftSaveBar, string>(nameof(SaveText), "保存");

    public static readonly StyledProperty<ICommand?> CommandProperty =
        Button.CommandProperty.AddOwner<DraftSaveBar>();

    /// <summary>Gets or sets the text displayed next to the save button.</summary>
    public string Caption
    {
        get => GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    /// <summary>Gets or sets the visible label of the save button.</summary>
    public string SaveText
    {
        get => GetValue(SaveTextProperty);
        set => SetValue(SaveTextProperty, value);
    }

    /// <summary>Gets or sets the command invoked by the save button.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Occurs when the template's save button is activated.</summary>
    public event EventHandler? SaveRequested;

    private Button? _saveButton;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_saveButton is not null)
        {
            _saveButton.Click -= OnSaveButtonClick;
        }

        base.OnApplyTemplate(e);
        _saveButton = e.NameScope.Find<Button>("PART_SaveButton");
        if (_saveButton is not null)
        {
            _saveButton.Click += OnSaveButtonClick;
        }
    }

    private void OnSaveButtonClick(object? sender, RoutedEventArgs e) =>
        SaveRequested?.Invoke(this, EventArgs.Empty);
}
