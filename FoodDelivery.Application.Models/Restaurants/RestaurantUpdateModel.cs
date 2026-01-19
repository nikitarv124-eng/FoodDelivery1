using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Restaurants
{
    public class RestaurantUpdateModel
    {
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string? Name { get; set; }

        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string? Phone { get; set; }

        public bool? IsActive { get; set; }
    }
}