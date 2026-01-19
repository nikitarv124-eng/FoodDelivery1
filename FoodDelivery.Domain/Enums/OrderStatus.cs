using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Enums
{
    public enum OrderStatus
    {
        /// <summary> Заказ только создан (новое состояние) </summary>
        Created = 0, // Добавлено значение Created

        Draft = 1,
        PendingRestaurantConfirmation = 2,
        RestaurantConfirmed = 3,
        CookingInProgress = 4,
        ReadyForCourier = 5,
        CourierAssigned = 6,
        OnDeliveryWay = 7,
        Delivered = 8,
        SystemCancelled = 9,
        UserCancelled = 10,
        RestaurantRejected = 11
    }
}