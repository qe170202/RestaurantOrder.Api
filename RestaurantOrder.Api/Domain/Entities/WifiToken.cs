namespace RestaurantOrder.Api.Domain.Entities;

public class WifiToken
{
    public long Id { get; set; }

    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public byte[] TokenHash { get; set; } = Array.Empty<byte>(); // SHA256(token)
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }

    public ICollection<TableSession> TableSessions { get; set; } = new List<TableSession>();
}
