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
    public partial class EditUserWindow : Window
    {
        private int _userId;

        public EditUserWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadUserData();
            LoadRoles();
        }

        private void LoadUserData()
        {
            try
            {
                var user = App.s_DBContext.Users.FirstOrDefault(u => u.Id == _userId);
                if (user != null)
                {
                    txtLastName.Text = user.LastName;
                    txtFirstName.Text = user.FirstName;
                    txtSurname.Text = user.Surname ?? "";
                    txtEmail.Text = user.Email ?? "";
                    txtPhone.Text = user.Phone ?? "";
                    txtPassword.Text = user.Password ?? "";
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to load user data: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                box.ShowWindowDialogAsync(this);
            }
        }

        private void LoadRoles()
        {
            try
            {
                var roles = App.s_DBContext.Roles.ToList();
                cmbRole.ItemsSource = roles;

                // Устанавливаем текущую роль пользователя
                var user = App.s_DBContext.Users.FirstOrDefault(u => u.Id == _userId);
                if (user != null && user.RoleId.HasValue)
                {
                    var currentRole = roles.FirstOrDefault(r => r.Id == user.RoleId.Value);
                    if (currentRole != null)
                    {
                        cmbRole.SelectedItem = currentRole;
                    }
                }
            }
            catch (Exception)
            {
                // Заглушка для тестирования
                var roles = new[]
                {
                    new { Id = 1, Name = "Admin" },
                    new { Id = 2, Name = "Employee" },
                    new { Id = 3, Name = "Client" }
                };
                cmbRole.ItemsSource = roles;
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedItem == null)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please fill all required fields.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            try
            {
                var user = App.s_DBContext.Users.FirstOrDefault(u => u.Id == _userId);
                if (user != null)
                {
                    var role = cmbRole.SelectedItem;
                    var roleIdProperty = role.GetType().GetProperty("Id");
                    var roleId = roleIdProperty != null ? (int)roleIdProperty.GetValue(role) : 3;

                    user.LastName = txtLastName.Text;
                    user.FirstName = txtFirstName.Text;
                    user.Surname = txtSurname.Text;
                    user.Email = txtEmail.Text;
                    user.Phone = txtPhone.Text;
                    user.Password = txtPassword.Text;
                    user.RoleId = roleId;

                    App.s_DBContext.SaveChanges();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to update user: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}