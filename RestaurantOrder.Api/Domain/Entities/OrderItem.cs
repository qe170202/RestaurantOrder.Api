namespace RestaurantOrder.Api.Domain.Entities;

public class OrderItem
{
    public long Id { get; set; }

    public long OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public long MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal PriceAtTime { get; set; }
    public string? Note { get; set; }

    // chỉ set sau khi Manager confirm
    public string? KitchenStatus { get; set; } // WAITING/COOKING/DONE

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
