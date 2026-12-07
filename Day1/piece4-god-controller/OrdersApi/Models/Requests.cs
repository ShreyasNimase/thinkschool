namespace OrdersApi.Models;

public class CreateOrderRequest
{
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public string CouponCode { get; set; }
    public List<OrderItemRequest> Items { get; set; }
}

public class OrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}