using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.ValueObjects
{
    public class Rating : ValueObject
    {
        public decimal Value { get; }

        public Rating(decimal value)
        {
            if (value < 1 || value > 5)
                throw new ArgumentException("Rating must be between 1 and 5");

            Value = Math.Round(value, 1); // Округляем до одного знака
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator decimal(Rating rating) => rating.Value;
        public static explicit operator Rating(decimal value) => new(value);
    }
}