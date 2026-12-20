using LoyaltyDesk.Database.Entities;

namespace LoyaltyDesk.Database.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        var users = new List<User>
        {
            new()
            {
                Id = "customer-124",
                FullName = "Jon",
                Mobile = "09912345679",
                Email = "jon@example.com"
            },
            new()
            {
                Id = "customer-125",
                FullName = "Alice",
                Mobile = "09987654321",
                Email = "alice@example.com"
            }
        };

        var orders = new List<Order>
        {
            new()
            {
                Id = "order-001",
                UserId = "customer-124",
                TotalAmount = 7500,
                Status = "Completed"
            },
            new()
            {
                Id = "order-002",
                UserId = "customer-125",
                TotalAmount = 12000,
                Status = "Completed"
            }
        };

        var orderItems = new List<OrderItem>
        {
            new()
            {
                OrderId = "order-001",
                ProductName = "Clean Code Book",
                Quantity = 1,
                UnitPrice = 5000
            },
            new()
            {
                OrderId = "order-001",
                ProductName = "Bookmark Set",
                Quantity = 1,
                UnitPrice = 2500
            },
            new()
            {
                OrderId = "order-002",
                ProductName = "Domain-Driven Design",
                Quantity = 1,
                UnitPrice = 12000
            }
        };

        db.Users.AddRange(users);
        db.Orders.AddRange(orders);
        db.OrderItems.AddRange(orderItems);
        db.SaveChanges();
    }
}
