using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Collections.Generic;
using Typography_Programm.Data;
using Typography_Programm.Models;

namespace Typography_Programm.Views
{
    public partial class WorkerOrdersPage : UserControl
    {
        public WorkerOrdersPage()
        {
            InitializeComponent();
            LoadMyOrders();
        }

        private void LoadMyOrders()
        {
            var orders = App.s_DBContext.Orders
                .Where(o => o.EmployeeId == CurrentUser.currentUser.Id)
                .ToList();

            var workTypes = App.s_DBContext.WorkTypes.ToList();
            var orderStatuses = App.s_DBContext.OrderStatuses.ToList();
            var statuses = App.s_DBContext.Statuses.ToList();

            var orderData = new List<dynamic>();

            foreach (var order in orders)
            {
                var currentStage = orderStatuses
                    .Where(os => os.OrderId == order.Id && (os.SubstatusId == 2 || os.SubstatusId == 3))
                    .OrderBy(os => os.CreatedAt)
                    .FirstOrDefault();

                var stageName = "Unknown";
                var stageId = 0;
                if (currentStage != null)
                {
                    var status = statuses.FirstOrDefault(s => s.Id == currentStage.StatusId);
                    stageName = status?.Name ?? "Unknown";
                    stageId = (int)currentStage.StatusId;
                }

                var workType = workTypes.FirstOrDefault(wt => wt.Id == order.WorkTypeId);
                var canProcess = currentStage != null;

                orderData.Add(new
                {
                    Id = order.Id,
                    Description = order.Description,
                    WorkTypeName = workType?.Name ?? "Unknown",
                    CurrentStage = stageName,
                    Deadline = order.Deadline,
                    CanProcess = canProcess
                });
            }
            ordersGrid.ItemsSource = orderData;
        }
    

        private async void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int orderId)
            {
                try
                {
                    var currentStatus = App.s_DBContext.OrderStatuses
                        .Where(os => os.OrderId == orderId)
                        .OrderByDescending(os => os.CreatedAt)
                        .FirstOrDefault();

                    if (currentStatus != null)
                    {
                        switch (currentStatus.StatusId)
                        {
                            case 3:
                                var designWindow = new DesignStageWindow(orderId);
                                var parent = this.VisualRoot as Window;
                                await designWindow.ShowDialog(parent);
                                break;

                            case 4:
                                var printWindow = new PrintStageWindow(orderId);
                                parent = this.VisualRoot as Window;
                                await printWindow.ShowDialog(parent);
                                break;

                            case 5:
                                var cuttingWindow = new CuttingStageWindow(orderId);
                                parent = this.VisualRoot as Window;
                                await cuttingWindow.ShowDialog(parent);
                                break;

                            case 6:
                                var laminationWindow = new LaminationStageWindow(orderId);
                                parent = this.VisualRoot as Window;
                                await laminationWindow.ShowDialog(parent);
                                break;

                            case 7:
                                var bindingWindow = new BindingStageWindow(orderId);
                                parent = this.VisualRoot as Window;
                                await bindingWindow.ShowDialog(parent);
                                break;

                            default:
                                var box = MessageBoxManager.GetMessageBoxStandard("Info",
                                    "No specific action required for this stage.",
                                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                    MsBox.Avalonia.Enums.Icon.Info);
                                await box.ShowWindowDialogAsync(this.VisualRoot as Window);
                                break;
                        }

                        LoadMyOrders();
                    }
                }
                catch (Exception ex)
                {
                    var errorBox = MessageBoxManager.GetMessageBoxStandard("Error",
                        $"Failed to process order: {ex.Message}",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await errorBox.ShowWindowDialogAsync(this.VisualRoot as Window);
                }
            }
        }
    }
}