namespace RestaurantOrder.Api.Domain.Entities;

public class Permission
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
