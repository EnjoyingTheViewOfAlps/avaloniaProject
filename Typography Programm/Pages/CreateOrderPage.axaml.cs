using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using System;
using System.Collections.Generic;
using System.Linq;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm;

public partial class CreateOrderPage : UserControl
{
    private List<OrderStatus> _statuses = new List<OrderStatus>();
    private int _clientId;
    public CreateOrderPage()
    {
        InitializeComponent();
        LoadWorkTypes();

        cmbWorkType.SelectionChanged += OnWorkTypeChanged;
        chkCutting.Checked += OnAdditionalServiceChanged;
        chkCutting.Unchecked += OnAdditionalServiceChanged;
        chkLamination.Checked += OnAdditionalServiceChanged;
        chkLamination.Unchecked += OnAdditionalServiceChanged;
        chkBinding.Checked += OnAdditionalServiceChanged;
        chkBinding.Unchecked += OnAdditionalServiceChanged;
    }
    private void LoadWorkTypes()
    {
        var workTypes = App.s_DBContext.WorkTypes.ToList();
        cmbWorkType.ItemsSource = workTypes;
    }

    private void OnWorkTypeChanged(object sender, SelectionChangedEventArgs e)
    {
        CalculateTotalCost();
    }

    private void OnAdditionalServiceChanged(object sender, RoutedEventArgs e)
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

        txtTotalCost.Text = totalCost.ToString("0.00");
    }

    private async void btnCreate_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDescription.Text))
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Description is required.",
                MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            await box.ShowWindowDialogAsync(parent);
            return;
        }

        if (cmbWorkType.SelectedItem == null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Please select work type.",
                MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            await box.ShowWindowDialogAsync(parent);
            return;
        }

        if (dpDeadline.SelectedDate == null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Error!", "Please select deadline.",
                MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            await box.ShowWindowDialogAsync(parent);
            return;
        }

        try
        {
            var workType = cmbWorkType.SelectedItem;
            var idProperty = workType.GetType().GetProperty("Id");
            var workTypeId = idProperty != null ? (int)idProperty.GetValue(workType) : 1;

            var newOrder = new Order()
            {
                Id = App.s_DBContext.Orders.Any() ? App.s_DBContext.Orders.Max(x => x.Id) + 1 : 1,
                Description = txtDescription.Text,
                ClientId = CurrentUser.currentUser?.Id,
                EmployeeId = null,
                WorkTypeId = workTypeId,
                TotalCost = decimal.Parse(txtTotalCost.Text),
                CreatedDate = DateTime.Now,
                Deadline = DateOnly.FromDateTime(dpDeadline.SelectedDate.Value.DateTime),
                ActualCompletionDate = null
            };

            App.s_DBContext.Orders.Add(newOrder);
            App.s_DBContext.SaveChanges();

            CreateOrderStatuses(newOrder.Id);

            var parentWindow = this.VisualRoot as Window;

            ClearForm();
        }
        catch (Exception ex)
        {
            var boxError = MessageBoxManager.GetMessageBoxStandard("Error!", $"Failed to create order: {ex}",
                MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            var parent = this.VisualRoot as Window;
            await boxError.ShowWindowDialogAsync(parent);
        }
    }

    private void CreateOrderStatuses(int orderId)
    {
        try
        {
            var maxId = App.s_DBContext.OrderStatuses.Any()
                ? App.s_DBContext.OrderStatuses.Max(x => x.Id)
                : 0;

            var statuses = new List<(int statusId, string statusName)>
        {
            (1, "Ожидание принятия"),
            (2, "Принят"),
            (3, "Дизайн"),
            (4, "Печать")
        };

            if (chkCutting.IsChecked == true)
                statuses.Add((5, "Резка"));
            if (chkLamination.IsChecked == true)
                statuses.Add((6, "Ламинирование"));
            if (chkBinding.IsChecked == true)
                statuses.Add((7, "Скрепление"));
            statuses.Add((8, "Завершен"));

            int currentId = maxId + 1;

            foreach (var (statusId, statusName) in statuses)
            {
                var orderStatus = new OrderStatus()
                {
                    Id = currentId,
                    OrderId = orderId,
                    StatusId = statusId,
                    SubstatusId = 3,
                    CreatedAt = DateTime.Now
                };

                App.s_DBContext.OrderStatuses.Add(orderStatus);
                currentId++;
            }

            App.s_DBContext.SaveChanges();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating order statuses: {ex.Message}");
            throw;
        }
    }
    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        ClearForm();
    }
    private void ClearForm()
    {
        txtDescription.Text = string.Empty;
        cmbWorkType.SelectedIndex = -1;
        chkCutting.IsChecked = false;
        chkLamination.IsChecked = false;
        chkBinding.IsChecked = false;
        txtTotalCost.Text = "0.00";
        dpDeadline.SelectedDate = null;
    }
}