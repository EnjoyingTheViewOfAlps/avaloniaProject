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
    public partial class CuttingStageWindow : Window
    {
        private int _orderId;

        public CuttingStageWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderInfo();
            LoadResourceInfo();
        }

        private void LoadOrderInfo()
        {
            var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
            if (order != null)
            {
                txtOrderInfo.Text = $"Order #{_orderId}: {order.Description}\n\nComplete the cutting stage?";
            }
        }

        private void LoadResourceInfo()
        {
            var cuttingResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Cutting") || r.Name.Contains("Blade"));
            if (cuttingResource != null)
            {
                txtResourceInfo.Text = $"Available: {cuttingResource.CurrentQuantity} units\nMin quantity: {cuttingResource.MinQuantity} units";
            }
        }

        private async void btnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtCuttingUsage.Text, out decimal usage) || usage < 0)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "Please enter valid usage amount.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                await box.ShowWindowDialogAsync(this);
                return;
            }

            try
            {
                var currentStage = App.s_DBContext.OrderStatuses
                    .FirstOrDefault(os => os.OrderId == _orderId && os.StatusId == 5 && os.SubstatusId == 2);

                if (currentStage != null)
                {
                    var cuttingResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Cutting") || r.Name.Contains("Blade"));
                    if (cuttingResource != null && usage > 0)
                    {
                        if (cuttingResource.CurrentQuantity < usage)
                        {
                            var box = MessageBoxManager.GetMessageBoxStandard("Error",
                                $"Not enough resources. Available: {cuttingResource.CurrentQuantity}",
                                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                MsBox.Avalonia.Enums.Icon.Error);
                            await box.ShowWindowDialogAsync(this);
                            return;
                        }
                        cuttingResource.CurrentQuantity -= usage;
                    }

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
                        "Cutting stage not found or not in progress.",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await box.ShowWindowDialogAsync(this);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to complete cutting stage: {ex.Message}",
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