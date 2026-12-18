using LoyaltyDesk.Domain.Clients;
using LoyaltyDesk.Domain.Features.Loyalty;
using LoyaltyDesk.Domain.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LoyaltyDesk.Domain.Features;

public static class FeaturesManager
{
    public static void AddDomain(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<LoyaltyDeskOptions>(
            builder.Configuration.GetSection("LoyaltyDesk"));

        var isEnabled = builder.Configuration.GetValue<bool>("LoyaltyDesk:IsEnabled");

        if (isEnabled)
        {
            builder.Services.AddHttpClient<LoyaltyApiClient>()
                .ConfigureHttpClient((sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<LoyaltyDeskOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.DefaultRequestHeaders.Add("x-system-id", options.SystemId);
                    client.DefaultRequestHeaders.Add("x-api-key", options.ApiKey);
                    client.Timeout = TimeSpan.FromSeconds(5);
                });

            builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();
        }
        else
        {
            builder.Services.AddScoped<ILoyaltyService, DisabledLoyaltyService>();
        }
    }
}
