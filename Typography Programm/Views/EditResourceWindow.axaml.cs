using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Xml.Linq;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm.Views
{
    public partial class EditResourceWindow : Window
    {
        private int _resourceId;

        public EditResourceWindow(int resourceId)
        {
            InitializeComponent();
            _resourceId = resourceId;
            LoadResourceData();
        }

        private void LoadResourceData()
        {
            try
            {
                var resource = App.s_DBContext.Resources.FirstOrDefault(r => r.Id == _resourceId);
                if (resource != null)
                {
                    txtName.Text = resource.Name;
                    txtCurrentQuantity.Text = resource.CurrentQuantity.ToString();
                    txtMinQuantity.Text = resource.MinQuantity.ToString();
                    txtCost.Text = resource.Cost?.ToString() ?? "";

                    if (resource.OrderDate.HasValue)
                    {
                        dpOrderDate.SelectedDate = new DateTimeOffset(resource.OrderDate.Value.ToDateTime(TimeOnly.MinValue));
                    }

                    if (resource.ExpirationDate.HasValue)
                    {
                        dpExpirationDate.SelectedDate = new DateTimeOffset(resource.ExpirationDate.Value.ToDateTime(TimeOnly.MinValue));
                    }
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to load resource data: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                box.ShowWindowDialogAsync(this);
            }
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

            if (!decimal.TryParse(txtCurrentQuantity.Text, out decimal currentQuantity) ||
                !decimal.TryParse(txtMinQuantity.Text, out decimal minQuantity) ||
                !decimal.TryParse(txtCost.Text, out decimal cost))
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please enter valid numeric values for quantity and cost.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            try
            {
                var resource = App.s_DBContext.Resources.FirstOrDefault(r => r.Id == _resourceId);
                if (resource != null)
                {
                    resource.Name = txtName.Text;
                    resource.CurrentQuantity = currentQuantity;
                    resource.MinQuantity = minQuantity;
                    resource.Cost = cost;
                    resource.OrderDate = dpOrderDate.SelectedDate?.DateTime != null
                        ? DateOnly.FromDateTime(dpOrderDate.SelectedDate.Value.DateTime)
                        : DateOnly.FromDateTime(DateTime.Now);
                    resource.ExpirationDate = dpExpirationDate.SelectedDate?.DateTime != null
                        ? DateOnly.FromDateTime(dpExpirationDate.SelectedDate.Value.DateTime)
                        : null;

                    App.s_DBContext.SaveChanges();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to update resource: {ex.Message}",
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