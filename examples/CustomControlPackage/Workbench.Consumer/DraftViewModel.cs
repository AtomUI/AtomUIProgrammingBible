using System;
using System.ComponentModel;
using System.Windows.Input;

namespace Workbench.Consumer;

/// <summary>Tracks how many times the demo draft has been saved.</summary>
public sealed class DraftViewModel : INotifyPropertyChanged
{
    public DraftViewModel() => SaveCommand = new SaveDraftCommand(this);

    public int SaveCount { get; private set; }

    public ICommand SaveCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class SaveDraftCommand(DraftViewModel owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            owner.SaveCount++;
            owner.PropertyChanged?.Invoke(owner, new PropertyChangedEventArgs(nameof(SaveCount)));
        }
    }
}
