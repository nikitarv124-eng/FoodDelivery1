using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionTrading.Domain.Entities.Base;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Entities
{
    public class Order : Entity<Guid>
    {
        public Guid UserId { get; private set; }
        public Guid RestaurantId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string DeliveryAddress { get; private set; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public Order(Guid id, Guid userId, Guid restaurantId, string deliveryAddress)
            : base(id)
        {
            UserId = userId;
            RestaurantId = restaurantId;
            DeliveryAddress = deliveryAddress;
            OrderDate = DateTime.UtcNow;
            Status = OrderStatus.Created;
            TotalAmount = 0;
        }

        protected Order() : base() { }

        public void AddItem(OrderItem item)
        {
            _items.Add(item);
            CalculateTotal();
        }

        public void RemoveItem(Guid itemId)
        {
            var item = _items.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                _items.Remove(item);
                CalculateTotal();
            }
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }

        private void CalculateTotal()
        {
            TotalAmount = _items.Sum(i => i.Price * i.Quantity);
        }
    }
}