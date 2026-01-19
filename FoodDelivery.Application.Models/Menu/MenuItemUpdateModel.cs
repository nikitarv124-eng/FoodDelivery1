using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Menu
{
    public class MenuItemUpdateModel
    {
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string? Name { get; set; }

        [StringLength(500, ErrorMessage = "Описание не может превышать 500 символов")]
        public string? Description { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Цена должна быть между 0.01 и 10000")]
        public decimal? Price { get; set; }

        public bool? IsAvailable { get; set; }
    }
}