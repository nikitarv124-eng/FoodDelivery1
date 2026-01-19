using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Repositories.Abstractions
{
    /// <summary>
    /// Интерфейс Unit of Work для управления транзакциями
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IOrderRepository Orders { get; }
        IRestaurantRepository Restaurants { get; }
        IMenuItemRepository MenuItems { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default);
    }
}