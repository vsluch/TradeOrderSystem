using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using TradeOrderSystem.Models;

namespace TradeOrderSystem.Data
{
    [XmlRoot("TradeSystemData")]
    [Serializable]
    public class DataContainer
    {
        public DataContainer()
        {
            Clients = new List<Client>();
            Orders = new List<Order>();
            Products = new List<Product>();
        }

        [XmlArray("Clients")]
        [XmlArrayItem("Client")]
        public List<Client> Clients { get; set; }

        [XmlArray("Orders")]
        [XmlArrayItem("Order")]
        public List<Order> Orders { get; set; }

        [XmlArray("Products")]
        [XmlArrayItem("Product")]
        public List<Product> Products { get; set; }

        [XmlElement("LastModified")]
        public DateTime LastModified { get; set; }

        [XmlAttribute("Version")]
        public string Version { get; set; } = "1.0";


        public Client GetClientById(int id)
        {
            return Clients?.FirstOrDefault(c => c.Id == id);
        }

        public Product GetProductById(int id)
        {
            return Products?.FirstOrDefault(p => p.Id == id);
        }

        public Order GetOrderById(int id)
        {
            return Orders?.FirstOrDefault(o => o.Id == id);
        }

        public void AddClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (client.Id == 0)
            {
                client.Id = GetNextClientId();
            }

            Clients.Add(client);
            LastModified = DateTime.Now;
        }

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (product.Id == 0)
            {
                product.Id = GetNextProductId();
            }

            Products.Add(product);
            LastModified = DateTime.Now;
        }

        public void AddOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Id == 0)
            {
                order.Id = GetNextOrderId();
            }

            Orders.Add(order);
            LastModified = DateTime.Now;
        }

        public void UpdateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            var existing = GetProductById(product.Id);
            if (existing != null)
            {
                var index = Products.IndexOf(existing);
                Products[index] = product;
                LastModified = DateTime.Now;
            }
        }

        public void UpdateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            var existing = GetOrderById(order.Id);
            if (existing != null)
            {
                var index = Orders.IndexOf(existing);
                Orders[index] = order;
                LastModified = DateTime.Now;
            }
        }


        public int GetNextClientId()
        {
            return Clients.Count > 0 ? Clients.Max(c => c.Id) + 1 : 1;
        }

        public int GetNextProductId()
        {
            return Products.Count > 0 ? Products.Max(p => p.Id) + 1 : 1;
        }

        public int GetNextOrderId()
        {
            return Orders.Count > 0 ? Orders.Max(o => o.Id) + 1 : 1;
        }
    }
}