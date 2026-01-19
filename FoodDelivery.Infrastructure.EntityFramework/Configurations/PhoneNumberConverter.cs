using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using FoodDelivery.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace FoodDelivery.Infrastructure.EntityFramework.Converters
{
    public class PhoneNumberConverter : ValueConverter<PhoneNumber, string>
    {
        public PhoneNumberConverter()
            : base(
                model => model.Number, // PhoneNumber -> string
                provider => new PhoneNumber(provider)) // string -> PhoneNumber
        {
        }
    }
}