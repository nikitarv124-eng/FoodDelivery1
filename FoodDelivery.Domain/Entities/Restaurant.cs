using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionTrading.Domain.Entities.Base;

namespace FoodDelivery.Domain.Entities
{
    public class Restaurant : Entity<Guid>
    {
        public string Name { get; private set; }
        public string CuisineType { get; private set; }
        public string Address { get; private set; }
        public string PhoneNumber { get; private set; }

        private readonly List<MenuItem> _menuItems = new();
        public IReadOnlyCollection<MenuItem> MenuItems => _menuItems.AsReadOnly();

        public Restaurant(Guid id, string name, string cuisineType, string address, string phoneNumber)
            : base(id)
        {
            Name = name;
            CuisineType = cuisineType;
            Address = address;
            PhoneNumber = phoneNumber;
        }

        protected Restaurant() : base() { }

        public void AddMenuItem(MenuItem item)
        {
            _menuItems.Add(item);
        }

        public void RemoveMenuItem(Guid menuItemId)
        {
            var item = _menuItems.FirstOrDefault(i => i.Id.Equals(menuItemId));
            if (item != null)
            {
                _menuItems.Remove(item);
            }
        }
    }
}