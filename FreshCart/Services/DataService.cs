using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using FreshCart.Models;
using System.Collections.ObjectModel;

namespace FreshCart.Services
{
    public static class DataService
    {
        public static ObservableCollection<Product> Products { get; set; } = new();
        public static ObservableCollection<CartItem> Cart { get; set; } = new();
        public static ObservableCollection<Order> Orders { get; set; } = new();
        public static int OrderCounter = 1000;

        static DataService()
        {
            Products.Add(new Product { Id = 1, Name = "Fresh Apples", Price = 25.00m, StockQuantity = 50 });
            Products.Add(new Product { Id = 2, Name = "Bananas", Price = 80.00m, StockQuantity = 40 });
            Products.Add(new Product { Id = 3, Name = "Fresh Milk 1L", Price = 95.00m, StockQuantity = 30 });
            Products.Add(new Product { Id = 4, Name = "Bread Loaf", Price = 65.00m, StockQuantity = 25 });
            Products.Add(new Product { Id = 5, Name = "Eggs (1 dozen)", Price = 110.00m, StockQuantity = 35 });
            Products.Add(new Product { Id = 6, Name = "Chicken (per kilo)", Price = 190.00m, StockQuantity = 20 });
            Products.Add(new Product { Id = 7, Name = "Rice (per kilo)", Price = 58.00m, StockQuantity = 100 });
            Products.Add(new Product { Id = 8, Name = "Cooking Oil 1L", Price = 165.00m, StockQuantity = 40 });
            Products.Add(new Product { Id = 9, Name = "Coffee 3-in-1", Price = 75.00m, StockQuantity = 40 });
            Products.Add(new Product { Id = 10, Name = "Mineral Water 1L", Price = 25.00m, StockQuantity = 100 });
        }

        public static bool ValidateLogin(string username, string password, out string role)
        {
            role = null;
            if (username == "user" && password == "user123")
            {
                role = "User";
                return true;
            }
            else if (username == "staff" && password == "staff123")
            {
                role = "Staff";
                return true;
            }
            return false;
        }

        public static string PlaceOrder(string paymentMethod)
        {
            var orderNumber = $"ORD-{++OrderCounter}";
            var order = new Order
            {
                OrderNumber = orderNumber,
                Items = new List<CartItem>(Cart),
                TotalAmount = Cart.Sum(i => i.TotalPrice),
                PaymentMethod = paymentMethod,
                Status = "Pending",
                OrderDate = DateTime.Now
            };
            Orders.Add(order);
            Cart.Clear();
            return orderNumber;
        }

        public static void UpdateOrderStatus(string orderNumber, string status)
        {
            var order = Orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
            if (order != null)
            {
                order.Status = status;
            }
        }
    }
}