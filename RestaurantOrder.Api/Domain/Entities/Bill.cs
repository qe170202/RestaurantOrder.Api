namespace RestaurantOrder.Api.Domain.Entities;

public class Bill
{
    public long Id { get; set; }
    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;
    public long TableId { get; set; }
    public Table Table { get; set; } = null!;
    public long? OpenedByUserId { get; set; }
    public User? OpenedByUser { get; set; }
    public string Status { get; set; } = "OPEN";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<PrintJob> PrintJobs { get; set; } = new List<PrintJob>();
}
