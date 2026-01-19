using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Application.Models.Base;
using System.ComponentModel.DataAnnotations;


namespace FoodDelivery.Application.Models.Orders
{
    public class OrderCreateModel
    {
        [Required]
        public required Guid UserId { get; set; }

        [Required]
        public required Guid RestaurantId { get; set; }

        [Required]
        public required string DeliveryAddress { get; set; }

        [Required, MinLength(1)]
        public required List<OrderItemCreateModel> Items { get; set; }
    }
}