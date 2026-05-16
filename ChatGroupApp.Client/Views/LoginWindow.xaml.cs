using System.Windows;
using System.Windows.Input;
using ChatGroupApp.Client.Services;
using ChatGroupApp.Client.ViewModels;

namespace ChatGroupApp.Client.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;

    public LoginWindow()
    {
        InitializeComponent();
        _vm = new LoginViewModel(new ChatService());
        DataContext = _vm;
    }

    // Allow dragging borderless window
    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        => DragMove();

    private void CloseButton_Click(object sender, RoutedEventArgs e)
        => Application.Current.Shutdown();

    // PasswordBox doesn't support binding natively
    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        => _vm.Password = PasswordBox.Password;
}
