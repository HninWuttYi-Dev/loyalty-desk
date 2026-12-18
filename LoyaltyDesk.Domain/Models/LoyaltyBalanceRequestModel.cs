namespace LoyaltyDesk.Domain.Models;

public class LoyaltyBalanceRequestModel
{
    public string ExternalUserId { get; set; } = string.Empty;
}
public class LoyaltyBalanceResponseModel
{
    public bool isSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? AccountId { get; set; }
    public string? ExternalUserId { get; set; }
    public string? FullName { get; set; }
    public int CurrentBalance { get; set; }
    public int LifetimePoints { get; set; }
    public bool IsSkipped { get; set; }

}