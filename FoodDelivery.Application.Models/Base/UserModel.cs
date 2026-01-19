
/// <summary>
/// Конкретная реализация модели пользователя
/// </summary>
namespace FoodDelivery.Application.Models.Users
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; } // Будет маппиться из PhoneNumber.Number
        public string Address { get; set; } // Будет маппиться из Address.FullAddress
    }
}