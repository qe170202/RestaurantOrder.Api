namespace RestaurantOrder.Api.Domain.Entities;

public class Store
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Address { get; set; }
    public string Status { get; set; } = "ACTIVE";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Table> Tables { get; set; } = new List<Table>();
    public ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    public ICollection<Bill> Bills { get; set; } = new List<Bill>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<WifiToken> WifiTokens { get; set; } = new List<WifiToken>();
    public ICollection<User> Users { get; set; } = new List<User>();
}
