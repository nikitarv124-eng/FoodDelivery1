using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Base;

namespace FoodDelivery.Application.Models.Menu
{
    public class MenuItemModel : IModel<Guid>
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsVegetarian { get; set; }
        public bool HasAllergens { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}