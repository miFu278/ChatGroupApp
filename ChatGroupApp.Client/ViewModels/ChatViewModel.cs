using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using ChatGroupApp.Client.Models;
using ChatGroupApp.Client.Services;

namespace ChatGroupApp.Client.ViewModels;

public class GroupInfo : BaseViewModel
{
    private int _memberCount;
    private bool _isJoined;

    public string Name         { get; init; } = "";
    public int    MemberCount  { get => _memberCount; set => SetField(ref _memberCount, value); }
    public bool   IsJoined     { get => _isJoined;    set => SetField(ref _isJoined,    value); }
}

public class ChatViewModel : BaseViewModel
{
    private readonly ChatService _chat;
    private readonly Dispatcher _dispatcher = Application.Current.Dispatcher;

    // Per-group message cache
    private readonly Dictionary<string, ObservableCollection<ChatBubble>> _msgCache = new();

    public string CurrentUsername { get; }

    private string _currentGroup = "";
    private string _inputText    = "";
    private string _newGroupName = "";
    private bool   _emojiOpen;
    private string _statusText  = "Select or create a group to start chatting.";

    public string CurrentGroup  { get => _currentGroup; set { SetField(ref _currentGroup, value); OnGroupChanged(); } }
    public string InputText     { get => _inputText;    set => SetField(ref _inputText,    value); }
    public string NewGroupName  { get => _newGroupName; set => SetField(ref _newGroupName, value); }
    public bool   IsEmojiOpen   { get => _emojiOpen;    set => SetField(ref _emojiOpen,    value); }
    public string StatusText    { get => _statusText;   set => SetField(ref _statusText,   value); }

    public ObservableCollection<ChatBubble>  Messages       { get; } = new();
    public ObservableCollection<GroupInfo>   AvailableGroups { get; } = new();
    public ObservableCollection<string>      CurrentGroupUsers { get; } = new();

    public List<string> Emojis { get; } = new()
    {
        "😀","😂","😊","😍","😎","🤔","😭","😱","😴","🤗",
        "😘","🥰","😜","🤣","😅","😆","🥹","😇","🤩","😋",
        "😏","🙄","😤","😡","🥺","😢","😔","😐","🤐","😷",
        "🥳","🤯","😈","👋","👍","👎","❤️","🎉","🔥","💯",
        "✅","🚀"
    };

    // Commands
    public AsyncRelayCommand SendCommand         { get; }
    public AsyncRelayCommand CreateGroupCommand  { get; }
    public RelayCommand      JoinGroupCommand    { get; }
    public RelayCommand      SelectGroupCommand  { get; }
    public RelayCommand      InsertEmojiCommand  { get; }
    public RelayCommand      ToggleEmojiCommand  { get; }
    public RelayCommand      LogoutCommand       { get; }

    public ChatViewModel(ChatService chat, string username)
    {
        _chat = chat;
        CurrentUsername = username;

        SendCommand        = new AsyncRelayCommand(async _ => await SendMessageAsync(), _ => !string.IsNullOrWhiteSpace(InputText) && !string.IsNullOrEmpty(CurrentGroup));
        CreateGroupCommand = new AsyncRelayCommand(async _ => await CreateGroupAsync(), _ => !string.IsNullOrWhiteSpace(NewGroupName));
        JoinGroupCommand   = new RelayCommand(p => JoinGroup(p as string ?? ""));
        SelectGroupCommand = new RelayCommand(p => { if (p is string g) CurrentGroup = g; });
        InsertEmojiCommand = new RelayCommand(p => { if (p is string e) InputText += e; IsEmojiOpen = false; });
        ToggleEmojiCommand = new RelayCommand(_ => IsEmojiOpen = !IsEmojiOpen);
        LogoutCommand      = new RelayCommand(_ => Logout());

        _chat.MessageReceived += OnMessageReceived;
        _chat.Disconnected    += OnDisconnected;

        // Request group list
        _chat.Send(new ChatMessage { Type = "GET_GROUPS" });
    }

    // ── Server message handler ────────────────────────────────────────────────
    private void OnMessageReceived(ChatMessage msg)
    {
        _dispatcher.Invoke(() =>
        {
            switch (msg.Type)
            {
                case "GROUP_LIST":   HandleGroupList(msg);   break;
                case "GROUP_JOINED": HandleGroupJoined(msg); break;
                case "USER_LIST":    HandleUserList(msg);    break;
                case "HISTORY":      HandleHistory(msg);     break;
                case "MESSAGE":      HandleMessage(msg);     break;
                case "SYSTEM":       HandleSystem(msg);      break;
                case "ERROR":        HandleError(msg);       break;
            }
        });
    }

