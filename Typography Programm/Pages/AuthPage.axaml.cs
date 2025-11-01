using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using System.Linq;
using Typography_Programm.Data;

namespace Typography_Programm;

public partial class AuthPage : UserControl
{
    private dynamic nav;
    public AuthPage()
    {
        InitializeComponent();
    }
    private void btnAuth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (Email.Text == string.Empty || Password.Text == string.Empty)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Error!", "All fields must be filled.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            box.ShowWindowDialogAsync(parent);
        }
        else
        {
            if (App.s_DBContext.Users.FirstOrDefault(x => x.Email == Email.Text && x.Password == Password.Text) != null)
            {
                CurrentUser.currentUser = App.s_DBContext.Users.FirstOrDefault(x => x.Email == Email.Text && x.Password == Password.Text);
                var parent = this.VisualRoot as Window;

                var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Done.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                switch (CurrentUser.currentUser.RoleId)
                {
                    case 1: nav = new AdminNavWindow(); break;
                    case 2: nav = new WorkerNavWindow(); break;
                    case 3: nav = new ClientNavWindow(); break;
                }
                nav.Show();
                parent.Close();
            }
            else
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Wrong Email or password.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                var parent = this.VisualRoot as Window;
                box.ShowWindowDialogAsync(parent);
            }
        }
    }
}