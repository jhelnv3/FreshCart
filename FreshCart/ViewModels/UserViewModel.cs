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
    public class UserViewModel : BindableObject
    {
        public ObservableCollection<Product> Products => DataService.Products;
        public int CartItemCount => DataService.Cart.Sum(c => c.Quantity);

        public ICommand AddToCartCommand { get; }
        public ICommand GoToCartCommand { get; }
        public ICommand GoToStatusCommand { get; }
        public ICommand LogoutCommand { get; }

        public UserViewModel()
        {
            AddToCartCommand = new Command<Product>(OnAddToCart);
            GoToCartCommand = new Command(async () => await Shell.Current.GoToAsync("CartPage"));
            GoToStatusCommand = new Command(async () => await Shell.Current.GoToAsync("StatusPage"));
            LogoutCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Products));
            OnPropertyChanged(nameof(CartItemCount));
        }

        private void OnAddToCart(Product product)
        {
            if (product.StockQuantity <= 0)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Out of stock", "OK");
                return;
            }

            var existingItem = DataService.Cart.FirstOrDefault(c => c.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                DataService.Cart.Add(new CartItem { Product = product, Quantity = 1 });
            }

            product.StockQuantity--;
            Refresh();
        }
    }
}