    private void HandleGroupList(ChatMessage msg)
    {
        var names = msg.Groups ?? [];

        // Add new groups
        foreach (var name in names)
        {
            if (!AvailableGroups.Any(g => g.Name == name))
                AvailableGroups.Add(new GroupInfo { Name = name });
        }

        // Remove stale groups (only if not joined)
        var toRemove = AvailableGroups.Where(g => !names.Contains(g.Name) && !g.IsJoined).ToList();
        foreach (var g in toRemove) AvailableGroups.Remove(g);
    }

    private void HandleGroupJoined(ChatMessage msg)
    {
        var name = msg.Group;
        if (string.IsNullOrEmpty(name)) return;

        var info = AvailableGroups.FirstOrDefault(g => g.Name == name);
        if (info == null) { info = new GroupInfo { Name = name }; AvailableGroups.Add(info); }
        info.IsJoined = true;

        if (!_msgCache.ContainsKey(name))
            _msgCache[name] = new ObservableCollection<ChatBubble>();

        if (string.IsNullOrEmpty(CurrentGroup))
            CurrentGroup = name;
    }

    private void HandleUserList(ChatMessage msg)
    {
        if (msg.Group != CurrentGroup) return;
        CurrentGroupUsers.Clear();
        foreach (var u in msg.Users ?? []) CurrentGroupUsers.Add(u);
    }

    private void HandleMessage(ChatMessage msg)
    {
        if (string.IsNullOrEmpty(msg.Group)) return;

        var bubble = new ChatBubble
        {
            Username    = msg.Username ?? "?",
            Content     = msg.Content  ?? "",
            Timestamp   = msg.Timestamp ?? "",
            IsMyMessage = msg.Username == CurrentUsername,
            IsSystem    = false
        };

        GetOrCreateCache(msg.Group).Add(bubble);
        if (msg.Group == CurrentGroup) Messages.Add(bubble);
    }

    private void HandleSystem(ChatMessage msg)
    {
        if (string.IsNullOrEmpty(msg.Group)) return;

        var bubble = new ChatBubble
        {
            Content  = msg.Content ?? "",
            IsSystem = true
        };

        GetOrCreateCache(msg.Group).Add(bubble);
        if (msg.Group == CurrentGroup) Messages.Add(bubble);
    }

    private void HandleHistory(ChatMessage msg)
    {
        var group = msg.Group;
        if (string.IsNullOrEmpty(group) || msg.Messages == null) return;

        var cache = GetOrCreateCache(group);
        cache.Clear();

        foreach (var m in msg.Messages)
        {
            cache.Add(new ChatBubble
            {
                Username    = m.Username ?? "?",
                Content     = m.Content  ?? "",
                Timestamp   = m.Timestamp ?? "",
                IsMyMessage = m.Username == CurrentUsername,
                IsSystem    = false
            });
        }

        // Refresh Messages list if viewing this group
        if (group == CurrentGroup)
        {
            Messages.Clear();
            foreach (var b in cache) Messages.Add(b);
        }
    }

    private void HandleError(ChatMessage msg)
    {
        StatusText = $"⚠ {msg.Message}";
    }

    // ── Commands impl ─────────────────────────────────────────────────────────
    private async Task SendMessageAsync()
    {
        var text = InputText.Trim();
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(CurrentGroup)) return;

        _chat.Send(new ChatMessage
        {
            Type    = "MESSAGE",
            Group   = CurrentGroup,
            Content = text
        });

        InputText = "";
        await Task.CompletedTask;
    }

    private async Task CreateGroupAsync()
    {
        var name = NewGroupName.Trim();
        if (string.IsNullOrEmpty(name)) return;

        _chat.Send(new ChatMessage { Type = "CREATE_GROUP", Group = name });
        NewGroupName = "";
        await Task.CompletedTask;
    }

    private void JoinGroup(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        var info = AvailableGroups.FirstOrDefault(g => g.Name == name);
        if (info?.IsJoined == true) { CurrentGroup = name; return; }

        _chat.Send(new ChatMessage { Type = "JOIN_GROUP", Group = name });
    }

    private void OnGroupChanged()
    {
        Messages.Clear();
        CurrentGroupUsers.Clear();

        if (string.IsNullOrEmpty(CurrentGroup)) return;

        if (_msgCache.TryGetValue(CurrentGroup, out var cached))
            foreach (var b in cached) Messages.Add(b);

        // Request fresh user list
        _chat.Send(new ChatMessage { Type = "GET_GROUPS" });
    }

    private void Logout()
    {
        _chat.Disconnect();
        var login = new Views.LoginWindow();
        login.Show();
        Application.Current.Windows.OfType<Views.ChatWindow>().First().Close();
    }

    private void OnDisconnected()
    {
        _dispatcher.Invoke(() => StatusText = "⚠ Disconnected from server.");
    }

    private ObservableCollection<ChatBubble> GetOrCreateCache(string group)
    {
        if (!_msgCache.TryGetValue(group, out var cache))
            _msgCache[group] = cache = new ObservableCollection<ChatBubble>();
        return cache;
    }
}
