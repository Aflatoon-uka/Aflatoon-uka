using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApexPOS.Desktop.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentView;

        public MainViewModel()
        {
            _currentView = new DashboardViewModel();
        }

        [RelayCommand]
        public void NavigateToDashboard() => CurrentView = new DashboardViewModel();

        [RelayCommand]
        public void NavigateToSales() => CurrentView = new SalesViewModel();

        [RelayCommand]
        public void NavigateToInventory() => CurrentView = new InventoryViewModel();

        [RelayCommand]
        public void NavigateToReports() => CurrentView = new ReportsViewModel();
    }
}
