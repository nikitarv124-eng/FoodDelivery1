using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Models.Shared
{
    public class AddressDto
    {
        public string Street { get; set; }      // Улица и дом
        public string City { get; set; }        // Город
        public string PostalCode { get; set; }  // Индекс
    }
}