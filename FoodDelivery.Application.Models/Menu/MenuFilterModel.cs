using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Models.Menu
{
    public class MenuFilterModel
    {
        public Guid? RestaurantId { get; set; }
        public string? Category { get; set; }
        public bool? VegetarianOnly { get; set; }
        public bool? AvailableOnly { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}