using ChatGroupApp.Server.Models;
using ChatGroupApp.Server.Repositories;

namespace ChatGroupApp.Server;

public class GroupManager
{
    private readonly Dictionary<string, HashSet<ClientHandler>> _online = new();
    private readonly List<ClientHandler> _allClients = new();
    private readonly GroupRepository _groupRepo;
    private readonly object _lock = new();

    public GroupManager(GroupRepository groupRepo)
    {
        _groupRepo = groupRepo;
    }

    public void AddClient(ClientHandler client)
    {
        lock (_lock) _allClients.Add(client);
    }

    public void RemoveClient(ClientHandler client)
    {
        lock (_lock)
        {
            _allClients.Remove(client);
            // Remove from online sets only (groups still persist in DB)
            foreach (var members in _online.Values)
                members.Remove(client);
        }
    }

    public (bool ok, string msg) CreateGroup(string name, ClientHandler creator)
    {
        lock (_lock)
        {
            if (_online.ContainsKey(name))
                return (false, $"Group '{name}' already exists.");
            _online[name] = new HashSet<ClientHandler> { creator };
        }
        // Persist even if it already existed in DB (EnsureGroup is idempotent)
        _groupRepo.EnsureGroup(name);
        return (true, string.Empty);
    }

    public (bool ok, string msg) JoinGroup(string name, ClientHandler client)
    {
        // The group must exist in DB (persisted) or be currently online
        var allGroups = GetAllGroupNames();
        if (!allGroups.Contains(name))
            return (false, $"Group '{name}' not found.");

        lock (_lock)
        {
            if (!_online.TryGetValue(name, out var members))
            {
                members = new HashSet<ClientHandler>();
                _online[name] = members;
            }
            members.Add(client);
        }
        return (true, string.Empty);
    }

    public void LeaveGroup(string name, ClientHandler client)
    {
        lock (_lock)
        {
            if (_online.TryGetValue(name, out var members))
            {
                members.Remove(client);
                // Group stays in DB even when empty — do NOT remove from _online either
                // so GetOnlineCount still works
            }
        }
    }

    public List<string> GetGroupsOf(ClientHandler client)
    {
        lock (_lock)
            return _online.Where(g => g.Value.Contains(client)).Select(g => g.Key).ToList();
    }

    public List<string> GetUsersIn(string name)
    {
        lock (_lock)
        {
            if (!_online.TryGetValue(name, out var members)) return [];
            return members.Select(m => m.Username ?? "").Where(u => u != "").ToList();
        }
    }

    /// <summary>All group names = persisted in DB + currently online.</summary>
    public List<string> GetAllGroupNames()
    {
        var dbGroups = _groupRepo.GetAll();
        lock (_lock)
        {
            var onlineGroups = _online.Keys.ToList();
            return dbGroups.Union(onlineGroups).Distinct().ToList();
        }
    }

    public void BroadcastToGroup(string name, ChatMessage msg)
    {
        List<ClientHandler> targets;
        lock (_lock)
        {
            if (!_online.TryGetValue(name, out var members)) return;
            targets = members.ToList();
        }
        foreach (var c in targets) c.Send(msg);
    }

    public void BroadcastGroupListToAll()
    {
        List<ClientHandler> clients;
        var allGroups = GetAllGroupNames();
        lock (_lock) clients = _allClients.ToList();

        var msg = new ChatMessage { Type = "GROUP_LIST", Groups = allGroups };
        foreach (var c in clients) c.Send(msg);
    }
}
