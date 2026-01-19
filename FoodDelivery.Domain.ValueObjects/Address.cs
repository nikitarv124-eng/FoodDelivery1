using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.ValueObjects
{
    public class Address : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string PostalCode { get; }
        public string? Apartment { get; }
        public string? Notes { get; }

        public static Address FromString(string addressString)
        {
            var parts = addressString.Split(new[] { ", " }, StringSplitOptions.None);
            string? apartment = null;

            // Обработка квартиры (если есть)
            if (parts.Length > 3 && parts[3].StartsWith("кв."))
            {
                apartment = parts[3].Substring(4);
            }

            return new Address(
                street: parts[1],
                city: parts[0],
                postalCode: parts[2],
                apartment: apartment
            );
        }

        public Address(string street, string city, string postalCode,
                      string? apartment = null, string? notes = null)
        {
            Street = street ?? throw new ArgumentNullException(nameof(street));
            City = city ?? throw new ArgumentNullException(nameof(city));
            PostalCode = postalCode ?? throw new ArgumentNullException(nameof(postalCode));
            Apartment = apartment;
            Notes = notes;
        }

        public string FullAddress => $"{City}, {Street}, {PostalCode}" +
                                   (Apartment != null ? $", кв. {Apartment}" : "");

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return PostalCode;
            yield return Apartment ?? string.Empty;
        }
    }
}