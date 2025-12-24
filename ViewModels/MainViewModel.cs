using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using TradeOrderSystem.Common;
using TradeOrderSystem.Data;
using TradeOrderSystem.Models;
using TradeOrderSystem.Services;

namespace TradeOrderSystem.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataManager _dataManager;
        private readonly OrderService _orderService;

        private Order _selectedOrder;
        private Order _newOrder;
        private Client _selectedClient;
        private Product _selectedProduct;
        private decimal _paymentAmount;

        public MainViewModel()
        {
            _dataManager = new DataManager();
            _orderService = new OrderService(_dataManager);

            Orders = new ObservableCollection<Order>();
            Clients = new ObservableCollection<Client>();
            Products = new ObservableCollection<Product>();
            OrderItems = new ObservableCollection<OrderItem>();

            NewOrder = new Order();

            LoadDataCommand = new RelayCommand(LoadData);
            CreateOrderCommand = new RelayCommand(CreateOrder, CanCreateOrder);
            AddProductToOrderCommand = new RelayCommand(AddProductToOrder, CanAddProductToOrder);
            ProcessPaymentCommand = new RelayCommand(ProcessPayment, CanProcessPayment);
            MarkAsDeliveredCommand = new RelayCommand(MarkAsDelivered, CanMarkAsDelivered);
            MarkAsReceivedCommand = new RelayCommand(MarkAsReceived, CanMarkAsReceived);
            CalculateStorageFeeCommand = new RelayCommand(CalculateStorageFee);

            LoadData();
        }

        #region Свойства

        public Array PaymentTypes => Enum.GetValues(typeof(PaymentType));

        public ObservableCollection<Order> Orders { get; }
        public ObservableCollection<Client> Clients { get; }
        public ObservableCollection<Product> Products { get; }
        public ObservableCollection<OrderItem> OrderItems { get; }

        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsOrderSelected));
                OnPropertyChanged(nameof(SelectedOrderInfo));

                if (value != null)
                {
                    OrderItems.Clear();
                    foreach (var item in value.Items)
                    {
                        OrderItems.Add(item);
                    }
                }
                else
                {
                    OrderItems.Clear();
                }
            }
        }

        public Client SelectedClient
        {
            get => _selectedClient;
            set
            {
                _selectedClient = value;
                OnPropertyChanged();
                if (NewOrder != null && value != null)
                {
                    NewOrder.Client = value;
                }
            }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
            }
        }

        public Order NewOrder
        {
            get => _newOrder;
            set
            {
                _newOrder = value;
                OnPropertyChanged();
            }
        }

        public decimal PaymentAmount
        {
            get => _paymentAmount;
            set
            {
                _paymentAmount = value;
                OnPropertyChanged();
            }
        }

        public bool IsOrderSelected => SelectedOrder != null;

        public string SelectedOrderInfo
        {
            get
            {
                if (SelectedOrder == null) return "Выберите заказ";

                return $"Заказ #{SelectedOrder.Id}\n" +
                       $"Клиент: {SelectedOrder.Client.Name}\n" +
                       $"Дата: {SelectedOrder.OrderDate:dd.MM.yyyy}\n" +
                       $"Сумма: {SelectedOrder.TotalAmount:C}\n" +
                       $"Оплачено: {SelectedOrder.PaidAmount:C}\n" +
                       $"Остаток: {SelectedOrder.RemainingAmount:C}\n" +
                       $"Статус: {SelectedOrder.StatusDescription}\n" +
                       $"Дней хранения: {SelectedOrder.StorageDays}";
            }
        }

        #endregion

        #region Команды

        public ICommand LoadDataCommand { get; }
        public ICommand CreateOrderCommand { get; }
        public ICommand AddProductToOrderCommand { get; }
        public ICommand ProcessPaymentCommand { get; }
        public ICommand MarkAsDeliveredCommand { get; }
        public ICommand MarkAsReceivedCommand { get; }
        public ICommand CalculateStorageFeeCommand { get; }

        #endregion

        #region Методы команд

        private void LoadData(object parameter = null)
        {
            Orders.Clear();
            Clients.Clear();
            Products.Clear();
            OrderItems.Clear();

            var orders = _dataManager.GetAllOrders()
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var clients = _dataManager.GetAllClients()
                .OrderBy(c => c.Name)
                .ToList();

            var products = _dataManager.GetAllProducts()
                .OrderBy(p => p.Name)
                .ToList();

            foreach (var order in orders)
            {
                Orders.Add(order);
            }

            foreach (var client in clients)
            {
                Clients.Add(client);
            }

            foreach (var product in products)
            {
                Products.Add(product);
            }
        }


        private void CreateOrder(object parameter)
        {
            try
            {
                NewOrder.RecalculateTotal();

                _orderService.ProcessOrder(NewOrder);

                int createdOrderId = _dataManager.GetAllOrders().Last().Id;

                LoadData();

                NewOrder = new Order();
                SelectedClient = null;

                MessageBox.Show($"Заказ #{createdOrderId} успешно создан!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanCreateOrder(object parameter)
        {
            return NewOrder != null &&
                   NewOrder.Client != null &&
                   NewOrder.Items.Count > 0;
        }

        private void AddProductToOrder(object parameter)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для товара '{SelectedProduct.Name}'",
                "Добавить товар",
                "1");

            if (!string.IsNullOrEmpty(input))
            {
                if (int.TryParse(input, out int quantity) && quantity > 0)
                {
                    try
                    {
                        NewOrder.AddItem(SelectedProduct, quantity);
                        OnPropertyChanged(nameof(NewOrder));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Введите корректное количество", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool CanAddProductToOrder(object parameter)
        {
            return SelectedProduct != null;
        }

        private void ProcessPayment(object parameter)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            if (SelectedOrder.Client == null)
            {
                MessageBox.Show("У заказа нет клиента!");
                return;
            }

            if (SelectedOrder.Items == null || SelectedOrder.Items.Count == 0)
            {
                MessageBox.Show("В заказе нет товаров!");
                return;
            }

            try
            {
                SelectedOrder.PaidAmount += PaymentAmount;

                if (SelectedOrder.PaidAmount >= SelectedOrder.TotalAmount)
                {
                    SelectedOrder.Status = OrderStatus.Paid;
                    MessageBox.Show("Заказ полностью оплачен!");
                }
                else
                {
                    MessageBox.Show($"Оплачено {PaymentAmount:C}. Остаток: {SelectedOrder.RemainingAmount:C}");
                }

                _dataManager.UpdateOrder(SelectedOrder);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nДетали: {ex.InnerException?.Message}");
            }
        }

        private bool CanProcessPayment(object parameter)
        {
            return SelectedOrder != null &&
                   SelectedOrder.RemainingAmount > 0;
        }

        private void MarkAsDelivered(object parameter)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _orderService.MarkOrderAsDelivered(SelectedOrder.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanMarkAsDelivered(object parameter)
        {
            return SelectedOrder != null &&
                   SelectedOrder.Status == OrderStatus.Paid &&
                   SelectedOrder.RequiresDelivery;
        }

        private void MarkAsReceived(object parameter)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _orderService.MarkOrderAsReceived(SelectedOrder.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanMarkAsReceived(object parameter)
        {
            return SelectedOrder != null &&
                   SelectedOrder.Status == OrderStatus.Delivered;
        }

        private void CalculateStorageFee(object parameter)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var fee = _orderService.CalculateAndApplyStorageFee(SelectedOrder.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}