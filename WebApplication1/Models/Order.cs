namespace WebApplication1.Models

{
    using WebApplication1.Models;

    public class Order{
    
   public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    
    // Legătura cu clientul
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    public decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in Items)
        {
            total += item.Subtotal;
        }

        
        if (total > 500)
        {
            total *= 0.9m; 
        }

        return total;
    }
}
}
