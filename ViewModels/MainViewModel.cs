using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using InventoryApp.Models;
using InventoryApp.Repositories;
using System.Globalization;

namespace InventoryApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ProductRepository _repository = new();

        public ObservableCollection<Product> Products { get; set; }

        private string _name = "";
        private string _quantity = "";
        private string _price = "";

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); }
        }

        public string Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            Products = new ObservableCollection<Product>(_repository.GetAll());
            AddCommand = new RelayCommand(AddProduct);
            DeleteCommand = new RelayCommand(DeleteProduct);
        }

        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Price)) return;

            int quantity = int.TryParse(Quantity, out var q) ? q : 0;
            decimal price = decimal.TryParse(Price, out var p) ? p : 0;

            if (price <= 0) return;

            var product = new Product { Name = Name, Quantity = quantity, Price = price };
            _repository.Add(product);
            Products.Add(product);

            Name = "";
            Quantity = "";
            Price = "";
        }
        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;
            _repository.Delete(SelectedProduct.Id);
            Products.Remove(SelectedProduct);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;
        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();
        public void Execute(object? parameter) => _execute();
        public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

}
