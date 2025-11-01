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
using Typography_Programm.Views;

namespace Typography_Programm;

public partial class OrdersPage : UserControl
{
    public OrdersPage()
    {
        InitializeComponent();
        LoadOrders();
    }

    private void LoadOrders()
    {
        var orders = App.s_DBContext.Orders.ToList();
        var workTypes = App.s_DBContext.WorkTypes.ToList();
        var orderStatuses = App.s_DBContext.OrderStatuses.ToList();
        var statuses = App.s_DBContext.Statuses.ToList();

        if (CurrentUser.currentUser?.RoleId == 3)
        {
            orders = orders.Where(o => o.ClientId == CurrentUser.currentUser.Id).ToList();
        }

        var orderData = new List<dynamic>();

        foreach (var order in orders)
        {
            var firstStatus = orderStatuses
                .Where(os => os.OrderId == order.Id)
                .OrderBy(os => os.CreatedAt)
                .FirstOrDefault();

            var statusName = "Unknown";
            var currentStatusId = 0;
            if (firstStatus != null)
            {
                var status = statuses.FirstOrDefault(s => s.Id == firstStatus.StatusId);
                statusName = status?.Name ?? "Unknown";
                currentStatusId = (int)firstStatus.StatusId;
            }

            var workType = workTypes.FirstOrDefault(wt => wt.Id == order.WorkTypeId);

            var canAccept = (CurrentUser.currentUser?.RoleId == 2 && currentStatusId == 1);
            var canEdit = CurrentUser.currentUser?.RoleId == 1;
            var canDelete = CurrentUser.currentUser?.RoleId == 1;

            orderData.Add(new
            {
                Id = order.Id,
                Description = order.Description,
                WorkTypeName = workType?.Name ?? "Unknown",
                TotalCost = order.TotalCost,
                CreatedDate = order.CreatedDate,
                Deadline = order.Deadline,
                CurrentStatus = statusName,
                CanAccept = canAccept,
                CanEdit = canEdit,
                CanDelete = canDelete
            });
        }

        ordersGrid.ItemsSource = orderData;
    }

    private async void btnAccept_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int orderId)
        {
            try
            {
                var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order == null)
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Error", "Order not found",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    var parent = this.VisualRoot as Window;
                    await box.ShowWindowDialogAsync(parent);
                    return;
                }

                var currentStatus = App.s_DBContext.OrderStatuses
                    .FirstOrDefault(os => os.OrderId == orderId && os.StatusId == 1 && os.SubstatusId == 3);

                if (currentStatus == null)
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Error", "This order cannot be accepted",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    var parent = this.VisualRoot as Window;
                    await box.ShowWindowDialogAsync(parent);
                    return;
                }

                var acceptWindow = new AcceptOrderWindow(orderId);
                var parentWindow = this.VisualRoot as Window;
                var result = await acceptWindow.ShowDialog<bool>(parentWindow);

                if (result)
                {
                    currentStatus.SubstatusId = 1;
                    currentStatus.CreatedAt = DateTime.Now;

                    var acceptedStatus = App.s_DBContext.OrderStatuses
                        .FirstOrDefault(os => os.OrderId == orderId && os.StatusId == 2 && os.SubstatusId == 3);

                    if (acceptedStatus != null)
                    {
                        acceptedStatus.SubstatusId = 1;
                        acceptedStatus.CreatedAt = DateTime.Now;
                    }

                    var nextStage = App.s_DBContext.OrderStatuses
                        .FirstOrDefault(os => os.OrderId == orderId && os.StatusId == 3 && os.SubstatusId == 3);

                    if (nextStage != null)
                    {
                        nextStage.SubstatusId = 2;
                        nextStage.CreatedAt = DateTime.Now;
                    }
                    order.EmployeeId = CurrentUser.currentUser.Id;

                    App.s_DBContext.SaveChanges();

                    var successBox = MessageBoxManager.GetMessageBoxStandard("Success", "Order accepted successfully!",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                    await successBox.ShowWindowDialogAsync(parentWindow);

                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                var errorBox = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to accept order: {ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                var parent = this.VisualRoot as Window;
                await errorBox.ShowWindowDialogAsync(parent);
            }
        }
    }
    private async void btnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int orderId)
        {
            var editWindow = new EditOrderWindow(orderId);
            var parent = this.VisualRoot as Window;
            await editWindow.ShowDialog(parent);

            LoadOrders();
        }
    }
    private async void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int orderId)
        {
            var confirmBox = MessageBoxManager.GetMessageBoxStandard("Confirm Delete",
                $"Are you sure you want to delete order {orderId}?",
                MsBox.Avalonia.Enums.ButtonEnum.YesNo,
                MsBox.Avalonia.Enums.Icon.Warning);

            var parent = this.VisualRoot as Window;
            var result = await confirmBox.ShowWindowDialogAsync(parent);

            if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
            {
                try
                {
                    var orderToDelete = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == orderId);
                    if (orderToDelete != null)
                    {
                        var statusesToDelete = App.s_DBContext.OrderStatuses.Where(os => os.OrderId == orderId).ToList();
                        foreach (var status in statusesToDelete)
                        {
                            App.s_DBContext.OrderStatuses.Remove(status);
                        }

                        App.s_DBContext.Orders.Remove(orderToDelete);
                        App.s_DBContext.SaveChanges();

                        var successBox = MessageBoxManager.GetMessageBoxStandard("Success", "Order deleted successfully!",
                            MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                        await successBox.ShowWindowDialogAsync(parent);

                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    var errorBox = MessageBoxManager.GetMessageBoxStandard("Error", $"Failed to delete order: {ex.Message}",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    await errorBox.ShowWindowDialogAsync(parent);
                }
            }
        }
    }
}