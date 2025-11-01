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
    public partial class OrderResourcesWindow : Window
    {
        public OrderResourcesWindow()
        {
            InitializeComponent();
            LoadResources();
            cmbResource.SelectionChanged += OnResourceChanged;
        }

        private void LoadResources()
        {
            try
            {
                var resources = App.s_DBContext.Resources.ToList();
                cmbResource.ItemsSource = resources;
            }
            catch (Exception ex)
            {
                // Заглушка для тестирования
                cmbResource.ItemsSource = new[]
                {
                    new { Id = 1, Name = "Paper A4", Cost = 250.75m },
                    new { Id = 2, Name = "Ink Black", Cost = 1500.00m }
                };
            }
        }

        private void OnResourceChanged(object sender, SelectionChangedEventArgs e)
        {
            CalculateTotalCost();
        }

        private void CalculateTotalCost()
        {
            if (cmbResource.SelectedItem != null && !string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                var resource = cmbResource.SelectedItem;
                var costProperty = resource.GetType().GetProperty("Cost");
                var quantityProperty = resource.GetType().GetProperty("CurrentQuantity");

                if (costProperty != null && decimal.TryParse(txtQuantity.Text, out decimal quantity))
                {
                    var cost = (decimal)costProperty.GetValue(resource);
                    var totalCost = cost * quantity;
                    txtTotalCost.Text = totalCost.ToString("C");
                }
            }
        }

        private async void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cmbResource.SelectedItem == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please select resource and enter quantity.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal quantity) || quantity <= 0)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please enter valid quantity.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            try
            {
                var resource = cmbResource.SelectedItem;
                var idProperty = resource.GetType().GetProperty("Id");
                var resourceId = idProperty != null ? (int)idProperty.GetValue(resource) : 0;

                var dbResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Id == resourceId);
                if (dbResource != null)
                {
                    dbResource.CurrentQuantity += quantity;
                    dbResource.OrderDate = DateOnly.FromDateTime(DateTime.Now);

                    App.s_DBContext.SaveChanges();

                    var box = MessageBoxManager.GetMessageBoxStandard("Success",
                        $"Successfully ordered {quantity} units of {dbResource.Name}",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Success);
                    await box.ShowWindowDialogAsync(this);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to order resource: {ex.Message}",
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