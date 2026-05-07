using System.Collections.ObjectModel;
using ApexPOS.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace ApexPOS.Desktop.ViewModels
{
    public partial class SalesViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<Product> _availableProducts;

        [ObservableProperty]
        private ObservableCollection<SaleItemViewModel> _cartItems;

        [ObservableProperty]
        private decimal _total;

        public SalesViewModel()
        {
            _availableProducts = new ObservableCollection<Product>
            {
                new Product { Name = "Artisan Caffe Latte", Price = 4.50m },
                new Product { Name = "Butter Croissant", Price = 3.75m },
                new Product { Name = "Glazed Donut", Price = 2.50m },
                new Product { Name = "Iced Peach Tea", Price = 10.50m }
            };
            _cartItems = new ObservableCollection<SaleItemViewModel>();
        }

        [RelayCommand]
        public void AddToCart(Product product)
        {
            var existing = CartItems.FirstOrDefault(i => i.ProductName == product.Name);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                CartItems.Add(new SaleItemViewModel { ProductName = product.Name, Price = product.Price, Quantity = 1 });
            }
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            Total = CartItems.Sum(i => i.Price * i.Quantity);
        }
    }

    public partial class SaleItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _productName;
        [ObservableProperty]
        private decimal _price;
        [ObservableProperty]
        private int _quantity;
    }
}
