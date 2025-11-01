using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Linq;
using Typography_Programm.Data;

namespace Typography_Programm.Views
{
    public partial class AcceptOrderWindow : Window
    {
        private int _orderId;

        public AcceptOrderWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            var order = App.s_DBContext.Orders.FirstOrDefault(o => o.Id == _orderId);
            var workType = App.s_DBContext.WorkTypes.FirstOrDefault(wt => wt.Id == order.WorkTypeId);

            if (order != null)
            {
                txtDescription.Text = order.Description;
                txtWorkType.Text = workType?.Name ?? "Unknown";
                txtTotalCost.Text = order.TotalCost.ToString();
                txtDeadline.Text = order.Deadline?.ToString("dd.MM.yyyy") ?? "Not set";
            }
        }

        private void btnAccept_Click(object sender, RoutedEventArgs e)
        {
            this.Close(true);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close(false);
        }
    }
}