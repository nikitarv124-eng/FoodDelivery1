using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Enums
{
    /// <summary>
    /// Статусы доступности ресторана
    /// </summary>
    public enum RestaurantStatus
    {
        /// <summary> Активен и принимает заказы </summary>
        Active = 0,

        /// <summary> Временно не работает </summary>
        Closed = 1,

        /// <summary> Только самовывоз </summary>
        TakeawayOnly = 2,

        /// <summary> Перерыв в работе </summary>
        OnBreak = 3
    }
}