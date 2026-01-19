using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Users
{
    public class UserUpdateModel
    {
        public Guid Id { get; set; }

        [StringLength(50, ErrorMessage = "Имя не может превышать 50 символов")]
        public string? Name { get; set; }

        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string? Phone { get; set; }
    }
}