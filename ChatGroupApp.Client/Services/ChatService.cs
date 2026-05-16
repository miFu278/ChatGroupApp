using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ChatGroupApp.Client.Models;

namespace ChatGroupApp.Client.Services;

public class ChatService
{
    private TcpClient? _tcp;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private readonly object _writeLock = new();

    public event Action<ChatMessage>? MessageReceived;
    public event Action? Disconnected;

    // ── Connect ──────────────────────────────────────────────────────────────
    public async Task ConnectAsync(string ip, int port)
    {
        _tcp = new TcpClient();
        await _tcp.ConnectAsync(ip, port);

        var stream = _tcp.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
    }

    // ── Login (reads ONE response synchronously before starting listener) ────
    public async Task<(bool success, string message)> LoginAsync(string username, string password)
    {
        Send(new ChatMessage { Type = "LOGIN", Username = username, Password = password });

        var line = await _reader!.ReadLineAsync();
        if (line == null) return (false, "Connection closed.");

        var msg = JsonSerializer.Deserialize<ChatMessage>(line);
        if (msg?.Type == "LOGIN_RESULT")
            return (msg.Success == true, msg.Message ?? "");

        return (false, "Unexpected server response.");
    }

    // ── Register (reads ONE response synchronously before starting listener) ──
    public async Task<(bool success, string message)> RegisterAsync(string username, string password)
    {
        Send(new ChatMessage { Type = "REGISTER", Username = username, Password = password });

        var line = await _reader!.ReadLineAsync();
        if (line == null) return (false, "Connection closed.");

        var msg = JsonSerializer.Deserialize<ChatMessage>(line);
        if (msg?.Type == "REGISTER_RESULT")
            return (msg.Success == true, msg.Message ?? "");

        return (false, "Unexpected server response.");
    }

    // ── Background listener ───────────────────────────────────────────────────
    public void StartListening()
    {
        _ = Task.Run(async () =>
        {
            try
            {
                string? line;
                while ((line = await _reader!.ReadLineAsync()) != null)
                {
                    var msg = JsonSerializer.Deserialize<ChatMessage>(line);
                    if (msg != null) MessageReceived?.Invoke(msg);
                }
            }
            catch { }
            finally { Disconnected?.Invoke(); }
        });
    }

    // ── Send helpers ──────────────────────────────────────────────────────────
    public void Send(ChatMessage msg)
    {
        try
        {
            var json = JsonSerializer.Serialize(msg);
            lock (_writeLock) _writer?.WriteLine(json);
        }
        catch { }
    }

    public void Disconnect()
    {
        try { _tcp?.Close(); } catch { }
    }
}
