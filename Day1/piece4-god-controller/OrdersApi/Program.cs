using Microsoft.EntityFrameworkCore;
using OrdersApi.Data;
using OrdersApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=orders.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Keyboard", Price = 49.99m, Stock = 20 },
            new Product { Name = "Mouse", Price = 19.99m, Stock = 50 },
            new Product { Name = "Monitor", Price = 199.99m, Stock = 5 },
            new Product { Name = "USB Cable", Price = 4.99m, Stock = 100 });
        db.SaveChanges();
    }
}

app.MapControllers();
app.Run();

public partial class Program { }