namespace WebApplication1.Models
{
public class AllOrders
{
    
    public string GetTopSpenderName(List<Order> allOrders)
    {
        if (allOrders == null || !allOrders.Any())
            return "No orders found";


        var topSpender = allOrders
            .Where(o => o.Customer != null) // make sure we only consider orders with a valid customer
            .GroupBy(o => o.Customer.Name)  // group by customer name
            .Select(group => new 
            {
                CustomerName = group.Key,
                TotalSpent = group.Sum(o => o.CalculateTotal()) // make the total spent calculation for each customer
            })
            .OrderByDescending(x => x.TotalSpent) // put the highest spender on top
            .FirstOrDefault(); // get the top spender

        return topSpender?.CustomerName ?? "Unknown";
        //the null-coalescing operators (?. and ??) 
        // ensure the method returns Unknown instead of crashing if no data is found

    }
}
}