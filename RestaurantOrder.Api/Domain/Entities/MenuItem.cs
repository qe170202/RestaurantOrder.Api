namespace RestaurantOrder.Api.Domain.Entities;

public class MenuItem
{
    public long Id { get; set; }
    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;
    public long CategoryId { get; set; }
    public MenuCategory Category { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? ImageUrl { get; set; }
    public long? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    public long? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
