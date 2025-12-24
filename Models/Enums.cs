using System;

namespace TradeOrderSystem.Models
{
    public enum OrderStatus
    {
        New,                // Новый
        Processing,         // В обработке
        WaitingForPayment,  // Ожидает оплаты
        Paid,               // Оплачен
        ReadyForDelivery,   // Готов к выдаче
        Delivered,          // Доставлен
        Completed,          // Завершен
        Cancelled           // Отменен
    }

    public enum PaymentType
    {
        Full,
        Partial,
        OnDelivery
    }
}