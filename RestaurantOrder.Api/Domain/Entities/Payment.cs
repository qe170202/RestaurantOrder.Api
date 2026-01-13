namespace RestaurantOrder.Api.Domain.Entities;

public class Payment
{
    public long Id { get; set; }

    public long BillId { get; set; }
    public Bill Bill { get; set; } = null!;

    public string Method { get; set; } = "CASH"; // CASH/QR/CARD
    public decimal Amount { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING/SUCCESS/FAILED
    public string? TransactionRef { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
