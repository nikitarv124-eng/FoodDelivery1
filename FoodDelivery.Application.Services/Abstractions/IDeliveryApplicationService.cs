using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Orders;
using FoodDelivery.Domain.Enums;
using System.Threading;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Services.Abstractions
{
    public interface IDeliveryApplicationService
    {
        Task<DeliveryFlags> GetStatusAsync(Guid orderId, CancellationToken ct = default);
        Task<bool> AssignCourierAsync(Guid orderId, Guid courierId, CancellationToken ct = default);
        Task<bool> UpdateDeliveryStatusAsync(Guid orderId, DeliveryFlags status, CancellationToken ct = default);
        Task<IEnumerable<OrderModel>> GetAvailableDeliveriesAsync(CancellationToken ct = default);
        Task<bool> CompleteDeliveryAsync(Guid orderId, CancellationToken ct = default);
    }
}