using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using FoodDelivery.Application.Models.Orders;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services.Mapping
{
    public class OrdersProfile : Profile
    {
        public OrdersProfile()
        {
            CreateMap<OrderItem, OrderItemModel>();

            CreateMap<OrderItemCreateModel, OrderItem>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));
        }
    }
}