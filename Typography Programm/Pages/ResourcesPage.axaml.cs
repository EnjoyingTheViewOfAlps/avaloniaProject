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
    public partial class ResourcesPage : UserControl
    {
        private bool CanEdit => CurrentUser.currentUser?.RoleId == 1; // Только админ

        public ResourcesPage()
        {
            InitializeComponent();
            LoadResources();
        }

        private void LoadResources()
        {
            try
            {
                var resources = App.s_DBContext.Resources.ToList();

                resourcesGrid.ItemsSource = resources.Select(r => new
                {
                    r.Id,
                    r.Name,
                    r.CurrentQuantity,
                    r.MinQuantity,
                    r.Cost,
                    r.OrderDate,
                    r.ExpirationDate,
                    CanEdit = this.CanEdit
                }).ToList();
            }
            catch (Exception ex)
            {
                var testResources = new[]
                {
                    new
                    {
                        Id = 1,
                        Name = "Paper A4",
                        CurrentQuantity = 1000.50m,
                        MinQuantity = 500.00m,
                        Cost = 250.75m,
                        OrderDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-30)),
                        ExpirationDate = (DateOnly?)DateOnly.FromDateTime(DateTime.Now.AddDays(365)),
                        CanEdit = this.CanEdit
                    },
                    new
                    {
                        Id = 2,
                        Name = "Ink Black",
                        CurrentQuantity = 50.25m,
                        MinQuantity = 20.00m,
                        Cost = 1500.00m,
                        OrderDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-15)),
                        ExpirationDate = (DateOnly?)DateOnly.FromDateTime(DateTime.Now.AddDays(180)),
                        CanEdit = this.CanEdit
                    }
                };

                resourcesGrid.ItemsSource = testResources;
            }
        }

        private async void btnAdd_Click(object? sender, RoutedEventArgs e)
        {
            var addWindow = new AddResourceWindow();
            var parent = this.VisualRoot as Window;
            await addWindow.ShowDialog(parent);

            LoadResources();
        }

        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int resourceId)
            {
                var editWindow = new EditResourceWindow(resourceId);
                var parent = this.VisualRoot as Window;
                await editWindow.ShowDialog(parent);

                LoadResources();
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int resourceId)
            {
                var confirmBox = MessageBoxManager.GetMessageBoxStandard("Confirm Delete",
                    $"Are you sure you want to delete resource {resourceId}?",
                    MsBox.Avalonia.Enums.ButtonEnum.YesNo,
                    MsBox.Avalonia.Enums.Icon.Warning);

                var parent = this.VisualRoot as Window;
                var result = await confirmBox.ShowWindowDialogAsync(parent);

                if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
                {
                    try
                    {
                        var resourceToDelete = App.s_DBContext.Resources.FirstOrDefault(r => r.Id == resourceId);
                        if (resourceToDelete != null)
                        {
                            App.s_DBContext.Resources.Remove(resourceToDelete);
                            App.s_DBContext.SaveChanges();

                            var successBox = MessageBoxManager.GetMessageBoxStandard("Success",
                                "Resource deleted successfully!",
                                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                                MsBox.Avalonia.Enums.Icon.Success);
                            await successBox.ShowWindowDialogAsync(parent);

                            LoadResources();
                        }
                    }
                    catch (Exception ex)
                    {
                        var errorBox = MessageBoxManager.GetMessageBoxStandard("Error",
                            $"Failed to delete resource: {ex.Message}",
                            MsBox.Avalonia.Enums.ButtonEnum.Ok,
                            MsBox.Avalonia.Enums.Icon.Error);
                        await errorBox.ShowWindowDialogAsync(parent);
                    }
                }
            }
        }

        private async void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderResourcesWindow();
            var parent = this.VisualRoot as Window;
            await orderWindow.ShowDialog(parent);

            LoadResources();
        }
    }
}