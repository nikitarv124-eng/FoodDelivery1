using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Restaurants;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories.Abstractions;
using AutoMapper;
using FoodDelivery.Application.Models.Menu;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Services
{
    public class RestaurantsService
    {
        private readonly IRestaurantRepository _restaurantRepo;
        private readonly IMapper _mapper;

        public RestaurantsService(IRestaurantRepository restaurantRepo, IMapper mapper)
        {
            _restaurantRepo = restaurantRepo;
            _mapper = mapper;
        }

        public async Task<RestaurantModel> GetRestaurantAsync(Guid id)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            return _mapper.Map<RestaurantModel>(restaurant);
        }

        public async Task AddMenuItemAsync(Guid restaurantId, MenuItemCreateModel model)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(restaurantId);
            if (restaurant == null) throw new ArgumentException("Restaurant not found");

            var item = new MenuItem(
                Guid.NewGuid(),
                restaurantId,
                model.Name,
                Enum.Parse<MenuItemType>(model.Category),
                model.Description,
                model.Price);

            restaurant.AddMenuItem(item);
            await _restaurantRepo.UpdateAsync(restaurant);
        }
    }
}