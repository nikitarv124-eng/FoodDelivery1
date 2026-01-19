using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Exceptions
{
    /// <summary>
    /// Ошибка валидации данных
    /// </summary>
    public class DomainValidationException : DomainException
    {
        public string FieldName { get; }

        public DomainValidationException(
            string fieldName,
            string message)
            : base($"Validation failed for {fieldName}: {message}")
        {
            FieldName = fieldName;
        }
    }

    /// <summary>
    /// Некорректное значение цены
    /// </summary>
    public class InvalidPriceException : DomainValidationException
    {
        public decimal Price { get; }

        public InvalidPriceException(decimal price)
            : base("Price", $"Invalid price value: {price}")
        {
            Price = price;
        }
    }
}