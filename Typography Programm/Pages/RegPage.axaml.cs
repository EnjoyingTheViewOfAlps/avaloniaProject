using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using System;
using System.Linq;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm;

public partial class RegPage : UserControl
{
    public RegPage()
    {
        InitializeComponent();
    }

    private void btnReg_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!(secondName.Text == string.Empty
            || firstName.Text == string.Empty
            || surName.Text == string.Empty
            || passWord.Text == string.Empty
            || Email.Text == string.Empty
            || phoneNumber.Text == string.Empty))
        {
            if (passWord.Text.Length >= 8)
            {
                var newUser = new User()
                {
                    Id = App.s_DBContext.Users.Any() == false ? 1 : Convert.ToInt32(App.s_DBContext.Users.Max(x => x.Id).ToString()) + 1,
                    FirstName = firstName.Text,
                    Surname = surName.Text,
                    LastName = secondName.Text,
                    Email = Email.Text,
                    Phone = phoneNumber.Text,
                    Password = passWord.Text,
                    RoleId = 3
                };

                CurrentUser.currentUser = newUser;

                App.s_DBContext.Users.Add(newUser);
                App.s_DBContext.SaveChanges();

                var parent = this.VisualRoot as Window;
                var nav = new ClientNavWindow();
                nav.Show();
                parent.Close();
            }
            else
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Password should be at least 8 characters.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                var parent = this.VisualRoot as Window;
                box.ShowWindowDialogAsync(parent);
            }
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Error!", "All fields must be filled.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            box.ShowWindowDialogAsync(parent);
        }
    }
}