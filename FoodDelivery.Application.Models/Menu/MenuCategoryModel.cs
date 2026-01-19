using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Application.Models.Menu
{
    public class MenuCategoryModel
    {
        public string Name { get; set; }
        public List<MenuItemModel> Items { get; set; } = new();
        public int ItemsCount => Items.Count;
    }
}