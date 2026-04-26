using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FreshCart.Models;
using FreshCart.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace FreshCart.ViewModels
{
    public class StaffViewModel : BindableObject
    {
        public ObservableCollection<Order> Orders => DataService.Orders;
        public ICommand UpdateStatusCommand { get; }
        public ICommand LogoutCommand { get; }

        public StaffViewModel()
        {
            UpdateStatusCommand = new Command<Order>(OnUpdateStatus);
            LogoutCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Orders));
        }

        private async void OnUpdateStatus(Order order)
        {
            string action = await Application.Current.MainPage.DisplayActionSheet(
                $"Update Status: {order.OrderNumber}",
                "Cancel", null,
                "Packing", "To Deliver", "To Receive", "Delivered");

            if (action == "Cancel" || string.IsNullOrEmpty(action))
                return;

            DataService.UpdateOrderStatus(order.OrderNumber, action);

            var index = Orders.IndexOf(order);
            if (index >= 0)
                Orders[index] = order;

            Refresh();
        }
    }
}