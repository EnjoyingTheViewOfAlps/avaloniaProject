using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Net;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm.Views
{
    public partial class EditOrderWindow : Window
    {
        private int _orderId;

        public EditOrderWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderData();
            LoadWorkTypes();
            LoadClients();
        }

        private void LoadOrderData()
        {
            try
            {
                var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
                if (order != null)
                {
                    txtDescription.Text = order.Description;
                    txtTotalCost.Text = order.TotalCost.ToString();

                    if (order.Deadline.HasValue)
                    {
                        dpDeadline.SelectedDate = new DateTimeOffset(order.Deadline.Value.ToDateTime(TimeOnly.MinValue));
                    }
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to load order data: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                box.ShowWindowDialogAsync(this);
            }
        }

        private void LoadWorkTypes()
        {
            try
            {
                var workTypes = App.s_DBContext.WorkTypes.ToList();
                cmbWorkType.ItemsSource = workTypes;

                var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
                if (order != null)
                {
                    var currentWorkType = workTypes.FirstOrDefault(wt => wt.Id == order.WorkTypeId);
                    if (currentWorkType != null)
                    {
                        cmbWorkType.SelectedItem = currentWorkType;
                    }
                }
            }
            catch (Exception)
            {
                // Заглушка для тестирования
                cmbWorkType.ItemsSource = new[]
                {
                    new { Id = 1, Name = "Printing", Price = 100m },
                    new { Id = 2, Name = "Design", Price = 200m }
                };
            }
        }

        private void LoadClients()
        {
            try
            {
                var clients = App.s_DBContext.Users.Where(u => u.RoleId == 3).ToList();
                cmbClient.ItemsSource = clients;

                var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
                if (order != null && order.ClientId.HasValue)
                {
                    var currentClient = clients.FirstOrDefault(c => c.Id == order.ClientId.Value);
                    if (currentClient != null)
                    {
                        cmbClient.SelectedItem = currentClient;
                    }
                }
            }
            catch (Exception)
            {
                // Заглушка для тестирования
                cmbClient.ItemsSource = new[]
                {
                    new { Id = 1, LastName = "Ivanov", FirstName = "Ivan" },
                    new { Id = 2, LastName = "Petrov", FirstName = "Petr" }
                };
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text) ||
                cmbWorkType.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtTotalCost.Text) ||
                dpDeadline.SelectedDate == null)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please fill all required fields.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            if (!decimal.TryParse(txtTotalCost.Text, out decimal totalCost))
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please enter valid total cost.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            try
            {
                var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
                if (order != null)
                {
                    var workType = cmbWorkType.SelectedItem;
                    var workTypeIdProperty = workType.GetType().GetProperty("Id");
                    var workTypeId = workTypeIdProperty != null ? (int)workTypeIdProperty.GetValue(workType) : 1;

                    var client = cmbClient.SelectedItem;
                    int? clientId = null;
                    if (client != null)
                    {
                        var clientIdProperty = client.GetType().GetProperty("Id");
                        clientId = clientIdProperty != null ? (int)clientIdProperty.GetValue(client) : null;
                    }

                    order.Description = txtDescription.Text;
                    order.WorkTypeId = workTypeId;
                    order.TotalCost = totalCost;
                    order.Deadline = DateOnly.FromDateTime(dpDeadline.SelectedDate.Value.DateTime);
                    order.ClientId = clientId;

                    App.s_DBContext.SaveChanges();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to update order: {ex.Message}",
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