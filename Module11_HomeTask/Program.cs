  // Задание 1: Классы (Интернет-магазин)
    abstract class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        public void Register() { }
        public void Login() { }
        public void UpdateData() { }
    }

    class Client : User
    {
        public List<Order> Orders { get; set; } = new List<Order>();
        public int LoyaltyPoints { get; set; }
    }

    class Administrator : User
    {
        public void LogAction() { }
    }

    class Category
    {
        public string Name { get; set; }
    }

    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public Category Category { get; set; }

        public void Create() { }
        public void Update() { }
        public void Delete() { }
    }

    class Cart
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public string PromoCode { get; set; }

        public decimal CalculateTotal() => 0;
    }

    class Order
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public Client Client { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
        public decimal Total { get; set; }
        public Payment Payment { get; set; }
        public Delivery Delivery { get; set; }

        public void Create() { }
        public void Cancel() { }
        public void Pay() { }
    }

    class Payment
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }

        public void Process() { }
        public void Refund() { }
    }

    class Delivery
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public string Courier { get; set; }

        public void Send() { }
        public void Track() { }
        public void Complete() { }
    }

    class Review
    {
        public Client Client { get; set; }
        public Product Product { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
    }

    class Warehouse
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }

    // Задание 2: Компоненты логистики

    class Frontend
    {
        public void Request() { }
    }

    class Backend
    {
        public Database Database { get; set; }
        public RouteOptimizer Optimizer { get; set; }
        public WarehouseModule Warehouse { get; set; }

        public void Process() { }
    }

    class Database
    {
        public void Save() { }
    }

    class RouteOptimizer
    {
        public void Calculate() { }
    }

    class CourierIntegration
    {
        public void SendToExternal() { }
    }

    class WarehouseModule
    {
        public void ManageStock() { }
    }

    class NotificationService
    {
        public void Notify() { }
    }

    class Analytics
    {
        public void Report() { }
    }
    class Program
    {
        static void Main()
        {
            var client = new Client { Name = "Ata" };
            var product = new Product { Name = "Pushka", Price = 100000 };

            var order = new Order { Client = client };
            order.Products.Add(product);

            var payment = new Payment { Amount = 1000 };
            order.Payment = payment;

            var delivery = new Delivery { Address = "City Almaty" };
            order.Delivery = delivery;

            Console.WriteLine("OK");
    }
}
//Создана модель интернет-магазина и доставки,
//описаны основные классы, их связи и компоненты системы.
