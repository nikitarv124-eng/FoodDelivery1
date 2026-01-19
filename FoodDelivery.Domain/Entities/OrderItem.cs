using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionTrading.Domain.Entities.Base;

namespace FoodDelivery.Domain.Entities
{
    public class OrderItem : Entity<Guid>
    {
        public Guid OrderId { get; private set; }
        public Guid MenuItemId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public OrderItem(Guid id, Guid orderId, Guid menuItemId, string name,
            decimal price, int quantity) : base(id)
        {
            OrderId = orderId;
            MenuItemId = menuItemId;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        protected OrderItem() : base() { }

        public void IncreaseQuantity(int amount)
        {
            Quantity += amount;
        }
    }
}