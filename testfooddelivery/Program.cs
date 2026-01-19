using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodDelivery.ConsoleApp
{
    class Program
    {
        private static List<User> _users = new();
        private static List<Restaurant> _restaurants = new();
        private static List<MenuItem> _menuItems = new();
        private static List<Order> _orders = new();

        private static User _currentCustomer;
        private static Restaurant _currentRestaurant;

        static void Main(string[] args)
        {
            InitializeTestData();

            Console.WriteLine("Добро пожаловать в систему доставки еды");

            while (true)
            {
                Console.WriteLine("\nВыберите роль:");
                Console.WriteLine("1. Заказчик");
                Console.WriteLine("2. Ресторан");
                Console.WriteLine("0. Выход");

                var roleChoice = Console.ReadLine();

                switch (roleChoice)
                {
                    case "1":
                        CustomerMenu();
                        break;
                    case "2":
                        RestaurantMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор роли");
                        break;
                }
            }
        }

        private static void InitializeTestData()
        {
            // Тестовый заказчик
            var userAddress = new Address("Ленина", "Москва", "100000");
            var userPhone = new PhoneNumber("+79123456789");

            var user = new User(
                id: Guid.NewGuid(),
                name: "Иван Петров",
                phoneNumber: userPhone,
                address: userAddress,
                email: "ivan@example.com"
            );
            _users.Add(user);
            _currentCustomer = user;

            // Тестовый ресторан
            var restaurantAddress = new Address("Тверская", "Москва", "125009");
            var restaurantPhone = new PhoneNumber("+79001234567");

            var restaurant = new Restaurant(
                id: Guid.NewGuid(),
                name: "Бургер Кинг",
                cuisineType: "Фастфуд",
                address: restaurantAddress,
                phone: restaurantPhone
            );
            _restaurants.Add(restaurant);
            _currentRestaurant = restaurant;

            // Тестовое блюдо
            var menuItem = new MenuItem(
                id: Guid.NewGuid(),
                restaurantId: restaurant.Id,
                name: "Чизбургер",
                description: "Сочный чизбургер",
                price: 150,
                isAvailable: true
            );
            _menuItems.Add(menuItem);

            Console.WriteLine("Тестовые данные загружены.");
        }

        private static void CustomerMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Меню заказчика ---");
                Console.WriteLine("1. Просмотреть рестораны");
                Console.WriteLine("2. Просмотреть меню ресторана");
                Console.WriteLine("3. Создать заказ");
                Console.WriteLine("4. Просмотреть мои заказы");
                Console.WriteLine("0. Назад");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewRestaurants();
                        break;
                    case "2":
                        ViewRestaurantMenu();
                        break;
                    case "3":
                        CreateOrder();
                        break;
                    case "4":
                        ViewMyOrders();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        private static void RestaurantMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Меню ресторана ---");
                Console.WriteLine("1. Просмотреть заказы");
                Console.WriteLine("2. Обновить статус заказа");
                Console.WriteLine("3. Добавить блюдо");
                Console.WriteLine("4. Удалить блюдо");
                Console.WriteLine("0. Назад");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewAllOrders();
                        break;
                    case "2":
                        UpdateOrderStatus();
                        break;
                    case "3":
                        AddMenuItem();
                        break;
                    case "4":
                        RemoveMenuItem();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        private static void ViewRestaurants()
        {
            Console.WriteLine("Доступные рестораны:");
            foreach (var r in _restaurants)
            {
                Console.WriteLine($"ID: {r.Id}, Название: {r.Name}, Адрес: {r.Address.ToString()}");
            }
        }

        private static void ViewRestaurantMenu()
        {
            Console.Write("Введите ID ресторана: ");
            if (!Guid.TryParse(Console.ReadLine(), out var restaurantId))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            var items = _menuItems.Where(i => i.RestaurantId == restaurantId).ToList();

            Console.WriteLine($"\nМеню ресторана {restaurantId}:");
            foreach (var item in items)
            {
                Console.WriteLine($"ID: {item.Id}, {item.Name} - {item.Price} руб.");
            }
        }

        private static void CreateOrder()
        {
            Console.Write("Введите ID ресторана: ");
            if (!Guid.TryParse(Console.ReadLine(), out var restaurantId))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            var restaurant = _restaurants.Find(r => r.Id == restaurantId);
            if (restaurant == null)
            {
                Console.WriteLine("Ресторан не найден");
                return;
            }

            var menuItems = _menuItems.Where(m => m.RestaurantId == restaurantId && m.IsAvailable).ToList();
            if (!menuItems.Any())
            {
                Console.WriteLine("В ресторане нет доступных блюд");
                return;
            }

            Console.WriteLine("Выберите блюда (введите номера через пробел, например: 1 2 3)");
            for (int i = 0; i < menuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {menuItems[i].Name} - {menuItems[i].Price} руб.");
            }

            var selectedIndices = Console.ReadLine()?.Split(' ')
                                          .Select(int.Parse)
                                          .Where(i => i > 0 && i <= menuItems.Count)
                                          .ToList();

            if (selectedIndices == null || !selectedIndices.Any())
            {
                Console.WriteLine("Не выбрано ни одно блюдо");
                return;
            }

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var index in selectedIndices)
            {
                var item = menuItems[index - 1];

                Console.Write($"Количество {item.Name}: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Некорректное количество");
                    continue;
                }

                var orderItem = new OrderItem(
                    id: Guid.NewGuid(),
                    orderId: Guid.NewGuid(),
                    menuItemId: item.Id,
                    name: item.Name,
                    price: item.Price,
                    quantity: quantity
                );

                orderItems.Add(orderItem);
                totalAmount += orderItem.Price * orderItem.Quantity;
            }

            if (!orderItems.Any())
            {
                Console.WriteLine("Заказ не может быть пустым");
                return;
            }

            var order = new Order(
                id: Guid.NewGuid(),
                userId: _currentCustomer.Id,
                restaurantId: restaurantId,
                deliveryAddress: _currentCustomer.Address
            );

            foreach (var item in orderItems)
            {
                order.AddItem(item);
            }

            _orders.Add(order);
            Console.WriteLine($"Заказ #{order.Id} создан на сумму {totalAmount} руб.");
        }

        private static void ViewMyOrders()
        {
            var myOrders = _orders.Where(o => o.UserId == _currentCustomer.Id).ToList();
            Console.WriteLine("Ваши заказы:");
            foreach (var order in myOrders)
            {
                Console.WriteLine($"Заказ #{order.Id}, Статус: {order.Status}, Сумма: {order.TotalAmount} руб.");
            }
        }

        private static void ViewAllOrders()
        {
            var restaurantOrders = _orders.Where(o => o.RestaurantId == _currentRestaurant.Id).ToList();
            Console.WriteLine("Все заказы:");

            foreach (var order in restaurantOrders)
            {
                Console.WriteLine($"Заказ #{order.Id}, Статус: {order.Status}, Сумма: {order.TotalAmount} руб.");
            }
        }

        private static void UpdateOrderStatus()
        {
            Console.Write("Введите ID заказа: ");
            if (!Guid.TryParse(Console.ReadLine(), out var orderId))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            var order = _orders.Find(o => o.Id == orderId);
            if (order == null)
            {
                Console.WriteLine("Заказ не найден");
                return;
            }

            Console.WriteLine("Доступные статусы:");
            Console.WriteLine("1. Created");
            Console.WriteLine("2. Draft");
            Console.WriteLine("3. RestaurantConfirmed");
            Console.WriteLine("4. CookingInProgress");
            Console.WriteLine("5. ReadyForCourier");
            Console.WriteLine("6. OnDeliveryWay");
            Console.WriteLine("7. Delivered");
            Console.WriteLine("8. UserCancelled");
            Console.WriteLine("9. RestaurantRejected");

            Console.Write("Выберите новый статус: ");
            var statusInput = Console.ReadLine();

            var status = statusInput switch
            {
                "1" => OrderStatus.Created,
                "2" => OrderStatus.Draft,
                "3" => OrderStatus.RestaurantConfirmed,
                "4" => OrderStatus.CookingInProgress,
                "5" => OrderStatus.ReadyForCourier,
                "6" => OrderStatus.OnDeliveryWay,
                "7" => OrderStatus.Delivered,
                "8" => OrderStatus.UserCancelled,
                "9" => OrderStatus.RestaurantRejected,
                _ => OrderStatus.Draft
            };

            order.UpdateStatus(status);
            Console.WriteLine("Статус обновлён");
        }

        private static void AddMenuItem()
        {
            Console.Write("Введите название блюда: ");
            var name = Console.ReadLine();

            Console.Write("Введите описание: ");
            var description = Console.ReadLine();

            Console.Write("Введите цену: ");
            if (!decimal.TryParse(Console.ReadLine(), out var price) || price <= 0)
            {
                Console.WriteLine("Некорректная цена");
                return;
            }

            var menuItem = new MenuItem(
                id: Guid.NewGuid(),
                restaurantId: _currentRestaurant.Id,
                name: name,
                description: description,
                price: price,
                isAvailable: true
            );

            _menuItems.Add(menuItem);
            Console.WriteLine($"Блюдо '{name}' добавлено");
        }

        private static void RemoveMenuItem()
        {
            Console.Write("Введите ID блюда: ");
            if (!Guid.TryParse(Console.ReadLine(), out var itemId))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            var menuItem = _menuItems.Find(m => m.Id == itemId);
            if (menuItem != null)
            {
                _menuItems.Remove(menuItem);
                Console.WriteLine("Блюдо удалено");
            }
            else
            {
                Console.WriteLine("Блюдо не найдено");
            }
        }
    }

    public class User
    {
        public Guid Id { get; }
        public string Name { get; }
        public PhoneNumber PhoneNumber { get; }
        public Address Address { get; }
        public string Email { get; }

        public User(Guid id, string name, PhoneNumber phoneNumber, Address address, string email)
        {
            Id = id;
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            Email = email;
        }
    }

    public class Restaurant
    {
        public Guid Id { get; }
        public string Name { get; }
        public string CuisineType { get; }
        public Address Address { get; }
        public PhoneNumber PhoneNumber { get; }

        public Restaurant(Guid id, string name, string cuisineType, Address address, PhoneNumber phone)
        {
            Id = id;
            Name = name;
            CuisineType = cuisineType;
            Address = address;
            PhoneNumber = phone;
        }
    }

    public class MenuItem
    {
        public Guid Id { get; }
        public Guid RestaurantId { get; }
        public string Name { get; }
        public string Description { get; }
        public decimal Price { get; }
        public bool IsAvailable { get; }

        public MenuItem(Guid id, Guid restaurantId, string name, string description, decimal price, bool isAvailable)
        {
            Id = id;
            RestaurantId = restaurantId;
            Name = name;
            Description = description;
            Price = price;
            IsAvailable = isAvailable;
        }
    }

    public class Order
    {
        public Guid Id { get; }
        public Guid UserId { get; }
        public Guid RestaurantId { get; }
        public OrderStatus Status { get; private set; }
        public Address DeliveryAddress { get; }
        public DateTime OrderDate { get; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public decimal TotalAmount => _items.Sum(i => i.Price * i.Quantity);

        public Order(Guid id, Guid userId, Guid restaurantId, Address deliveryAddress)
        {
            Id = id;
            UserId = userId;
            RestaurantId = restaurantId;
            DeliveryAddress = deliveryAddress;
            OrderDate = DateTime.Now;
            Status = OrderStatus.Created;
        }

        public void AddItem(OrderItem item)
        {
            _items.Add(item);
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }
    }

    public class OrderItem
    {
        public Guid Id { get; }
        public Guid OrderId { get; }
        public Guid MenuItemId { get; }
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; }

        public OrderItem(Guid id, Guid orderId, Guid menuItemId, string name, decimal price, int quantity)
        {
            Id = id;
            OrderId = orderId;
            MenuItemId = menuItemId;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class Address
    {
        public string Street { get; }
        public string City { get; }
        public string PostalCode { get; }
        public string? Apartment { get; }
        public string? Notes { get; }

        public Address(string street, string city, string postalCode, string? apartment = null, string? notes = null)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
            Apartment = apartment;
            Notes = notes;
        }

        public override string ToString()
        {
            return $"{City}, {Street}, {PostalCode}" + (Apartment != null ? $", кв. {Apartment}" : "");
        }
    }

    public class PhoneNumber
    {
        public string Number { get; }

        public PhoneNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Номер телефона не может быть пустым");

            Number = number;
        }

        public override string ToString()
        {
            return Number;
        }
    }

    public enum OrderStatus
    {
        Created = 0,
        Draft = 1,
        RestaurantConfirmed = 2,
        CookingInProgress = 3,
        ReadyForCourier = 4,
        CourierAssigned = 5,
        OnDeliveryWay = 6,
        Delivered = 7,
        SystemCancelled = 8,
        UserCancelled = 9,
        RestaurantRejected = 10
    }

    public enum MenuItemType
    {
        Appetizer,
        MainCourse,
        Dessert,
        Drink
    }
}