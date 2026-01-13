namespace RestaurantOrder.Api.Domain.Entities;

public class PrintJob
{
    public long Id { get; set; }

    public long BillId { get; set; }
    public Bill Bill { get; set; } = null!;

    public string Type { get; set; } = "RECEIPT"; // RECEIPT/KOT
    public string Target { get; set; } = "POS_PRINTER";
    public string Status { get; set; } = "QUEUED";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
