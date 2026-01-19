using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Users;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories.Abstractions;
using FoodDelivery.Domain.ValueObjects;
using AutoMapper;

namespace FoodDelivery.Application.Services
{
    public class CustomersService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public CustomersService(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }


        public async Task<UserModel> GetUserAsync(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            return _mapper.Map<UserModel>(user);
        }

        public async Task UpdateUserContactsAsync(Guid userId, string phone, string address)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) throw new ArgumentException("User not found");

            // Создаем Value Objects из строк
            var phoneNumber = new PhoneNumber(phone);
            var userAddress = Address.FromString(address);

            user.UpdateContactInfo(phoneNumber, userAddress);
            await _userRepo.UpdateAsync(user);
        }
    }
}