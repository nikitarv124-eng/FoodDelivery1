using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Application.Models.Base;

namespace FoodDelivery.Application.Models.Base
{
    public interface IUserCreateModel : ICreateModel
    {
        string Name { get; }
        string Email { get; }
        string Phone { get; }
    }
}