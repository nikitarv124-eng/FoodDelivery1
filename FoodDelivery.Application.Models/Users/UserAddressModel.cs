using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Users
{
    public class UserAddressModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(200, ErrorMessage = "Адрес не может превышать 200 символов")]
        public string AddressLine { get; set; }

        [Required(ErrorMessage = "Город обязателен")]
        public string City { get; set; }

        [Required(ErrorMessage = "Индекс обязателен")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Неверный формат индекса")]
        public string PostalCode { get; set; }

        public bool IsPrimary { get; set; }
    }
}