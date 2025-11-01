using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Typography_Programm.Data;
using Typography_Programm.Views;

namespace Typography_Programm;

public partial class WorkerNavWindow : Window
{
    public WorkerNavWindow()
    {
        InitializeComponent();
        UpdateWelcomeText();

        btnAllOrders.Click += btnAllOrders_Click;
        btnMyOrders.Click += btnMyOrders_Click;
        btnViewUsers.Click += btnViewUsers_Click;
        btnViewResources.Click += btnViewResources_Click;
    }

    private void UpdateWelcomeText()
    {
        txtWelcome.Text = $"Hello, {CurrentUser.currentUser.LastName} {CurrentUser.currentUser.FirstName}";
    }

    private void btnAllOrders_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new OrdersPage();
    }

    private void btnMyOrders_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new WorkerOrdersPage();
    }

    private void btnViewUsers_Click(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new UsersPage();
    }

    private void btnViewResources_Click(object? sender, RoutedEventArgs e)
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