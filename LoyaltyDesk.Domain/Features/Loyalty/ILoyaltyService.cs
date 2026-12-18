using LoyaltyDesk.Domain.Models;

namespace LoyaltyDesk.Domain.Features.Loyalty;

public interface ILoyaltyService
{
    Task<LoyaltyAwardPointsResponseModel> AwardPurchasePointsAsync(
        LoyaltyAwardPointsRequestModel request,
        CancellationToken ct = default);

    Task<LoyaltyBalanceResponseModel> GetBalanceAsync(
        LoyaltyBalanceRequestModel request,
        CancellationToken ct = default);

    Task<LoyaltyRewardListResponseModel> GetActiveRewardsAsync(
        CancellationToken ct = default);

    Task<LoyaltyClaimRewardResponseModel> ClaimRewardAsync(
        LoyaltyClaimRewardRequestModel request,
        CancellationToken ct = default);
}
