using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Exceptions
{
    /// <summary>
    /// Ошибка при работе с рестораном
    /// </summary>
    public class RestaurantException : DomainException
    {
        public Guid RestaurantId { get; }

        public RestaurantException(Guid restaurantId, string message)
            : base($"Restaurant {restaurantId}: {message}")
        {
            RestaurantId = restaurantId;
        }
    }

    /// <summary>
    /// Ресторан не доступен для заказов
    /// </summary>
    public class RestaurantNotAvailableException : RestaurantException
    {
        public RestaurantStatus Status { get; }

        public RestaurantNotAvailableException(
            Guid restaurantId,
            RestaurantStatus status)
            : base(restaurantId, $"Restaurant not available in {status} status")
        {
            Status = status;
        }
    }
}