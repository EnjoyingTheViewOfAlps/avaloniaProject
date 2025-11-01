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
    public partial class AddResourceWindow : Window
    {
        public AddResourceWindow()
        {
            InitializeComponent();
            dpOrderDate.SelectedDate = DateTimeOffset.Now;
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCurrentQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtMinQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtCost.Text))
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
                var newResource = new Resource
                {
                    Id = App.s_DBContext.Resources.Any() ? App.s_DBContext.Resources.Max(r => r.Id) + 1 : 1,
                    Name = txtName.Text,
                    CurrentQuantity = decimal.Parse(txtCurrentQuantity.Text),
                    MinQuantity = decimal.Parse(txtMinQuantity.Text),
                    Cost = decimal.Parse(txtCost.Text),
                    OrderDate = dpOrderDate.SelectedDate?.DateTime != null
                        ? DateOnly.FromDateTime(dpOrderDate.SelectedDate.Value.DateTime)
                        : DateOnly.FromDateTime(DateTime.Now),
                    ExpirationDate = dpExpirationDate.SelectedDate?.DateTime != null
                        ? DateOnly.FromDateTime(dpExpirationDate.SelectedDate.Value.DateTime)
                        : null
                };

                App.s_DBContext.Resources.Add(newResource);
                App.s_DBContext.SaveChanges();

                this.Close();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to add resource: {ex.Message}",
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