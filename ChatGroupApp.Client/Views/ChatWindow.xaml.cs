using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ChatGroupApp.Client.ViewModels;

namespace ChatGroupApp.Client.Views;

public partial class ChatWindow : Window
{
    public ChatWindow()
    {
        InitializeComponent();

        // Auto-scroll when messages change
        if (DataContext is ChatViewModel vm)
            vm.Messages.CollectionChanged += (_, _) => ScrollToBottom();
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        if (DataContext is ChatViewModel vm)
            vm.Messages.CollectionChanged += (_, _) => ScrollToBottom();
    }

    private void ScrollToBottom()
    {
        Dispatcher.BeginInvoke(() =>
        {
            MsgScroll.ScrollToEnd();
        });
    }

    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        => DragMove();

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
        => Application.Current.Shutdown();

    private void MinimizeBtn_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState.Minimized;

    // Send on Enter key (Shift+Enter = newline)
    private void MsgInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Return && Keyboard.Modifiers != ModifierKeys.Shift)
        {
            if (DataContext is ChatViewModel vm)
                vm.SendCommand.Execute(null);
            e.Handled = true;
        }
    }
}
