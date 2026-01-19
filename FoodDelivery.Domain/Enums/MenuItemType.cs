using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Enums
{
    /// <summary>
    /// Типы пунктов меню ресторана с категоризацией
    /// </summary>
    public enum MenuItemType
    {
        /// <summary> Холодные закуски и салаты </summary>
        Appetizer = 10,

        /// <summary> Основные горячие блюда </summary>
        MainCourse = 20,

        /// <summary> Гарниры и дополнительные ингредиенты </summary>
        SideDish = 30,

        /// <summary> Супы и бульоны </summary>
        Soup = 40,

        /// <summary> Десерты и сладости </summary>
        Dessert = 50,

        /// <summary> Алкогольные напитки </summary>
        AlcoholicDrink = 60,

        /// <summary> Безалкогольные напитки </summary>
        NonAlcoholicDrink = 70,

        /// <summary> Завтраки </summary>
        Breakfast = 80,

        /// <summary> Детское меню </summary>
        KidsMenu = 90,

        /// <summary> Вегетарианские блюда </summary>
        Vegetarian = 100,

        /// <summary> Сезонные/акционные позиции </summary>
        SeasonalSpecial = 110,

        /// <summary> Комбо-наборы </summary>
        ComboMeal = 120
    }
}