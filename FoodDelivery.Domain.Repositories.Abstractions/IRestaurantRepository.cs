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
    /// Репозиторий для работы с ресторанами
    /// </summary>
    public interface IRestaurantRepository : IRepository<Restaurant, Guid>
    {
        Task<IEnumerable<Restaurant>> SearchAsync(string searchTerm);
        Task<IEnumerable<Restaurant>> GetByCuisineTypeAsync(string cuisineType);
        Task<IEnumerable<Restaurant>> GetAvailableRestaurantsAsync();
        Task UpdateRestaurantStatusAsync(Guid restaurantId, RestaurantStatus status);
    }
}