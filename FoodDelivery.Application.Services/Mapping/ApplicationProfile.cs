using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using FoodDelivery.Application.Models;
using FoodDelivery.Application.Models.Base;
using FoodDelivery.Application.Models.Menu;
using FoodDelivery.Application.Models.Orders;
using FoodDelivery.Application.Models.Restaurants;
using FoodDelivery.Application.Models.Users;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Domain.ValueObjects;

namespace FoodDelivery.Application.Services.Mapping
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            // User
            CreateMap<User, UserModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber));

            CreateMap<UserRegisterModel, User>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

            // Restaurant
            CreateMap<Restaurant, RestaurantModel>();

            CreateMap<RestaurantCreateModel, Restaurant>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

            // MenuItem
            CreateMap<MenuItem, MenuItemModel>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<MenuItemCreateModel, MenuItem>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

            // Order
            CreateMap<Order, OrderModel>();

            CreateMap<OrderCreateModel, Order>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => OrderStatus.Created));
        }
    }
}