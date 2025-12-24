using System;
using System.Xml.Serialization;

namespace TradeOrderSystem.Models
{
    [Serializable]
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public OrderItem()
        {
            Product = new Product();
        }

        public OrderItem(Product product, int quantity)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Quantity = quantity;

            Validate();
        }

        private void Validate()
        {
            if (Quantity <= 0)
                throw new ArgumentException("Количество должно быть больше 0");
            if (!Product.CanSell(Quantity))
                throw new InvalidOperationException($"Недостаточно товара '{Product.Name}' на складе");
        }

        [XmlIgnore]
        public decimal TotalPrice => Product.Price * Quantity;

        [XmlIgnore]
        public string DisplayInfo => $"{Product.Name} x{Quantity} = {TotalPrice:C}";

        public override string ToString() => DisplayInfo;
    }
}