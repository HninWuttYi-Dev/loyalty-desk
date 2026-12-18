using LoyaltyDesk.Domain.Features;
using LoyaltyDesk.Domain.Features.Loyalty;
using LoyaltyDesk.Domain.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddApplicationPart(typeof(LoyaltyController).Assembly);

builder.AddDomain();

var app = builder.Build();

app.MapControllers();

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
