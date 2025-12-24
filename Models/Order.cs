using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace TradeOrderSystem.Models
{
    [Serializable]
    public class Order
    {
        public int Id { get; set; }
        public Client Client { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DeliveryCost { get; set; }
        public decimal StorageCost { get; set; }

        public bool RequiresDelivery { get; set; }      // требуется доставка
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ReceivingDate { get; set; }    // дата получения клиентом
        public PaymentType PaymentType { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
            Status = OrderStatus.New;
        }

        public Order(Client client, bool requiresDelivery = false, PaymentType paymentType = PaymentType.Full)
            : this()
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));
            RequiresDelivery = requiresDelivery;
            PaymentType = paymentType;

            DeliveryCost = requiresDelivery ? 500 : 0;
        }

        [XmlIgnore]
        public decimal RemainingAmount => TotalAmount - PaidAmount;

        [XmlIgnore]
        public bool IsFullyPaid => RemainingAmount <= 0;

        [XmlIgnore]
        public int StorageDays
        {
            get
            {
                if (DeliveryDate == null)
                    return 0;

                var days = (DateTime.Now - DeliveryDate.Value).Days - 5;
                return Math.Max(0, days);
            }
        }

        [XmlIgnore]
        public string StatusDescription
        {
            get
            {
                return Status switch
                {
                    OrderStatus.New => "Новый",
                    OrderStatus.Processing => "В обработке",
                    OrderStatus.WaitingForPayment => "Ожидает оплаты",
                    OrderStatus.Paid => "Оплачен",
                    OrderStatus.ReadyForDelivery => "Готов к выдаче",
                    OrderStatus.Delivered => "Доставлен",
                    OrderStatus.Completed => "Завершен",
                    OrderStatus.Cancelled => "Отменен",
                    _ => "Неизвестно"
                };
            }
        }

        [XmlIgnore]
        public string DisplayInfo => $"Заказ #{Id} от {OrderDate:dd.MM.yyyy} - {Client.Name} - {TotalAmount:C}";


        public void AddItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть больше 0");

            var existingItem = Items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new OrderItem(product, quantity));
            }

            RecalculateTotal();
        }

        public void RemoveItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            var existingItem = Items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity -= quantity;

                if (existingItem.Quantity <= 0)
                {
                    Items.Remove(existingItem);
                }

                RecalculateTotal();
            }
        }

        public void RecalculateTotal()
        {
            var itemsTotal = Items.Sum(item => item.TotalPrice);
            TotalAmount = itemsTotal + DeliveryCost + StorageCost;
        }

        // внесение оплты
        public void ApplyPayment(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма платежа должна быть больше 0");

            if (amount > RemainingAmount)
                throw new ArgumentException($"Сумма платежа ({amount:C}) превышает остаток к оплате ({RemainingAmount:C})");

            PaidAmount += amount;

            UpdateStatusBasedOnPayment();
        }

        private void UpdateStatusBasedOnPayment()
        {
            if (IsFullyPaid)
            {
                if (Status == OrderStatus.WaitingForPayment)
                {
                    Status = OrderStatus.Paid;

                    if (RequiresDelivery)
                    {
                        Status = OrderStatus.ReadyForDelivery;
                    }
                }
            }
        }

        public void MarkAsDelivered()
        {
            if (Status != OrderStatus.ReadyForDelivery && Status != OrderStatus.Paid)
                throw new InvalidOperationException("Заказ не готов к доставке");

            DeliveryDate = DateTime.Now;
            Status = OrderStatus.Delivered;
        }

        public void MarkAsReceived()    // отметить как оплученный
        {
            if (Status != OrderStatus.Delivered)
                throw new InvalidOperationException("Товар еще не был доставлен");

            ReceivingDate = DateTime.Now;

            if (IsFullyPaid)
            {
                Status = OrderStatus.Completed;
            }
            else
            {
                Status = OrderStatus.WaitingForPayment;
            }
        }

        public decimal CalculateStorageFee()
        {
            if (DeliveryDate == null)
                return 0;

            if (Items == null || Items.Count == 0)
                return 0;

            if (ReceivingDate != null)
                return 0;

            var storageDays = StorageDays;

            if (storageDays <= 0)
                return 0;

            var itemsCost = Items.Sum(item => item.TotalPrice);
            var dailyFee = itemsCost * 0.02m;

            return dailyFee * storageDays;
        }

        public bool CanBeProcessed()    // может быть обработан
        {
            return Items.Count > 0 &&
                   Client != null &&
                   Client.IsValid() &&
                   Status == OrderStatus.New;
        }

        public string GetValidationErrors()
        {
            var errors = new List<string>();

            if (Items.Count == 0)
                errors.Add("Заказ должен содержать хотя бы один товар");

            if (Client == null)
                errors.Add("Не указан клиент");
            else if (!Client.IsValid())
                errors.Add($"Ошибки в данных клиента: {Client.GetValidationErrors()}");

            return string.Join("; ", errors);
        }

        public override string ToString() => DisplayInfo;
    }
}