using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuctionTrading.Domain.Entities.Base;

using FoodDelivery.Domain.ValueObjects;

namespace FoodDelivery.Domain.Entities
{
    public class User : Entity<Guid>
    {
        public string Name { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; } // Изменено на Value Object
        public Address Address { get; private set; } // Изменено на Value Object
        public string Email { get; private set; }


        public User(Guid id, string name, PhoneNumber phoneNumber, Address address, string email)
            : base(id)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            Email = email;


        }

        protected User() : base() { }

        public void UpdateContactInfo(PhoneNumber phoneNumber, Address address)
        {
            PhoneNumber = phoneNumber ?? throw new ArgumentNullException(nameof(phoneNumber));
            Address = address ?? throw new ArgumentNullException(nameof(address));
        }
    }
}