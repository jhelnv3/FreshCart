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
    public class StatusViewModel : BindableObject
    {
        public ObservableCollection<Order> Orders => DataService.Orders;
        public ICommand LogoutCommand { get; }

        public StatusViewModel()
        {
            LogoutCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Orders));
        }
    }
}