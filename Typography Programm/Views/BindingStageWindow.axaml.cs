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
    public partial class BindingStageWindow : Window
    {
        private int _orderId;

        public BindingStageWindow(int orderId)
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
                txtOrderInfo.Text = $"Order #{_orderId}: {order.Description}\n\nComplete the binding stage?";
            }
        }

        private void LoadResourceInfo()
        {
            var bindingResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Binding") || r.Name.Contains("Glue"));
            if (bindingResource != null)
            {
                txtResourceInfo.Text = $"Available: {bindingResource.CurrentQuantity} units\nMin quantity: {bindingResource.MinQuantity} units";
            }
        }

        private async void btnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtBindingUsage.Text, out decimal usage) || usage < 0)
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
                    .FirstOrDefault(os => os.OrderId == _orderId && os.StatusId == 7 && os.SubstatusId == 2);

                if (currentStage != null)
                {
                    var bindingResource = App.s_DBContext.Resources.FirstOrDefault(r => r.Name.Contains("Binding") || r.Name.Contains("Glue"));
                    if (bindingResource != null && usage > 0)
                    {
                        if (bindingResource.CurrentQuantity < usage)
                        {
                            var box = MessageBoxManager.GetMessageBoxStandard("Error",
                                $"Not enough resources. Available: {bindingResource.CurrentQuantity}",
                                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                MsBox.Avalonia.Enums.Icon.Error);
                            await box.ShowWindowDialogAsync(this);
                            return;
                        }
                        bindingResource.CurrentQuantity -= usage;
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
                        "Binding stage not found or not in progress.",
                        MsBox.Avalonia.Enums.ButtonEnum.Ok,
                        MsBox.Avalonia.Enums.Icon.Error);
                    await box.ShowWindowDialogAsync(this);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    $"Failed to complete binding stage: {ex.Message}",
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