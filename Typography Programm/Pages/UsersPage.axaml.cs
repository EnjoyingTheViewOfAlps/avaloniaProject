using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using System;
using System.Linq;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm.Views
{
    public partial class UsersPage : UserControl
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var users = App.s_DBContext.Users.ToList();
                var roles = App.s_DBContext.Roles.ToList();

                usersGrid.ItemsSource = users.Select(u => new
                {
                    u.Id,
                    u.LastName,
                    u.FirstName,
                    u.Surname,
                    u.Email,
                    u.Phone,
                    Role = roles.FirstOrDefault(r => r.Id == u.RoleId)
                }).ToList();
            }
            catch (Exception ex)
            {
                // Заглушка для тестирования
                var testUsers = new[]
                {
                    new
                    {
                        Id = 1,
                        LastName = "Ivanov",
                        FirstName = "Ivan",
                        Surname = "Ivanovich",
                        Email = "ivanov@mail.com",
                        Phone = "+79991234567",
                        Role = new { Id = 1, Name = "Admin" }
                    },
                    new
                    {
                        Id = 2,
                        LastName = "Petrov",
                        FirstName = "Petr",
                        Surname = "Petrovich",
                        Email = "petrov@mail.com",
                        Phone = "+79997654321",
                        Role = new { Id = 2, Name = "Employee" }
                    }
                };

                usersGrid.ItemsSource = testUsers;
            }
        }

        private async void btnAdd_Click(object? sender, RoutedEventArgs e)
        {
            var addWindow = new AddUserWindow();
            var parent = this.VisualRoot as Window;
            await addWindow.ShowDialog(parent);

            LoadUsers();
        }

        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                var editWindow = new EditUserWindow(userId);
                var parent = this.VisualRoot as Window;
                await editWindow.ShowDialog(parent);

                LoadUsers();
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                var confirmBox = MessageBoxManager.GetMessageBoxStandard("Confirm Delete",
                    $"Are you sure you want to delete user {userId}?",
                    MsBox.Avalonia.Enums.ButtonEnum.YesNo,
                    MsBox.Avalonia.Enums.Icon.Warning);

                var parent = this.VisualRoot as Window;
                var result = await confirmBox.ShowWindowDialogAsync(parent);

                if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
                {
                    try
                    {
                        var userToDelete = App.s_DBContext.Users.FirstOrDefault(u => u.Id == userId);
                        if (userToDelete != null)
                        {
                            App.s_DBContext.Users.Remove(userToDelete);
                            App.s_DBContext.SaveChanges();

                            var successBox = MessageBoxManager.GetMessageBoxStandard("Success",
                                "User deleted successfully!",
                                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                MsBox.Avalonia.Enums.Icon.Success);
                            await successBox.ShowWindowDialogAsync(parent);

                            LoadUsers(); // Обновляем список
                        }
                    }
                    catch (Exception ex)
                    {
                        var errorBox = MessageBoxManager.GetMessageBoxStandard("Error",
                            $"Failed to delete user: {ex.Message}",
                            MsBox.Avalonia.Enums.ButtonEnum.Ok,
                            MsBox.Avalonia.Enums.Icon.Error);
                        await errorBox.ShowWindowDialogAsync(parent);
                    }
                }
            }
        }
    }
}