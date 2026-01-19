using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionTrading.Domain.Entities.Base;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Entities
{
    public class MenuItem : Entity<Guid>
    {
        public Guid RestaurantId { get; private set; }
        public string Name { get; private set; }
        public MenuItemType Type { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }

        public MenuItem(Guid id, Guid restaurantId, string name, MenuItemType type,
            string description, decimal price) : base(id)
        {
            RestaurantId = restaurantId;
            Name = name;
            Type = type;
            Description = description;
            Price = price;
        }

        protected MenuItem() : base() { }

        public void UpdateDetails(string name, string description, decimal price)
        {
            Name = name;
            Description = description;
            Price = price;
        }
    }
}