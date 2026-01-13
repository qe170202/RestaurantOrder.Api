namespace RestaurantOrder.Api.Domain.Entities;

public class TableSession
{
    public long Id { get; set; }

    public long TableId { get; set; }
    public Table Table { get; set; } = null!;

    public long? WifiTokenId { get; set; }
    public WifiToken? WifiToken { get; set; }

    public string CustomerName { get; set; } = "";
    public string? DeviceFingerprint { get; set; }
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
