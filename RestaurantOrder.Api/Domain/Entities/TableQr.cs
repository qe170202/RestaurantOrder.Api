namespace RestaurantOrder.Api.Domain.Entities;

public class TableQr
{
    public long Id { get; set; }

    public long TableId { get; set; }
    public Table Table { get; set; } = null!;

    public int QrVersion { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
