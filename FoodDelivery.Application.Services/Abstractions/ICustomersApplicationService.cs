using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Users;
using System.Threading;
using System.Threading.Tasks;
using FoodDelivery.Application.Models.Base;

namespace FoodDelivery.Application.Services.Abstractions
{
    public interface ICustomersApplicationService
    {
        Task<UserModel?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<UserModel?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<UserProfileModel?> GetProfileAsync(Guid userId, CancellationToken ct = default);
        Task<UserModel> RegisterAsync(UserRegisterModel model, CancellationToken ct = default);
        Task<bool> UpdateAsync(UserUpdateModel model, CancellationToken ct = default);
        Task<bool> UpdateAddressAsync(Guid userId, UserAddressModel address, CancellationToken ct = default);
        Task<bool> ChangePasswordAsync(Guid userId, PasswordChangeModel model, CancellationToken ct = default);
    }
}