using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Repositories.Abstractions
{
    /// <summary>
    /// Репозиторий для работы с пунктами меню
    /// </summary>
    public interface IMenuItemRepository : IRepository<MenuItem, Guid>
    {
        Task<IEnumerable<MenuItem>> GetByRestaurantIdAsync(Guid restaurantId);
        Task<IEnumerable<MenuItem>> GetByTypeAsync(MenuItemType type);
        Task<IEnumerable<MenuItem>> SearchAsync(string searchTerm);
        Task UpdateAvailabilityAsync(Guid menuItemId, bool isAvailable);
    }
}