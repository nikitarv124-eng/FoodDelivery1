using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Models.Shared
{
    public class PaymentDto
    {
        public string Type { get; set; }  // "cash", "card", "online"
        public string CardLast4Digits { get; set; } // Для карт: "1234"
    }
}