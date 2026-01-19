using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Orders;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories.Abstractions;

namespace FoodDelivery.Application.Services
{
    public class OrdersService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IMenuItemRepository _menuItemRepo;

        public OrdersService(
            IOrderRepository orderRepo,
            IMenuItemRepository menuItemRepo)
        {
            _orderRepo = orderRepo;
            _menuItemRepo = menuItemRepo;
        }

        public async Task<OrderModel> CreateOrderAsync(OrderCreateModel model)
        {
            // Проверка существования пунктов меню
            foreach (var item in model.Items)
            {
                var menuItem = await _menuItemRepo.GetByIdAsync(item.MenuItemId);
                if (menuItem == null)
                    throw new ArgumentException($"Menu item {item.MenuItemId} not found");
            }

            var order = new Order(
                Guid.NewGuid(),
                model.UserId,
                model.RestaurantId,
                model.DeliveryAddress);

            foreach (var item in model.Items)
            {
                order.AddItem(new OrderItem(
                    Guid.NewGuid(),
                    order.Id,
                    item.MenuItemId,
                    item.Name,
                    item.Price,
                    item.Quantity));
            }

            await _orderRepo.AddAsync(order);

            return new OrderModel
            {
                Id = order.Id,
                UserId = order.UserId,
                RestaurantId = order.RestaurantId,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemModel
                {
                    Id = i.Id,
                    MenuItemId = i.MenuItemId,
                    Name = i.Name,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}