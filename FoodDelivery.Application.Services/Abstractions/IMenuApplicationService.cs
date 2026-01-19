using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Menu;
using FoodDelivery.Domain.Entities;


namespace FoodDelivery.Application.Services.Abstractions

{

    public interface IMenuApplicationService
    {
        Task<MenuItemModel?> GetItemByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<MenuCategoryModel>> GetCategoriesAsync(Guid restaurantId, CancellationToken ct = default);
        Task<IEnumerable<MenuItemModel>> SearchAsync(MenuFilterModel filter, CancellationToken ct = default);
        Task<MenuItemModel> CreateItemAsync(MenuItemCreateModel model, CancellationToken ct = default);
        Task<bool> UpdateItemAsync(MenuItemUpdateModel model, CancellationToken ct = default);
        Task<bool> UpdateAvailabilityAsync(Guid itemId, bool isAvailable, CancellationToken ct = default);
    }

 

 }