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
    public partial class DesignStageWindow : Window
    {
        private int _orderId;

        public DesignStageWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderInfo();
        }

        private void LoadOrderInfo()
        {
            var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
            if (order != null)
            {
                txtOrderInfo.Text = $"Order #{_orderId}: {order.Description}\n\nComplete the design stage?";
            }
        }

        private async void btnComplete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var currentStage = App.s_DBContext.OrderStatuses
                    .FirstOrDefault(os => os.OrderId == _orderId && os.StatusId == 3 && os.SubstatusId == 2);

                if (currentStage != null)
                {
                    currentStage.SubstatusId = 1;
                    currentStage.CreatedAt = DateTime.Now;

                    var nextStage = App.s_DBContext.OrderStatuses
                        .Where(os => os.OrderId == _orderId && os.SubstatusId == 3)
                        .OrderBy(os => os.CreatedAt)
                        .FirstOrDefault();

                    if (nextStage != null)
                    {
                        nextStage.SubstatusId = 2;
                        nextStage.CreatedAt = DateTime.Now;
                    }

                    App.s_DBContext.SaveChanges();
                    this.Close();
                }
                else
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Error",
                        "Design stage not found or not in progress.",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await box.ShowWindowDialogAsync(this);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to complete design stage: {ex.Message}",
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