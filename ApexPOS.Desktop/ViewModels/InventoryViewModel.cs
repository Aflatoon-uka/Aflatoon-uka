using System.Collections.ObjectModel;
using ApexPOS.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApexPOS.Desktop.ViewModels
{
    public partial class InventoryViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<Product> _products;

        public InventoryViewModel()
        {
            _products = new ObservableCollection<Product>
            {
                new Product { Name = "Velocity Running Shoe v2", Sku = "APP-SH-001", Category = "Footwear", StockLevel = 424, Price = 129.00m },
                new Product { Name = "Summit Explorer Watch", Sku = "APP-WA-002", Category = "Electronics", StockLevel = 8, Price = 349.50m },
                new Product { Name = "Acoustic Pro Headphones", Sku = "APP-AU-001", Category = "Audio", StockLevel = 1102, Price = 199.99m }
            };
        }
    }
}
