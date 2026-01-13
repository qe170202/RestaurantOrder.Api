namespace RestaurantOrder.Api.Domain.Entities;

public class User
{
    public long Id { get; set; }

    public long? StoreId { get; set; }
    public Store? Store { get; set; }

    public string Name { get; set; } = "";
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Status { get; set; } = "ACTIVE";

    // Self reference: ai tạo user này
    public long? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // RBAC
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    // Navigation theo nghiệp vụ (đúng với AppDbContext)
    public ICollection<Bill> OpenedBills { get; set; } = new List<Bill>();          // Bill.OpenedByUserId
    public ICollection<Order> CreatedOrders { get; set; } = new List<Order>();      // Order.CreatedByUserId

    public ICollection<MenuItem> CreatedMenuItems { get; set; } = new List<MenuItem>(); // MenuItem.CreatedByUserId
    public ICollection<MenuItem> UpdatedMenuItems { get; set; } = new List<MenuItem>(); // MenuItem.UpdatedByUserId
}
