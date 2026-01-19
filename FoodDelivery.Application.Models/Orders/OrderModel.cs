using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Models.Orders
{
    public class OrderModel
    {
        public required Guid Id { get; set; }
        public required Guid UserId { get; set; }
        public required Guid RestaurantId { get; set; }
        public required string Status { get; set; }
        public required decimal TotalAmount { get; set; }
        public required List<OrderItemModel> Items { get; set; }
    }
}