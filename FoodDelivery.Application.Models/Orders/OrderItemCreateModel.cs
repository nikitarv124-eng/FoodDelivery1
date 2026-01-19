using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Models.Orders
{
    public class OrderItemCreateModel
    {
        [Required]
        public required Guid MenuItemId { get; set; }

        [Required]
        public required string Name { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public required decimal Price { get; set; }

        [Required, Range(1, 100)]
        public required int Quantity { get; set; }
    }
}