using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Domain.Entities;

namespace RestaurantOrder.Api.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task EnsureSeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Code = "ADMIN", Name = "Admin" },
                new Role { Code = "MANAGER", Name = "Manager/Cashier" },
                new Role { Code = "ORDER_STAFF", Name = "Order Staff" },
                new Role { Code = "KITCHEN", Name = "Kitchen/Bar" }
            );
        }

        if (!await db.Permissions.AnyAsync())
        {
            db.Permissions.AddRange(
                new Permission { Code = "menu.create", Description = "Create menu item" },
                new Permission { Code = "menu.update", Description = "Update menu item" },
                new Permission { Code = "user.create", Description = "Create staff user" },
                new Permission { Code = "user.assign_role", Description = "Assign role" }
            );
        }

        if (!await db.Stores.AnyAsync())
        {
            db.Stores.Add(new Store { Name = "Store 1", Address = "N/A", Status = "ACTIVE" });
        }

        await db.SaveChangesAsync();
    }
}
