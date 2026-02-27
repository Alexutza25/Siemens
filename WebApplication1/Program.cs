using WebApplication1.Models;

// 1. Definim produsele din catalog
var laptop = new Product { Id = 1, Name = "Laptop Gaming", Price = 1200m };
var mouse = new Product { Id = 2, Name = "Wireless Mouse", Price = 50m };
var monitor = new Product { Id = 3, Name = "4K Monitor", Price = 300m };

// 2. Cream clienții
var customer1 = new Customer { Id = 1, Name = "Alice" };
var customer2 = new Customer { Id = 2, Name = "Bob" };

// 3. Comanda 1: Alice cumpără un Laptop (Peste 500€ -> Discount 10%)
// Pret brut: 1200, Pret final: 1080
var order1 = new Order { Id = 101, Customer = customer1, CustomerId = 1 };
order1.Items.Add(new OrderItem { Product = laptop, ProductId = 1, Quantity = 1, UnitPrice = 1200m });

// 4. Comanda 2: Bob cumpără 3 Mouse-uri (Sub 500€ -> Fara discount)
// Pret brut: 150, Pret final: 150
var order2 = new Order { Id = 102, Customer = customer2, CustomerId = 2 };
order2.Items.Add(new OrderItem { Product = mouse, ProductId = 2, Quantity = 3, UnitPrice = 50m });

// 5. Comanda 3: Alice revine și mai cumpără 2 Mouse-uri
// Pret brut: 100, Pret final: 100
var order3 = new Order { Id = 103, Customer = customer1, CustomerId = 1 };
order3.Items.Add(new OrderItem { Product = mouse, ProductId = 2, Quantity = 2, UnitPrice = 50m });

// Punem toate comenzile într-o listă
List<Order> allOrdersList = new List<Order> { order1, order2, order3 };

// --- TESTARE METODE ---
var manager = new AllOrders();

var manager2 = new BestProduct();

// Test 2.3: Cine a cheltuit cel mai mult? (Alice: 1080 + 100 = 1180€)
string topSpender = manager.GetTopSpenderName(allOrdersList);
Console.WriteLine($"Top Spender: {topSpender}"); 

// Test 2.4: Produse populare (Mouse: 3 + 2 = 5 bucati, Laptop: 1 bucata)
var popularProducts = manager2.GetPopularProducts(allOrdersList);
Console.WriteLine("\nPopular Products (Total Quantity):");
foreach (var entry in popularProducts)
{
    Console.WriteLine($"- {entry.Key}: {entry.Value} pcs");
}