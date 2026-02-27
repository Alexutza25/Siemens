namespace WebApplication1.Models
{public class BestProduct{
    public Dictionary<string, int> GetPopularProducts(List<Order> allOrders)
    {
    if (allOrders == null || !allOrders.Any())
        return new Dictionary<string, int>();

    return allOrders
                .SelectMany(o => o.Items) // collect all order items from all orders
                .Where(item => item.Product != null) // for safety, ensure the product is not null
                .GroupBy(item => item.Product.Name) // group by product name
                .ToDictionary(
                    group => group.Key, // name of the product becomes the key
                    group => group.Sum(item => item.Quantity) // total quantity sold becomes the value
                );
    }
}}
