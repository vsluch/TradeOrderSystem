using System;
using System.Xml.Serialization;

namespace TradeOrderSystem.Models
{
    [Serializable]
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }  // кол-во на складе
        public string Description { get; set; }

        public Product() { }

        public Product(string name, decimal price, int stockQuantity,
                      string category = "Разное", string description = "")
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Price = price;
            StockQuantity = stockQuantity;
            Category = category;
            Description = description;

            Validate();
        }

        private void Validate()
        {
            if (Price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");
            if (StockQuantity < 0)
                throw new ArgumentException("Количество на складе не может быть отрицательным");
        }

        public bool CanSell(int quantity)
        {
            return StockQuantity >= quantity && quantity > 0;
        }

        public void UpdateStock(int quantityChange)
        {
            var newQuantity = StockQuantity + quantityChange;
            if (newQuantity < 0)
                throw new InvalidOperationException("Недостаточно товара на складе");

            StockQuantity = newQuantity;
        }

        public decimal CalculateTotalPrice(int quantity)
        {
            return Price * quantity;
        }

        [XmlIgnore]
        public string DisplayInfo => $"{Name} - {Price:C} (Остаток: {StockQuantity})";

        public override string ToString() => $"{Name} - {Price:C}";
    }
}