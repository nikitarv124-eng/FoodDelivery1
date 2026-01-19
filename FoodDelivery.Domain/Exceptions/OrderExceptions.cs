using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Exceptions
{
    /// <summary>
    /// Ошибка при работе с заказом
    /// </summary>
    public class OrderException : DomainException
    {
        public Guid OrderId { get; }

        public OrderException(Guid orderId, string message)
            : base($"Order {orderId}: {message}")
        {
            OrderId = orderId;
        }
    }

    /// <summary>
    /// Недопустимый переход статуса заказа
    /// </summary>
    public class InvalidOrderStatusTransitionException : OrderException
    {
        public OrderStatus CurrentStatus { get; }
        public OrderStatus TargetStatus { get; }

        public InvalidOrderStatusTransitionException(
            Guid orderId,
            OrderStatus currentStatus,
            OrderStatus targetStatus)
            : base(orderId, $"Invalid status transition from {currentStatus} to {targetStatus}")
        {
            CurrentStatus = currentStatus;
            TargetStatus = targetStatus;
        }
    }

    /// <summary>
    /// Попытка отменить уже выполненный заказ
    /// </summary>
    public class CannotCancelCompletedOrderException : OrderException
    {
        public OrderStatus Status { get; }

        public CannotCancelCompletedOrderException(
            Guid orderId,
            OrderStatus status)
            : base(orderId, $"Cannot cancel order in {status} status")
        {
            Status = status;
        }
    }
}