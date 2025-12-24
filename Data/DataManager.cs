using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using TradeOrderSystem.Models;
using System.Collections.Generic;

namespace TradeOrderSystem.Data
{
    public class DataManager
    {
        private const string DataFilePath = "data.xml";
        private DataContainer _dataContainer;

        public DataManager()
        {
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                if (File.Exists(DataFilePath))
                {
                    Console.WriteLine("Загрузка данных из файла...");

                    XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                    using (FileStream stream = new FileStream(DataFilePath, FileMode.Open))
                    {
                        _dataContainer = (DataContainer)serializer.Deserialize(stream);
                    }

                    Console.WriteLine($"Данные загружены: {_dataContainer.Clients.Count} клиентов, " +
                                     $"{_dataContainer.Products.Count} товаров, " +
                                     $"{_dataContainer.Orders.Count} заказов");
                }
                else
                {
                    Console.WriteLine("Файл данных не найден. Создание тестовых данных...");
                    _dataContainer = new DataContainer();
                    CreateTestData();
                    SaveData();
                    Console.WriteLine("Тестовые данные созданы и сохранены.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                _dataContainer = new DataContainer();
                CreateTestData();
            }
        }

        private void CreateTestData()
        {
            var client1 = new Client("Тест Клиент", "1234567890", "test@test.com", "Москва");
            var client2 = new Client("Иванов Иван", "+7 (999) 111-22-33", "ivanov@mail.ru", "ул. Ленина, д. 10");
            var client3 = new Client("Петрова Мария", "+7 (999) 444-55-66", "petrova@gmail.com", "пр. Мира, д. 25");

            var product1 = new Product("Тест Товар", 1000, 10, "Разное", "Тестовый товар");
            var product2 = new Product("Ноутбук", 50000, 5, "Электроника", "Мощный ноутбук");
            var product3 = new Product("Мышь", 1200, 50, "Аксессуары", "Беспроводная мышь");

            var order1 = new Order(client1, false, PaymentType.Full);
            order1.AddItem(product1, 2);
            order1.RecalculateTotal();

            var order2 = new Order(client2, true, PaymentType.Partial);
            order2.AddItem(product2, 1);
            order2.AddItem(product3, 2);
            order2.RecalculateTotal();

            _dataContainer.AddClient(client1);
            _dataContainer.AddClient(client2);
            _dataContainer.AddClient(client3);

            _dataContainer.AddProduct(product1);
            _dataContainer.AddProduct(product2);
            _dataContainer.AddProduct(product3);

            _dataContainer.AddOrder(order1);
            _dataContainer.AddOrder(order2);
        }

        public void SaveData()
        {
            try
            {
                Console.WriteLine($"Сохранение в файл: {Path.GetFullPath(DataFilePath)}");

                XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                using (FileStream stream = new FileStream(DataFilePath, FileMode.Create))
                {
                    serializer.Serialize(stream, _dataContainer);
                    Console.WriteLine($"Данные сохранены: {_dataContainer.Orders.Count} заказов");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
                throw;
            }
        }

        #region Прокси-методы для работы с данными

        // Работа с клиентами
        public List<Client> GetAllClients() => _dataContainer.Clients;
        public Client GetClientById(int id) => _dataContainer.GetClientById(id);

        public void AddClient(Client client)
        {
            _dataContainer.AddClient(client);
            SaveData();
        }

        // Работа с товарами
        public List<Product> GetAllProducts() => _dataContainer.Products;
        public Product GetProductById(int id) => _dataContainer.GetProductById(id);

        public void AddProduct(Product product)
        {
            _dataContainer.AddProduct(product);
            SaveData();
        }

        public void UpdateProduct(Product product)
        {
            _dataContainer.UpdateProduct(product);
            SaveData();
        }

        // Работа с заказами
        public List<Order> GetAllOrders() => _dataContainer.Orders;
        public Order GetOrderById(int id) => _dataContainer.GetOrderById(id);

        public void AddOrder(Order order)
        {
            _dataContainer.AddOrder(order);
            SaveData();
        }

        public void UpdateOrder(Order order)
        {
            _dataContainer.UpdateOrder(order);
            SaveData();
        }

        // Генерация ID
        public int GetNextClientId() => _dataContainer.GetNextClientId();
        public int GetNextProductId() => _dataContainer.GetNextProductId();
        public int GetNextOrderId() => _dataContainer.GetNextOrderId();

        #endregion
    }
}