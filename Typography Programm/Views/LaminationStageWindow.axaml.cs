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
    public partial class LaminationStageWindow : Window
    {
        private int _orderId;

        public LaminationStageWindow(int orderId)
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
                txtOrderInfo.Text = $"Order #{_orderId}: {order.Description}\n\nComplete the lamination stage?";
            }
        }

        private void LoadResourceInfo()
        {
            var laminationResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Lamination") || r.Name.Contains("Film"));
            if (laminationResource != null)
            {
                txtResourceInfo.Text = $"Available: {laminationResource.CurrentQuantity} units\nMin quantity: {laminationResource.MinQuantity} units";
            }
        }

        private async void btnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtLaminationUsage.Text, out decimal usage) || usage < 0)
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
                    .FirstOrDefault(os => os.OrderId == _orderId && os.StatusId == 6 && os.SubstatusId == 2);

                if (currentStage != null)
                {
                    var laminationResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Lamination") || r.Name.Contains("Film"));
                    if (laminationResource != null && usage > 0)
                    {
                        if (laminationResource.CurrentQuantity < usage)
                        {
                            var box = MessageBoxManager.GetMessageBoxStandard("Error",
                                $"Not enough resources. Available: {laminationResource.CurrentQuantity}",
                                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                MsBox.Avalonia.Enums.Icon.Error);
                            await box.ShowWindowDialogAsync(this);
                            return;
                        }
                        laminationResource.CurrentQuantity -= usage;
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
                        "Lamination stage not found or not in progress.",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await box.ShowWindowDialogAsync(this);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to complete lamination stage: {ex.Message}",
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