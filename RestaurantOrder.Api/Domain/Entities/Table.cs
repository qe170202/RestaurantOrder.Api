namespace RestaurantOrder.Api.Domain.Entities;

public class Table
{
    public long Id { get; set; }

    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public string Code { get; set; } = "";   // B6
    public string Name { get; set; } = "";   // Bàn 6
    public string Status { get; set; } = "FREE";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Bill> Bills { get; set; } = new List<Bill>();
    public ICollection<TableSession> TableSessions { get; set; } = new List<TableSession>();
    public ICollection<TableQr> TableQrs { get; set; } = new List<TableQr>();
}
