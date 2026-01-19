using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Application.Models.Base;

    namespace FoodDelivery.Application.Models.Orders
    {
        public class OrderItemModel
        {
            public required Guid Id { get; set; }
            public required Guid MenuItemId { get; set; }
            public required string Name { get; set; }
            public required decimal Price { get; set; }
            public required int Quantity { get; set; }
        }
    }