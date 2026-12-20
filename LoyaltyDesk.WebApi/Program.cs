using LoyaltyDesk.Domain.Features;
using LoyaltyDesk.Domain.Features.Loyalty;
using LoyaltyDesk.Domain.Models;
using LoyaltyDesk.Database.Data;
using Microsoft.EntityFrameworkCore;
using LoyaltyDesk.Database.Entities;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("LoyaltyDeskDb"));

builder.Services.AddControllers()
    .AddApplicationPart(typeof(LoyaltyController).Assembly);

builder.AddDomain();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

app.MapControllers();

app.MapGet("/api/test/users", async (AppDbContext db) =>
    Results.Ok(await db.Users.Include(u => u.Orders).ThenInclude(o => o.Items).ToListAsync()));

app.MapGet("/api/test/orders", async (AppDbContext db) =>
    Results.Ok(await db.Orders.Include(o => o.Items).ToListAsync()));

app.MapPost("/api/test/orders", async (
    CreateTestOrderRequest request,
    AppDbContext db,
    ILoyaltyService loyalty,
    CancellationToken ct) =>
{
    var user = await db.Users.FindAsync([request.UserId], ct);
    if (user is null)
        return Results.NotFound($"User '{request.UserId}' not found.");

    var order = new Order
    {
        Id = $"order-{Guid.NewGuid():N}"[..14],
        UserId = user.Id,
        TotalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice),
        Status = "Completed",
        Items = request.Items.Select(i => new OrderItem
        {
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList()
    };

    db.Orders.Add(order);
    await db.SaveChangesAsync(ct);

    var award = await loyalty.AwardPurchasePointsAsync(new LoyaltyAwardPointsRequestModel
    {
        ExternalUserId = user.Id,
        ReferenceId = order.Id,
        CustomerAmount = order.TotalAmount,
        FullName = user.FullName,
        Mobile = user.Mobile
    }, ct);

    return Results.Ok(new { order, award });
});

app.MapGet("/test-loyalty", async (ILoyaltyService loyalty) =>
{
    var award = await loyalty.AwardPurchasePointsAsync(new LoyaltyAwardPointsRequestModel
    {
        ExternalUserId = "customer-124",
        ReferenceId = "test-order-005",
        CustomerAmount = 7500,
        FullName = "Jon",
        Mobile = "09912345679"
    });

    var balance = await loyalty.GetBalanceAsync(
        new LoyaltyBalanceRequestModel { ExternalUserId = "customer-124" });
    var rewards = await loyalty.GetActiveRewardsAsync();

    return Results.Ok(new { award, balance, rewards });
});

app.Run();

record CreateTestOrderRequest(string UserId, List<CreateTestOrderItemRequest> Items);
record CreateTestOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);
