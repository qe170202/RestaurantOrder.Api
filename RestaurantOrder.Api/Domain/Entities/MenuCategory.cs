namespace RestaurantOrder.Api.Domain.Entities;

public class MenuCategory
{
    public long Id { get; set; }

    public long StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public string Name { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
