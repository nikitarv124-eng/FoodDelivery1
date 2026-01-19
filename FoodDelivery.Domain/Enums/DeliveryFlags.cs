using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Enums
{
    /// <summary>
    /// Особенности доставки (битовые флаги)
    /// </summary>
    [Flags]
    public enum DeliveryFlags
    {
        /// <summary> Стандартная доставка </summary>
        None = 0,

        /// <summary> Срочная доставка (+20% к стоимости) </summary>
        Urgent = 1,

        /// <summary> Хрупкие предметы </summary>
        Fragile = 2,

        /// <summary> Алкоголь (требует проверку возраста) </summary>
        Alcohol = 4,

        /// <summary> Доставка ночью </summary>
        NightDelivery = 8
    }
}