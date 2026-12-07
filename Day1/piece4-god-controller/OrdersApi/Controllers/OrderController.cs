using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersApi.Data;
using OrdersApi.Models;

namespace OrdersApi.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private AppDbContext db;

        public OrderController(AppDbContext context)
        {
            db = context;
        }

        [HttpPost]
        public async Task<object> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var errors = new List<string>();
            decimal subtotal = 0;
            decimal discount = 0;
            decimal total = 0;
            var order = new Order();
            var orderItems = new List<OrderItem>();
            var products = new List<Product>();

            // validation
            if (request == null)
            {
                Response.StatusCode = 400;
                return "bad request";
            }

            if (request.CustomerName == "" || request.CustomerName.Length < 2)
            {
                errors.Add("customer name invalid");
            }
            if (request.CustomerEmail == null || !request.CustomerEmail.Contains("@"))
            {
                errors.Add("email invalid");
            }
            if (request.Items == null || request.Items.Count == 0)
            {
                errors.Add("no items");
            }
            else
            {
                if (request.Items.Count > 20)
                {
                    errors.Add("too many items");
                }
                for (int i = 0; i < request.Items.Count; i++)
                {
                    if (request.Items[i].Quantity <= 0)
                    {
                        errors.Add("item " + i + " quantity invalid");
                    }
                    if (request.Items[i].Quantity > 100)
                    {
                        errors.Add("item " + i + " quantity too large");
                    }
                }
            }
            if (errors.Count > 0)
            {
                Response.StatusCode = 400;
                return new { errors = errors };
            }

            // stock check and pricing
            foreach (var item in request.Items)
            {
                try
                {
                    var product = db.Products.Where(p => p.Id == item.ProductId).FirstOrDefault();
                    if (product.Stock <= item.Quantity)
                    {
                        Response.StatusCode = 409;
                        return "not enough stock for " + product.Name;
                    }
                    products.Add(product);
                    orderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                    subtotal = subtotal + (product.Price * item.Quantity);
                }
                catch
                {
                }
            }

            // discount
            if (subtotal > 500)
            {
                discount = subtotal * 0.15m;
            }
            else if (subtotal > 200)
            {
                discount = subtotal * 0.10m;
            }
            else if (subtotal > 100)
            {
                discount = subtotal * 0.05m;
            }

            if (request.CouponCode != null && request.CouponCode != "")
            {
                try
                {
                    if (request.CouponCode.ToUpper() == "WELCOME10")
                    {
                        discount = discount + (subtotal * 0.10m);
                    }
                    else if (request.CouponCode.ToUpper() == "FREESHIP")
                    {
                        discount = discount + 5;
                    }
                    else if (request.CouponCode.ToUpper() == "VIP20")
                    {
                        discount = discount + (subtotal * 0.20m);
                    }
                }
                catch
                {
                }
            }

            if (discount > subtotal)
            {
                discount = subtotal;
            }
            total = subtotal - discount;
            decimal tax = total * 0.18m;
            total = total + tax;
            if (total < 50)
            {
                total = total + 7.5m;
            }

            // save
            order.CustomerName = request.CustomerName;
            order.CustomerEmail = request.CustomerEmail;
            order.CreatedAt = DateTime.Now;
            order.Subtotal = subtotal;
            order.Discount = discount;
            order.Total = total;
            order.Status = "NEW";
            order.Items = orderItems;

            try
            {
                db.Orders.Add(order);
                db.SaveChanges();

                for (int i = 0; i < products.Count; i++)
                {
                    products[i].Stock = products[i].Stock - request.Items[i].Quantity;
                }
                db.SaveChanges();
            }
            catch
            {
            }

            Console.WriteLine("Order " + order.Id + " received for " + order.CustomerEmail);

            Response.StatusCode = 201;
            return new { id = order.Id, total = total, status = order.Status };
        }

        [HttpPost("quote")]
        public object GetQuote([FromBody] CreateOrderRequest request)
        {
            decimal subtotal = 0;
            decimal discount = 0;
            foreach (var item in request.Items)
            {
                var product = db.Products.Find(item.ProductId);
                subtotal = subtotal + (product.Price * item.Quantity);
            }
            if (subtotal > 500)
            {
                discount = subtotal * 0.15m;
            }
            else if (subtotal > 200)
            {
                discount = subtotal * 0.10m;
            }
            else if (subtotal > 100)
            {
                discount = subtotal * 0.05m;
            }
            var total = (subtotal - discount) * 1.18m;
            return new { subtotal = subtotal, discount = discount, total = total };
        }

        [HttpGet("{id}")]
        public object GetOrder(int id)
        {
            var order = db.Orders.Include(o => o.Items).Where(o => o.Id == id).FirstOrDefault();
            if (order == null)
            {
                Response.StatusCode = 404;
                return "not found";
            }
            return order;
        }

        [HttpGet]
        public object GetOrders(int page = 1, int pageSize = 10)
        {
            var list = db.Orders.OrderBy(o => o.Id).Skip(page * pageSize).Take(pageSize).ToList();
            return list;
        }

        [HttpPost("{id}/cancel")]
        public async Task<object> CancelOrder(int id)
        {
            var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == id);
            if (order.Status == "CANCELLED")
            {
                Response.StatusCode = 400;
                return "already cancelled";
            }
            foreach (var item in order.Items)
            {
                var product = db.Products.Find(item.ProductId);
                product.Stock = product.Stock + item.Quantity;
            }
            order.Status = "CANCELLED";
            db.SaveChanges();
            return "ok";
        }
    }
}