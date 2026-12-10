using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace ConversationUI;

public sealed partial class MainWindow : AtomUI.Desktop.Controls.Window
{
    private readonly Conversation _shipping = CreateConversation("发货复核", "ORD-1001 还要核对什么？",
        "先核对收件信息、货品数量和承运运单。你可以添加样本清单，再让我列出具体步骤。");
    private readonly Conversation _inventory = CreateConversation("库存盘点", "开始包装区盘点。",
        "先记录库位和实点数量，再标出需要复点的差异项。");
    private Conversation _activeSession;
    private PendingReply? _pendingReply;
    private bool _followTail = true;

    public MainWindow()
    {
        _activeSession = _shipping;
        InitializeComponent();
        Timeline.ScrollChanged += OnTimelineScrollChanged;
        PromptInput.TextChanged += (_, _) =>
        {
            _activeSession.Draft = PromptInput.Text ?? "";
            RefreshActions();
        };
        ShowSession();
    }

    private static Conversation CreateConversation(string title, string prompt, string reply)
    {
        var session = new Conversation(title, [new("你", prompt), new("助手", reply)]);
        session.History.Add(new CompletedTurn(prompt, reply));
        return session;
    }

    private void OnShippingClick(object? sender, RoutedEventArgs e) => SelectSession(_shipping);

    private void OnInventoryClick(object? sender, RoutedEventArgs e) => SelectSession(_inventory);

    private void SelectSession(Conversation session)
    {
        if (ReferenceEquals(session, _activeSession))
        {
            return;
        }

        StopReply();
        _activeSession = session;
        ShowSession();
    }

    private void ShowSession()
    {
        SessionTitle.Text = _activeSession.Title;
        MessageList.ItemsSource = _activeSession.Messages;
        PromptInput.Text = _activeSession.Draft;
        ShippingButton.ButtonType = ReferenceEquals(_activeSession, _shipping) ? ButtonType.Primary : ButtonType.Default;
        InventoryButton.ButtonType = ReferenceEquals(_activeSession, _inventory) ? ButtonType.Primary : ButtonType.Default;
        FollowLatest();
        RefreshActions();
    }

    private void OnAttachmentClick(object? sender, RoutedEventArgs e)
    {
        _activeSession.HasDraftAttachment = !_activeSession.HasDraftAttachment;
        RefreshActions();
    }

    private async void OnSendClick(object? sender, RoutedEventArgs e) => await SendAsync();

    private async void OnPromptKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None && SendButton.IsEnabled)
        {
            e.Handled = true;
            await SendAsync();
        }
    }

    private async Task SendAsync()
    {
        var prompt = PromptInput.Text?.Trim();
        if (_pendingReply is not null || string.IsNullOrEmpty(prompt))
        {
            return;
        }

        var session = _activeSession;
        var attachment = session.HasDraftAttachment ? DemoReplySource.AttachmentName : null;
        var request = new ReplyRequest(prompt, attachment, session.History.ToArray());
        var reply = new ChatMessage("助手", "");
        session.Messages.Add(new ChatMessage("你", prompt, attachment));
        session.Messages.Add(reply);
        session.FailedReply = null;
        session.HasDraftAttachment = false;
        PromptInput.Text = "";
        FollowLatest();
        await StreamReplyAsync(session, request, reply, retry: false);
    }

    private async void OnRetryClick(object? sender, RoutedEventArgs e)
    {
        var session = _activeSession;
        if (_pendingReply is null && session.FailedReply is { } failure)
        {
            session.FailedReply = null;
            failure.Message.Body = "";
            FollowLatest();
            await StreamReplyAsync(session, failure.Request, failure.Message, retry: true);
        }
    }

    private async Task StreamReplyAsync(Conversation session, ReplyRequest request, ChatMessage message, bool retry)
    {
        using var cancellation = new CancellationTokenSource();
        var pending = new PendingReply(message, cancellation);
        _pendingReply = pending;
        message.Status = "正在生成…";
        RefreshActions();

        try
        {
            await foreach (var chunk in DemoReplySource.ReadAsync(session.Title, request, retry, cancellation.Token))
            {
                cancellation.Token.ThrowIfCancellationRequested();
                message.Body += chunk;
            }

            message.Status = null;
            if (ReferenceEquals(session, _shipping))
            {
                message.SourceUri = DemoReplySource.SourceUri;
            }
            session.History.Add(new CompletedTurn(request.Prompt, message.Body));
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // StopReply 已标记此条消息。已显示的文本继续留在原会话。
        }
        catch (DemoReplyException error)
        {
            message.Status = error.Message;
            session.FailedReply = new FailedReply(request, message);
        }
        finally
        {
            if (ReferenceEquals(_pendingReply, pending))
            {
                _pendingReply = null;
                RefreshActions();
            }
        }
    }

    private void StopReply()
    {
        if (_pendingReply is not { } pending)
        {
            return;
        }

        _pendingReply = null;
        pending.Message.Status = "已停止生成";
        pending.Cancellation.Cancel();
        RefreshActions();
    }

    private void OnStopClick(object? sender, RoutedEventArgs e) => StopReply();

    private void OnLatestClick(object? sender, RoutedEventArgs e) => FollowLatest();

    private void FollowLatest()
    {
        _followTail = true;
        LatestButton.IsEnabled = false;
        Timeline.ScrollToEnd();
    }

    private void OnTimelineScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (e.ExtentDelta.Y != 0 || e.ViewportDelta.Y != 0)
        {
            if (_followTail)
            {
                Timeline.ScrollToEnd();
            }
            return;
        }

        if (e.OffsetDelta.Y != 0)
        {
            var distance = Timeline.Extent.Height - Timeline.Viewport.Height - Timeline.Offset.Y;
            _followTail = distance <= 2;
            LatestButton.IsEnabled = !_followTail;
        }
    }

    private void RefreshActions()
    {
        var isGenerating = _pendingReply is not null;
        SendButton.IsEnabled = !isGenerating && !string.IsNullOrWhiteSpace(PromptInput.Text);
        StopButton.IsEnabled = isGenerating;
        RetryButton.IsVisible = !isGenerating && _activeSession.FailedReply is not null;
        AttachmentStatus.Text = _activeSession.HasDraftAttachment ? DemoReplySource.AttachmentName : "";
        AttachmentButton.Content = _activeSession.HasDraftAttachment ? "移除样本附件" : "添加样本附件";
    }

    protected override void OnClosed(EventArgs e)
    {
        StopReply();
        base.OnClosed(e);
    }

    private sealed record PendingReply(ChatMessage Message, CancellationTokenSource Cancellation);
}
