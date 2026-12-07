# Prompt used to generate the legacy code

```
I am doing a refactoring exercise. Write a deliberately bad, legacy-style
OrderController.cs for an ASP.NET Core 10 Web API project, about 300 lines,
as if written years ago by a rushed developer.

The code must have these smells:
- One giant POST /api/orders action that mixes business logic, EF Core data
  access, validation and HTTP response building inline
- Four empty catch { } blocks that swallow exceptions
- Synchronous EF Core calls (ToList(), SaveChanges(), First()) inside an
  async action
- Returns object instead of typed responses
- A couple of subtle bugs: one off-by-one error and one possible null
  dereference
- No tests

The domain is orders: an order has a customer, a list of items (product id,
quantity, unit price), a discount rule, and a total. The POST should validate
the input, check product stock, apply a discount, calculate the total, save
the order and reduce stock.

So that the project compiles and runs, also give me, each in its own file:
- Models for Order, OrderItem and Product
- An AppDbContext using SQLite
- A Program.cs that registers AppDbContext (Data Source=orders.db), calls
  AddControllers() and MapControllers(), and creates the database with
  EnsureCreated(), seeding a few products

Do NOT add comments that point out the problems, and do NOT make the code
good. Keep all the bad code in OrderController.cs only.
```
