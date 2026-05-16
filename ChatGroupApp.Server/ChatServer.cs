using System.Net;
using System.Net.Sockets;
using ChatGroupApp.Server.Repositories;

namespace ChatGroupApp.Server;

public class ChatServer(int port, AuthManager auth, GroupManager groups, MessageRepository msgRepo)
{
    private TcpListener? _listener;

    public async Task StartAsync()
    {
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        Console.WriteLine($"[Server] Listening on 0.0.0.0:{port} ...\n");

        while (true)
        {
            var client = await _listener.AcceptTcpClientAsync();
            Console.WriteLine($"[+] Connection from {client.Client.RemoteEndPoint}");
            var handler = new ClientHandler(client, auth, groups, msgRepo);
            _ = Task.Run(() => handler.HandleAsync());
        }
    }
}
