using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Typography_Programm.Data;
using Typography_Programm.Views;

namespace Typography_Programm;

public partial class ClientNavWindow : Window
{
    public ClientNavWindow()
    {
        InitializeComponent();
        UpdateWelcomeText();
    }
    private void UpdateWelcomeText()
    {
        txtWelcome.Text = $"Hello, {CurrentUser.currentUser.LastName} {CurrentUser.currentUser.FirstName} {CurrentUser.currentUser.Surname}";
    }

    public void btnCreateOrder_click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!(MainContentControl.Content is CreateOrderPage))
            MainContentControl.Content = new CreateOrderPage();
    }
    public void btnShowOrders_click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!(MainContentControl.Content is OrdersPage))
            MainContentControl.Content = new OrdersPage();
    }
    public void btnLogout_click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        CurrentUser.currentUser = null;
        var parent = this.VisualRoot as Window;
        var toMainWindow = new MainWindow();
        toMainWindow.Show();
        parent.Close();
    }
}