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
    public partial class AddOrderWindow : Window
    {
        public AddOrderWindow()
        {
            InitializeComponent();
            LoadWorkTypes();
            LoadClients();
            SetupEventHandlers();

            clientGrid.IsVisible = CurrentUser.currentUser?.RoleId == 1;
        }

        private void LoadWorkTypes()
        {
            var workTypes = App.s_DBContext.WorkTypes.ToList();
            cmbWorkType.ItemsSource = workTypes;
        }

        private void LoadClients()
        {
            var clients = App.s_DBContext.Users.Where(u => u.RoleId == 3).ToList();
            cmbClient.ItemsSource = clients;
        }

        private void SetupEventHandlers()
        {
            cmbWorkType.SelectionChanged += OnWorkTypeChanged;
            chkCutting.Checked += OnServiceChanged;
            chkCutting.Unchecked += OnServiceChanged;
            chkLamination.Checked += OnServiceChanged;
            chkLamination.Unchecked += OnServiceChanged;
            chkBinding.Checked += OnServiceChanged;
            chkBinding.Unchecked += OnServiceChanged;
        }

        private void OnWorkTypeChanged(object sender, SelectionChangedEventArgs e)
        {
            CalculateTotalCost();
        }

        private void OnServiceChanged(object sender, RoutedEventArgs e)
        {
            CalculateTotalCost();
        }

        private void CalculateTotalCost()
        {
            decimal totalCost = 0;

            if (cmbWorkType.SelectedItem != null)
            {
                var workType = cmbWorkType.SelectedItem;
                var priceProperty = workType.GetType().GetProperty("Price");
                if (priceProperty != null)
                {
                    totalCost += (decimal)priceProperty.GetValue(workType);
                }
            }

            if (chkCutting.IsChecked == true) totalCost += 50;
            if (chkLamination.IsChecked == true) totalCost += 100;
            if (chkBinding.IsChecked == true) totalCost += 80;

            txtTotalCost.Text = totalCost.ToString("C");
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text) ||
                cmbWorkType.SelectedItem == null ||
                dpDeadline.SelectedDate == null)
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
                var workType = cmbWorkType.SelectedItem;
                var workTypeIdProperty = workType.GetType().GetProperty("Id");
                var workTypeId = workTypeIdProperty != null ? (int)workTypeIdProperty.GetValue(workType) : 1;

                int? clientId = null;
                if (CurrentUser.currentUser?.RoleId == 1 && cmbClient.SelectedItem != null)
                {
                    var client = cmbClient.SelectedItem;
                    var clientIdProperty = client.GetType().GetProperty("Id");
                    clientId = clientIdProperty != null ? (int)clientIdProperty.GetValue(client) : null;
                }
                else if (CurrentUser.currentUser?.RoleId == 3)
                {
                    clientId = CurrentUser.currentUser.Id;
                }

                var newOrder = new Order
                {
                    Id = App.s_DBContext.Orders.Any() ? App.s_DBContext.Orders.Max(o => o.Id) + 1 : 1,
                    Description = txtDescription.Text,
                    ClientId = clientId,
                    EmployeeId = null,
                    WorkTypeId = workTypeId,
                    TotalCost = decimal.Parse(txtTotalCost.Text.Replace("$", "").Replace("ˆ", "").Trim()),
                    CreatedDate = DateTime.Now,
                    Deadline = DateOnly.FromDateTime(dpDeadline.SelectedDate.Value.DateTime),
                    ActualCompletionDate = null
                };

                App.s_DBContext.Orders.Add(newOrder);
                App.s_DBContext.SaveChanges();

                CreateOrderStatuses(newOrder.Id);

                this.Close();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to create order: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
            }
        }

        private void CreateOrderStatuses(int orderId)
        {
            try
            {
                var orderStatus = new OrderStatus()
                {
                    OrderId = orderId,
                    StatusId = 1,
                    SubstatusId = 3,
                    CreatedAt = DateTime.Now
                };

                App.s_DBContext.OrderStatuses.Add(orderStatus);
                App.s_DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating order status: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}