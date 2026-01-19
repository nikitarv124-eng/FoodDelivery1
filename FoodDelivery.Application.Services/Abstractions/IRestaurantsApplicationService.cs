using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Restaurants;
using System.Threading;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Services.Abstractions
{
    public interface IRestaurantsApplicationService
    {
        Task<RestaurantModel?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<RestaurantModel>> SearchAsync(RestaurantFilterModel filter, CancellationToken ct = default);
        Task<RestaurantModel> CreateAsync(RestaurantCreateModel model, CancellationToken ct = default);
        Task<bool> UpdateAsync(RestaurantUpdateModel model, CancellationToken ct = default);
        Task<bool> UpdateStatusAsync(Guid id, bool isActive, CancellationToken ct = default);
        Task<IEnumerable<RestaurantMenuItemModel>> GetMenuAsync(Guid restaurantId, CancellationToken ct = default);
    }
}