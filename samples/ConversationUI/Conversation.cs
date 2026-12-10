using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ConversationUI;

public sealed class ChatMessage(string role, string body, string? attachment = null) : INotifyPropertyChanged
{
    private string _body = body;
    private string? _status;
    private Uri? _sourceUri;

    public string Role { get; } = role;
    public string? Attachment { get; } = attachment;
    public bool IsUser => Role == "你";
    public bool HasAttachment => Attachment is not null;

    public string Body
    {
        get => _body;
        internal set => Set(ref _body, value);
    }

    public string? Status
    {
        get => _status;
        internal set
        {
            Set(ref _status, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasStatus)));
        }
    }

    public bool HasStatus => Status is not null;

    public Uri? SourceUri
    {
        get => _sourceUri;
        internal set
        {
            Set(ref _sourceUri, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasSource)));
        }
    }

    public bool HasSource => SourceUri is not null;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

internal sealed class Conversation(string title, ChatMessage[] initialMessages)
{
    public string Title { get; } = title;
    public ObservableCollection<ChatMessage> Messages { get; } = new(initialMessages);
    public List<CompletedTurn> History { get; } = [];
    public bool HasDraftAttachment { get; set; }
    public string Draft { get; set; } = "";
    public FailedReply? FailedReply { get; set; }
}

internal sealed record CompletedTurn(string Prompt, string Reply);

internal sealed record ReplyRequest(string Prompt, string? Attachment, IReadOnlyList<CompletedTurn> History);

internal sealed record FailedReply(ReplyRequest Request, ChatMessage Message);
