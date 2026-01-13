namespace RestaurantOrder.Api.Domain.Entities;

public class Reservation
{
    public long Id { get; set; }

    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime ReservedAt { get; set; }
    public int PartySize { get; set; }
    public string? Note { get; set; }

    public string Status { get; set; } = "REQUESTED";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
