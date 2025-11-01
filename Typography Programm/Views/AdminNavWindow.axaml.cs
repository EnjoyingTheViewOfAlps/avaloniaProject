using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Typography_Programm.Data;
using Typography_Programm.Views;

namespace Typography_Programm;

public partial class AdminNavWindow : Window
{
    public AdminNavWindow()
    {
        InitializeComponent();
        UpdateWelcomeText();
        SetupEventHandlers();
    }

    private void UpdateWelcomeText()
    {
        txtWelcome.Text = $"Hello, {CurrentUser.currentUser.LastName} {CurrentUser.currentUser.FirstName} {CurrentUser.currentUser.Surname}";
    }

    private void SetupEventHandlers()
    {
        btnViewAllOrders.Click += btnViewAllOrders_Click;
        btnViewAllUsers.Click += btnViewAllUsers_Click;
        btnViewAllResources.Click += btnViewAllResources_Click;
    }

    private void btnViewAllOrders_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new OrdersPage();
    }

    private void btnViewAllUsers_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new UsersPage();
    }

    private void btnViewAllResources_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new ResourcesPage();
    }

    public void btnLogout_click(object? sender, RoutedEventArgs e)
    {
        CurrentUser.currentUser = null;
        var parent = this.VisualRoot as Window;
        var toMainWindow = new MainWindow();
        toMainWindow.Show();
        parent.Close();
    }
}