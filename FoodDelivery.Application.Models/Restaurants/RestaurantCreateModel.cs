using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Application.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Restaurants
{
    public class RestaurantCreateModel : ICreateModel
    {
        [Required(ErrorMessage = "Название ресторана обязательно")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Тип кухни обязателен")]
        public string CuisineType { get; set; }

        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(200, ErrorMessage = "Адрес не может превышать 200 символов")]
        public string Address { get; set; }

        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string Phone { get; set; }
    }
}