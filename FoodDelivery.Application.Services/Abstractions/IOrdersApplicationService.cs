using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Orders;
using System.Threading;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Services.Abstractions
{
    public interface IOrdersApplicationService
    {
        Task<OrderModel?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<OrderModel>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default);
        Task<IEnumerable<OrderModel>> GetRestaurantOrdersAsync(Guid restaurantId, CancellationToken ct = default);
        Task<OrderModel> CreateAsync(OrderCreateModel model, CancellationToken ct = default);
        Task<bool> CancelAsync(Guid id, CancellationToken ct = default);
        Task<bool> ConfirmAsync(Guid id, CancellationToken ct = default);
    }
}