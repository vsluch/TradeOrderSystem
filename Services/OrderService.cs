using System;
using System.Collections.Generic;
using System.Linq;
using TradeOrderSystem.Data;
using TradeOrderSystem.Models;

namespace TradeOrderSystem.Services
{
    public class OrderService
    {
        private readonly DataManager _dataManager;

        public OrderService(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
        }

        public void ProcessOrder(Order order)
        {
            if (!order.CanBeProcessed())
                throw new InvalidOperationException($"Заказ не может быть обработан: {order.GetValidationErrors()}");

            // списание товаров со склада
            foreach (var item in order.Items)
            {
                var product = _dataManager.GetProductById(item.Product.Id);
                if (product != null)
                {
                    if (!product.CanSell(item.Quantity))
                    {
                        throw new InvalidOperationException(
                            $"Недостаточно товара '{product.Name}' на складе. " +
                            $"Доступно: {product.StockQuantity}, требуется: {item.Quantity}");
                    }

                    product.UpdateStock(-item.Quantity);
                    _dataManager.UpdateProduct(product);
                }
            }

            order.RecalculateTotal();
            order.Status = OrderStatus.Processing;

            if (order.PaymentType == PaymentType.Full)
            {
                if (order.TotalAmount <= 0)
                    throw new InvalidOperationException("Сумма заказа должна быть больше 0");

                order.ApplyPayment(order.TotalAmount);
                order.Status = OrderStatus.Paid;
            }
            else if (order.PaymentType == PaymentType.Partial)
            {
                order.ApplyPayment(order.TotalAmount * 0.5m);
                order.Status = OrderStatus.WaitingForPayment;
            }
            else
            {
                order.Status = OrderStatus.WaitingForPayment;
            }

            _dataManager.AddOrder(order);
        }

        public void ProcessPayment(int orderId, decimal amount)
        {
            var order = _dataManager.GetOrderById(orderId);
            if (order == null)
                throw new ArgumentException($"Заказ с ID {orderId} не найден");

            order.ApplyPayment(amount);
            _dataManager.UpdateOrder(order);
        }

        public void MarkOrderAsDelivered(int orderId)
        {
            var order = _dataManager.GetOrderById(orderId);
            if (order == null)
                throw new ArgumentException($"Заказ с ID {orderId} не найден");

            order.MarkAsDelivered();
            _dataManager.UpdateOrder(order);
        }

        public void MarkOrderAsReceived(int orderId)
        {
            var order = _dataManager.GetOrderById(orderId);
            if (order == null)
                throw new ArgumentException($"Заказ с ID {orderId} не найден");

            order.MarkAsReceived();
            _dataManager.UpdateOrder(order);
        }

        public decimal CalculateAndApplyStorageFee(int orderId)
        {
            var order = _dataManager.GetOrderById(orderId);
            if (order == null)
                return 0;

            if (order.DeliveryDate == null)
                return 0;

            if (order.ReceivingDate != null)
                return 0;

            var fee = order.CalculateStorageFee();
            order.StorageCost = fee;
            order.RecalculateTotal();

            _dataManager.UpdateOrder(order);

            return fee;
        }
    }
}