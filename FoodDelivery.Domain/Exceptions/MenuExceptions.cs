using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Exceptions
{
    /// <summary>
    /// Ошибка при работе с меню
    /// </summary>
    public class MenuException : DomainException
    {
        public Guid MenuItemId { get; }

        public MenuException(Guid menuItemId, string message)
            : base($"Menu item {menuItemId}: {message}")
        {
            MenuItemId = menuItemId;
        }
    }

    /// <summary>
    /// Пункт меню не доступен для заказа
    /// </summary>
    public class MenuItemNotAvailableException : MenuException
    {
        public MenuItemNotAvailableException(Guid menuItemId)
            : base(menuItemId, "Item not available for ordering")
        {
        }
    }
}