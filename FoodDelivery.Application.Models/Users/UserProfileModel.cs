using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Base;

namespace FoodDelivery.Application.Models.Users
{
    public class UserProfileModel : IModel<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime RegistrationDate { get; set; }
        public List<UserAddressModel> Addresses { get; set; } = new();
    }
}