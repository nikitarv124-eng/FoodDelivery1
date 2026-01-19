using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Base;

namespace FoodDelivery.Application.Models.Restaurants
{
    public class RestaurantModel : IModel<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string CuisineType { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
    }
}