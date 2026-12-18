using LoyaltyDesk.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyDesk.Domain.Features.Loyalty;

[ApiController]
[Route("api/[controller]")]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _loyaltyService;

    public LoyaltyController(ILoyaltyService loyaltyService)
    {
        _loyaltyService = loyaltyService;
    }

    [HttpPost("award")]
    public async Task<IActionResult> AwardPoints(
        [FromBody] LoyaltyAwardPointsRequestModel request,
        CancellationToken ct)
    {
        var result = await _loyaltyService.AwardPurchasePointsAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("balance/{customerId}")]
    public async Task<IActionResult> GetBalance(string customerId, CancellationToken ct)
    {
        var result = await _loyaltyService.GetBalanceAsync(
            new LoyaltyBalanceRequestModel { ExternalUserId = customerId }, ct);
        return Ok(result);
    }

    [HttpGet("rewards")]
    public async Task<IActionResult> GetActiveRewards(CancellationToken ct)
    {
        var result = await _loyaltyService.GetActiveRewardsAsync(ct);
        return Ok(result);
    }

    [HttpPost("claim")]
    public async Task<IActionResult> ClaimReward(
        [FromBody] LoyaltyClaimRewardRequestModel request,
        CancellationToken ct)
    {
        var result = await _loyaltyService.ClaimRewardAsync(request, ct);
        return Ok(result);
    }
}
