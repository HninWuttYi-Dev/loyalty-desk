using System.Text;
using LoyaltyDesk.Domain.Models;
using Newtonsoft.Json;

namespace LoyaltyDesk.Domain.Clients;

public class LoyaltyApiClient
{
    private readonly HttpClient _httpClient;

    public LoyaltyApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoyaltyAwardPointsResponseModel> AwardPointsAsync(LoyaltyAwardPointsRequestModel requestModel)
    {
        string json = JsonConvert.SerializeObject(requestModel);
        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("events/process", stringContent);
        var jsonResponse = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Loyalty API failed ({(int)response.StatusCode}): {jsonResponse}",
                null,
                response.StatusCode);
        }

        var result = JsonConvert.DeserializeObject<LoyaltyAwardPointsResponseModel>(jsonResponse)
                     ?? new LoyaltyAwardPointsResponseModel();
        result.isSuccess = true;
        result.Message = "Points awarded successfully";
        return result;
    }

    public async Task<LoyaltyBalanceResponseModel> GetBalanceAsync(LoyaltyBalanceRequestModel requestModel)
    {
        var response = await _httpClient.GetAsync($"accounts/lookup/{Uri.EscapeDataString(requestModel.ExternalUserId)}");
        string content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Loyalty API failed ({(int)response.StatusCode}): {content}",
                null,
                response.StatusCode);
        }

        var result = JsonConvert.DeserializeObject<LoyaltyBalanceResponseModel>(content)
                     ?? new LoyaltyBalanceResponseModel();
        result.isSuccess = true;
        result.Message = "Balance fetched successfully";
        return result;
    }

    public async Task<LoyaltyClaimRewardResponseModel> ClaimRewardAsync(LoyaltyClaimRewardRequestModel requestModel)
    {
        string json = JsonConvert.SerializeObject(requestModel);
        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("redemption/claim", stringContent);
        var jsonResponse = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Loyalty API failed ({(int)response.StatusCode}): {jsonResponse}",
                null,
                response.StatusCode);
        }

        var result = JsonConvert.DeserializeObject<LoyaltyClaimRewardResponseModel>(jsonResponse)
                     ?? new LoyaltyClaimRewardResponseModel();
        result.isSuccess = true;
        result.Message = "Reward claimed successfully";
        return result;
    }

    public async Task<LoyaltyRewardListResponseModel> GetRewardListAsync(LoyaltyRewardListRequestModel requestModel)
    {
        var response = await _httpClient.GetAsync("rewards/active");
        string content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Loyalty API failed ({(int)response.StatusCode}): {content}",
                null,
                response.StatusCode);
        }

        var rewards = JsonConvert.DeserializeObject<List<LoyaltyRewardItem>>(content) ?? new();
        return new LoyaltyRewardListResponseModel
        {
            isSuccess = true,
            Message = "Active rewards fetched successfully",
            Rewards = rewards
        };
    }
}