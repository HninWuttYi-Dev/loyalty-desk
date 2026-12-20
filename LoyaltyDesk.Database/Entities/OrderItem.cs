using System.Text.Json.Serialization;

namespace LoyaltyDesk.Database.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    [JsonIgnore]
    public Order? Order { get; set; }
}
