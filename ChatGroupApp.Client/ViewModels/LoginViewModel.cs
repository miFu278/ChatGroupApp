using System.IO;
using System.Text.Json;
using System.Windows;
using ChatGroupApp.Client.Services;
using ChatGroupApp.Client.Views;

namespace ChatGroupApp.Client.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly ChatService _chat;

    private string _serverIp  = "127.0.0.1";
    private string _port      = "8888";
    private string _username  = "";
    private string _password  = "";
    private string _error     = "";
    private bool   _busy;

    public string ServerIP   { get => _serverIp;  set => SetField(ref _serverIp,  value); }
    public string Port       { get => _port;       set => SetField(ref _port,       value); }
    public string Username   { get => _username;   set => SetField(ref _username,   value); }
    public string Password   { get => _password;   set => SetField(ref _password,   value); }
    public string ErrorMessage { get => _error;    set => SetField(ref _error,      value); }
    public bool   IsBusy     { get => _busy;       set { SetField(ref _busy, value); OnPropertyChanged(nameof(IsNotBusy)); } }
    public bool   IsNotBusy  => !_busy;

    public AsyncRelayCommand ConnectCommand { get; }
    public AsyncRelayCommand RegisterCommand { get; }

    public LoginViewModel(ChatService chat)
    {
        _chat = chat;
        ConnectCommand = new AsyncRelayCommand(async _ => await ConnectAsync(), _ => IsNotBusy);
        RegisterCommand = new AsyncRelayCommand(async _ => await RegisterAsync(), _ => IsNotBusy);
        LoadConfig();
    }

    private void LoadConfig()
    {
        try
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (!File.Exists(path)) return;

            var json = File.ReadAllText(path);
            using var doc = JsonDocument.Parse(json);
            var server = doc.RootElement.GetProperty("Server");
            ServerIP = server.GetProperty("IP").GetString()   ?? "127.0.0.1";
            Port     = server.GetProperty("Port").GetString() ?? "8888";
        }
        catch { /* silently ignore */ }
    }

    private async Task ConnectAsync()
    {
        ErrorMessage = "";
        IsBusy = true;

        try
        {
            if (!int.TryParse(Port, out var portNum))
            {
                ErrorMessage = "Port must be a number.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Username))
            {
                ErrorMessage = "Username is required.";
                return;
            }

            await _chat.ConnectAsync(ServerIP.Trim(), portNum);
            var (ok, msg) = await _chat.LoginAsync(Username.Trim(), Password);

            if (ok)
            {
                _chat.StartListening();

                var chatVm  = new ChatViewModel(_chat, Username.Trim());
                var chatWin = new ChatWindow { DataContext = chatVm };
                chatWin.Show();

                Application.Current.Windows.OfType<Views.LoginWindow>().First().Close();
            }
            else
            {
                ErrorMessage = msg;
                _chat.Disconnect();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Connection failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RegisterAsync()
    {
        ErrorMessage = "";
        IsBusy = true;

        try
        {
            if (!int.TryParse(Port, out var portNum))
            {
                ErrorMessage = "Port must be a number.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Username and Password are required.";
                return;
            }

            await _chat.ConnectAsync(ServerIP.Trim(), portNum);
            var (ok, msg) = await _chat.RegisterAsync(Username.Trim(), Password);

            _chat.Disconnect(); // Always disconnect after register attempt to clean up

            if (ok)
            {
                ErrorMessage = msg; // Will show success message
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                ErrorMessage = msg;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Registration failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
