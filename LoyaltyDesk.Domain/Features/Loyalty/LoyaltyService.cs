using LoyaltyDesk.Domain.Clients;
using LoyaltyDesk.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LoyaltyDesk.Domain.Features.Loyalty;

public class LoyaltyService : ILoyaltyService
{
    private readonly LoyaltyApiClient _loyaltyApiClient;
    private readonly IOptionsMonitor<LoyaltyDeskOptions> _options;
    private readonly ILogger<LoyaltyService> _logger;

    public LoyaltyService(
        LoyaltyApiClient loyaltyApiClient,
        IOptionsMonitor<LoyaltyDeskOptions> options,
        ILogger<LoyaltyService> logger)
    {
        _loyaltyApiClient = loyaltyApiClient;
        _options = options;
        _logger = logger;
    }

    public async Task<LoyaltyAwardPointsResponseModel> AwardPurchasePointsAsync(
        LoyaltyAwardPointsRequestModel request,
        CancellationToken ct = default)
    {
        var config = _options.CurrentValue;
        if (!config.IsEnabled)
        {
            _logger.LogInformation("Loyalty service disabled. Skipping points for Order {OrderId}.", request.ReferenceId);
            return new LoyaltyAwardPointsResponseModel
            {
                isSuccess = true,
                isSkipped = true,
                Message = "Loyalty service is disabled. Skipped."
            };
        }

        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
        {
            return new LoyaltyAwardPointsResponseModel
            {
                isSuccess = true,
                isSkipped = true,
                Message = "Guest checkout — no ExternalUserId."
            };
        }

        try
        {
            if (string.IsNullOrWhiteSpace(request.EventKey))
                request.EventKey = config.DefaultPurchaseEventKey;

            return await _loyaltyApiClient.AwardPointsAsync(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to award loyalty points for Order {OrderId}, Customer {CustomerId}", request.ReferenceId, request.ExternalUserId);
            return new LoyaltyAwardPointsResponseModel
            {
                isSuccess = false,
                Message = ex.Message
            };
        }
    }

    public async Task<LoyaltyBalanceResponseModel> GetBalanceAsync(
        LoyaltyBalanceRequestModel request,
        CancellationToken ct = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            return new LoyaltyBalanceResponseModel
            {
                isSuccess = true,
                IsSkipped = true,
                Message = "Loyalty service is disabled. Skipped."
            };
        }

        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
        {
            return new LoyaltyBalanceResponseModel
            {
                isSuccess = false,
                Message = "ExternalUserId is required."
            };
        }

        try
        {
            return await _loyaltyApiClient.GetBalanceAsync(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch loyalty balance for {CustomerId}", request.ExternalUserId);
            return new LoyaltyBalanceResponseModel
            {
                isSuccess = false,
                Message = ex.Message
            };
        }
    }

    public async Task<LoyaltyRewardListResponseModel> GetActiveRewardsAsync(CancellationToken ct = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            return new LoyaltyRewardListResponseModel
            {
                isSuccess = true,
                IsSkipped = true,
                Message = "Loyalty service is disabled. Skipped."
            };
        }

        try
        {
            return await _loyaltyApiClient.GetRewardListAsync(new LoyaltyRewardListRequestModel());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch active rewards");
            return new LoyaltyRewardListResponseModel
            {
                isSuccess = false,
                Message = ex.Message
            };
        }
    }

    public async Task<LoyaltyClaimRewardResponseModel> ClaimRewardAsync(
        LoyaltyClaimRewardRequestModel request,
        CancellationToken ct = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            return new LoyaltyClaimRewardResponseModel
            {
                isSuccess = true,
                IsSkipped = true,
                Message = "Loyalty service is disabled. Skipped."
            };
        }

        try
        {
            return await _loyaltyApiClient.ClaimRewardAsync(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to claim reward {RewardId} for {CustomerId}", request.RewardId, request.ExternalUserId);
            return new LoyaltyClaimRewardResponseModel
            {
                isSuccess = false,
                Message = ex.Message
            };
        }
    }
}
