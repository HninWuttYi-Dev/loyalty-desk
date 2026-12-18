using LoyaltyDesk.Domain.Models;

namespace LoyaltyDesk.Domain.Features.Loyalty;

public class DisabledLoyaltyService : ILoyaltyService
{
    public Task<LoyaltyAwardPointsResponseModel> AwardPurchasePointsAsync(
        LoyaltyAwardPointsRequestModel request,
        CancellationToken ct = default) =>
        Task.FromResult(new LoyaltyAwardPointsResponseModel
        {
            isSuccess = true,
            isSkipped = true,
            Message = "Loyalty service is disabled. Skipped."
        });

    public Task<LoyaltyBalanceResponseModel> GetBalanceAsync(
        LoyaltyBalanceRequestModel request,
        CancellationToken ct = default) =>
        Task.FromResult(new LoyaltyBalanceResponseModel
        {
            isSuccess = true,
            IsSkipped = true,
            Message = "Loyalty service is disabled. Skipped."
        });

    public Task<LoyaltyRewardListResponseModel> GetActiveRewardsAsync(
        CancellationToken ct = default) =>
        Task.FromResult(new LoyaltyRewardListResponseModel
        {
            isSuccess = true,
            IsSkipped = true,
            Message = "Loyalty service is disabled. Skipped."
        });

    public Task<LoyaltyClaimRewardResponseModel> ClaimRewardAsync(
        LoyaltyClaimRewardRequestModel request,
        CancellationToken ct = default) =>
        Task.FromResult(new LoyaltyClaimRewardResponseModel
        {
            isSuccess = true,
            IsSkipped = true,
            Message = "Loyalty service is disabled. Skipped."
        });
}
