using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ChatGroupApp.Server.Models;
using ChatGroupApp.Server.Repositories;

namespace ChatGroupApp.Server;

public class ClientHandler
{
    private readonly TcpClient _tcp;
    private readonly AuthManager _auth;
    private readonly GroupManager _groups;
    private readonly MessageRepository _msgRepo;
    private StreamWriter? _writer;
    private readonly object _writeLock = new();

    public string? Username { get; private set; }
    private bool _authenticated;

    public ClientHandler(TcpClient tcp, AuthManager auth, GroupManager groups, MessageRepository msgRepo)
    {
        _tcp     = tcp;
        _auth    = auth;
        _groups  = groups;
        _msgRepo = msgRepo;
    }

    public async Task HandleAsync()
    {
        var stream = _tcp.GetStream();
        var reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        _groups.AddClient(this);

        try
        {
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                var msg = JsonSerializer.Deserialize<ChatMessage>(line);
                if (msg != null) await ProcessAsync(msg);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Err] {Username ?? "?"}: {ex.Message}");
        }
        finally
        {
            await OnDisconnectAsync();
        }
    }

    private async Task ProcessAsync(ChatMessage msg)
    {
        if (msg.Type == "LOGIN") { await HandleLoginAsync(msg); return; }
        if (msg.Type == "REGISTER") { await HandleRegisterAsync(msg); return; }

        if (!_authenticated)
        {
            Send(new ChatMessage { Type = "ERROR", Message = "Not authenticated." });
            return;
        }

        switch (msg.Type)
        {
            case "GET_GROUPS":   SendGroupList(); break;
            case "CREATE_GROUP": await HandleCreateGroupAsync(msg); break;
            case "JOIN_GROUP":   await HandleJoinGroupAsync(msg); break;
            case "LEAVE_GROUP":  HandleLeaveGroup(msg); break;
            case "MESSAGE":      await HandleMessageAsync(msg); break;
        }
    }

    private async Task HandleLoginAsync(ChatMessage msg)
    {
        if (_authenticated)
        {
            Send(new ChatMessage { Type = "LOGIN_RESULT", Success = true, Message = "Already logged in." });
            return;
        }

        var user = msg.Username?.Trim();
        var pass = msg.Password;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            Send(new ChatMessage { Type = "LOGIN_RESULT", Success = false, Message = "Username and password required." });
            return;
        }

        if (_auth.Validate(user, pass))
        {
            Username = user;
            _authenticated = true;
            Console.WriteLine($"[+] '{Username}' logged in from {_tcp.Client.RemoteEndPoint}");
            Send(new ChatMessage { Type = "LOGIN_RESULT", Success = true, Message = "Login successful." });
            SendGroupList();
        }
        else
        {
            Console.WriteLine($"[-] Failed login: '{user}' from {_tcp.Client.RemoteEndPoint}");
            Send(new ChatMessage { Type = "LOGIN_RESULT", Success = false, Message = "Invalid username or password." });
        }

        await Task.CompletedTask;
    }

    private async Task HandleRegisterAsync(ChatMessage msg)
    {
        var user = msg.Username?.Trim();
        var pass = msg.Password;

        if (_auth.Register(user ?? "", pass ?? "", out var errorMsg))
        {
            Console.WriteLine($"[+] New user registered: '{user}' from {_tcp.Client.RemoteEndPoint}");
            Send(new ChatMessage { Type = "REGISTER_RESULT", Success = true, Message = "Registration successful! You can now log in." });
        }
        else
        {
            Console.WriteLine($"[-] Failed registration for '{user}': {errorMsg}");
            Send(new ChatMessage { Type = "REGISTER_RESULT", Success = false, Message = errorMsg });
        }

        await Task.CompletedTask;
    }

    private void SendGroupList()
    {
        Send(new ChatMessage { Type = "GROUP_LIST", Groups = _groups.GetAllGroupNames() });
    }

    private async Task HandleCreateGroupAsync(ChatMessage msg)
    {
        var name = msg.Group?.Trim();
        if (string.IsNullOrEmpty(name)) { Send(new ChatMessage { Type = "ERROR", Message = "Group name required." }); return; }

        var (ok, err) = _groups.CreateGroup(name, this);
        if (!ok) { Send(new ChatMessage { Type = "ERROR", Message = err }); return; }

        Console.WriteLine($"[Group] '{Username}' created '{name}'");
        Send(new ChatMessage { Type = "GROUP_JOINED", Group = name });
        SendHistory(name);
        SendUserList(name);
        _groups.BroadcastGroupListToAll();
        await Task.CompletedTask;
    }

    private async Task HandleJoinGroupAsync(ChatMessage msg)
    {
        var name = msg.Group?.Trim();
        if (string.IsNullOrEmpty(name)) { Send(new ChatMessage { Type = "ERROR", Message = "Group name required." }); return; }

        var (ok, err) = _groups.JoinGroup(name, this);
        if (!ok) { Send(new ChatMessage { Type = "ERROR", Message = err }); return; }

        Console.WriteLine($"[Group] '{Username}' joined '{name}'");
        Send(new ChatMessage { Type = "GROUP_JOINED", Group = name });

        // Send message history first, then notify others
        SendHistory(name);

        _groups.BroadcastToGroup(name, new ChatMessage
        {
            Type    = "SYSTEM",
            Group   = name,
            Content = $"✦ {Username} joined the group."
        });

        BroadcastUserList(name);
        _groups.BroadcastGroupListToAll();
        await Task.CompletedTask;
    }

    private void HandleLeaveGroup(ChatMessage msg)
    {
        var name = msg.Group?.Trim();
        if (string.IsNullOrEmpty(name)) return;

        _groups.LeaveGroup(name, this);
        Console.WriteLine($"[Group] '{Username}' left '{name}'");

        _groups.BroadcastToGroup(name, new ChatMessage
        {
            Type    = "SYSTEM",
            Group   = name,
            Content = $"✦ {Username} left the group."
        });

        BroadcastUserList(name);
        _groups.BroadcastGroupListToAll();
    }

    private async Task HandleMessageAsync(ChatMessage msg)
    {
        if (string.IsNullOrEmpty(msg.Group) || string.IsNullOrEmpty(msg.Content)) return;

        var now = DateTime.Now;
        var timestamp = now.ToString("HH:mm");

        // Persist to database
        _msgRepo.Save(msg.Group, Username!, msg.Content, now);

        var outMsg = new ChatMessage
        {
            Type      = "MESSAGE",
            Username  = Username,
            Group     = msg.Group,
            Content   = msg.Content,
            Timestamp = timestamp
        };

        Console.WriteLine($"[{msg.Group}] {Username}: {msg.Content}");
        _groups.BroadcastToGroup(msg.Group, outMsg);
        await Task.CompletedTask;
    }

    /// <summary>Sends last 50 messages from DB to this client only.</summary>
    private void SendHistory(string group)
    {
        var history = _msgRepo.GetHistory(group, 50);
        if (history.Count == 0) return;

        var messages = history.Select(m => new ChatMessage
        {
            Type      = "MESSAGE",
            Username  = m.Username,
            Group     = m.GroupName,
            Content   = m.Content,
            Timestamp = m.SentAt.ToLocalTime().ToString("HH:mm")
        }).ToList();

        Send(new ChatMessage
        {
            Type     = "HISTORY",
            Group    = group,
            Messages = messages
        });
    }

    private async Task OnDisconnectAsync()
    {
        var joinedGroups = _groups.GetGroupsOf(this);
        _groups.RemoveClient(this);

        if (Username != null)
        {
            Console.WriteLine($"[-] '{Username}' disconnected.");
            foreach (var g in joinedGroups)
            {
                _groups.BroadcastToGroup(g, new ChatMessage
                {
                    Type    = "SYSTEM",
                    Group   = g,
                    Content = $"✦ {Username} disconnected."
                });
                BroadcastUserList(g);
            }
            _groups.BroadcastGroupListToAll();
        }

        _tcp.Close();
        await Task.CompletedTask;
    }

    private void SendUserList(string group)
    {
        Send(new ChatMessage
        {
            Type  = "USER_LIST",
            Group = group,
            Users = _groups.GetUsersIn(group)
        });
    }

    private void BroadcastUserList(string group)
    {
        _groups.BroadcastToGroup(group, new ChatMessage
        {
            Type  = "USER_LIST",
            Group = group,
            Users = _groups.GetUsersIn(group)
        });
    }

    public void Send(ChatMessage msg)
    {
        try
        {
            var json = JsonSerializer.Serialize(msg);
            lock (_writeLock) _writer?.WriteLine(json);
        }
        catch { }
    }
}
