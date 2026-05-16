using System.Net;
using ChatGroupApp.Server;
using ChatGroupApp.Server.Data;
using ChatGroupApp.Server.Repositories;

const int PORT = 8888;
const string DB_PATH = "chat.db";
const string CONN_STR = $"Data Source={DB_PATH}";

Console.Title = "ChatGroupApp – Server";
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔════════════════════════════════════════╗");
Console.WriteLine("║        ChatGroupApp  Server            ║");
Console.WriteLine("╚════════════════════════════════════════╝");
Console.ResetColor();

// ── Initialize database ───────────────────────────────────────────────────────
Console.Write("\n💾 Initializing database... ");
using (var ctx = new ChatDbContext(CONN_STR))
{
    ctx.Database.EnsureCreated();
}
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"OK  ({DB_PATH})");
Console.ResetColor();

// ── Show IPs ──────────────────────────────────────────────────────────────────
Console.WriteLine("\n📡 Server IP Addresses:");
try
{
    var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
    foreach (var ip in hostEntry.AddressList)
    {
        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"   → {ip}:{PORT}");
            Console.ResetColor();
        }
    }
}
catch { }

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"   → 127.0.0.1:{PORT}  (localhost)");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n👤 Default accounts: user1/pass1 · user2/pass2 · user3/pass3 · admin/admin");
Console.ResetColor();
Console.WriteLine("\nPress Ctrl+C to stop.\n");
Console.WriteLine(new string('─', 42));

// ── Wire up services ──────────────────────────────────────────────────────────
var msgRepo   = new MessageRepository(CONN_STR);
var groupRepo = new GroupRepository(CONN_STR);
var auth      = new AuthManager(CONN_STR);
var groups    = new GroupManager(groupRepo);
var server    = new ChatServer(PORT, auth, groups, msgRepo);

// Load persisted groups count
var persistedGroups = groupRepo.GetAll();
if (persistedGroups.Count > 0)
{
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine($"[DB] Loaded {persistedGroups.Count} persisted group(s): {string.Join(", ", persistedGroups)}");
    Console.ResetColor();
}

await server.StartAsync();
