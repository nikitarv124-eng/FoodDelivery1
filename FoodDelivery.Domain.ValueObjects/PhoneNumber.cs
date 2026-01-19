

namespace FoodDelivery.Domain.ValueObjects
{
    public class PhoneNumber : ValueObject
    {
        public string Number { get; }

        public PhoneNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Phone number cannot be empty");

            // Базовая валидация формата
            if (!System.Text.RegularExpressions.Regex.IsMatch(number, @"^\+?[0-9\s\-\(\)]{7,}$"))
                throw new ArgumentException("Invalid phone number format");

            Number = number;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Number;
        }

        public override string ToString() => Number;
    }
}