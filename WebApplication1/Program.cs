using WebApplication1.Models;

var laptop = new Product { Id = 1, Name = "Laptop Gaming", Price = 1200m };
var mouse = new Product { Id = 2, Name = "Wireless Mouse", Price = 50m };
var monitor = new Product { Id = 3, Name = "4K Monitor", Price = 300m };

var customer1 = new Customer { Id = 1, Name = "Alice" };
var customer2 = new Customer { Id = 2, Name = "Bob" };


var order1 = new Order { Id = 101, Customer = customer1, CustomerId = 1 };
order1.Items.Add(new OrderItem { Product = laptop, ProductId = 1, Quantity = 1, UnitPrice = 1200m });


var order2 = new Order { Id = 102, Customer = customer2, CustomerId = 2 };
order2.Items.Add(new OrderItem { Product = mouse, ProductId = 2, Quantity = 3, UnitPrice = 50m });


var order3 = new Order { Id = 103, Customer = customer1, CustomerId = 1 };
order3.Items.Add(new OrderItem { Product = mouse, ProductId = 2, Quantity = 2, UnitPrice = 50m });

List<Order> allOrdersList = new List<Order> { order1, order2, order3 };

var manager = new AllOrders();

var manager2 = new BestProduct();

string topSpender = manager.GetTopSpenderName(allOrdersList);
Console.WriteLine($"Top Spender: {topSpender}"); 

var popularProducts = manager2.GetPopularProducts(allOrdersList);
Console.WriteLine("\nPopular Products (Total Quantity):");
foreach (var entry in popularProducts)
{
    Console.WriteLine($"- {entry.Key}: {entry.Value} pcs");
}