using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Application.Security;
namespace RestaurantOrder.Api.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<TableQr> TableQrs => Set<TableQr>();
    public DbSet<WifiToken> WifiTokens => Set<WifiToken>();
    public DbSet<TableSession> TableSessions => Set<TableSession>();
    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<KitchenTicket> KitchenTickets => Set<KitchenTicket>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);

        // ===============================
        // 1) Map table names (đồng bộ)
        // ===============================
        model.Entity<Store>().ToTable("Stores");
        model.Entity<Table>().ToTable("Tables");
        model.Entity<TableQr>().ToTable("TableQrs");
        model.Entity<WifiToken>().ToTable("WifiTokens");
        model.Entity<TableSession>().ToTable("TableSessions");
        model.Entity<MenuCategory>().ToTable("MenuCategories");
        model.Entity<MenuItem>().ToTable("MenuItems");
        model.Entity<Bill>().ToTable("Bills");
        model.Entity<Order>().ToTable("Orders");
        model.Entity<OrderItem>().ToTable("OrderItems");
        model.Entity<KitchenTicket>().ToTable("KitchenTickets");
        model.Entity<Payment>().ToTable("Payments");
        model.Entity<PrintJob>().ToTable("PrintJobs");
        model.Entity<Reservation>().ToTable("Reservations");

        model.Entity<User>().ToTable("Users");
        model.Entity<Role>().ToTable("Roles");
        model.Entity<Permission>().ToTable("Permissions");
        model.Entity<UserRole>().ToTable("UserRoles");
        model.Entity<RolePermission>().ToTable("RolePermissions");

        // ===============================
        // 2) Composite keys for join tables
        // ===============================
        model.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });
        model.Entity<RolePermission>().HasKey(x => new { x.RoleId, x.PermissionId });

        // ===============================
        // 3) Relationships (FK)
        // ===============================

        // Store -> Tables/MenuCategories/MenuItems/Bills/Reservations/WifiTokens/Users
        model.Entity<Table>()
            .HasOne(t => t.Store)
            .WithMany(s => s.Tables)
            .HasForeignKey(t => t.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<MenuCategory>()
            .HasOne(c => c.Store)
            .WithMany(s => s.MenuCategories)
            .HasForeignKey(c => c.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<MenuItem>()
            .HasOne(i => i.Store)
            .WithMany(s => s.MenuItems)
            .HasForeignKey(i => i.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<MenuItem>()
            .HasOne(i => i.Category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<Bill>()
            .HasOne(b => b.Store)
            .WithMany(s => s.Bills)
            .HasForeignKey(b => b.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<Reservation>()
            .HasOne(r => r.Store)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<WifiToken>()
            .HasOne(w => w.Store)
            .WithMany(s => s.WifiTokens)
            .HasForeignKey(w => w.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<User>()
            .HasOne(u => u.Store)
            .WithMany(s => s.Users)
            .HasForeignKey(u => u.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // User self reference (CreatedByUser)
        model.Entity<User>()
            .HasOne(u => u.CreatedByUser)
            .WithMany()
            .HasForeignKey(u => u.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Table -> Bills/Sessions/Qrs
        model.Entity<Bill>()
            .HasOne(b => b.Table)
            .WithMany(t => t.Bills)
            .HasForeignKey(b => b.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<TableSession>()
            .HasOne(s => s.Table)
            .WithMany(t => t.TableSessions)
            .HasForeignKey(s => s.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<TableSession>()
            .HasOne(s => s.WifiToken)
            .WithMany(w => w.TableSessions)
            .HasForeignKey(s => s.WifiTokenId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<TableQr>()
            .HasOne(q => q.Table)
            .WithMany(t => t.TableQrs)
            .HasForeignKey(q => q.TableId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bill -> Orders/Payments/PrintJobs
        model.Entity<Order>()
            .HasOne(o => o.Bill)
            .WithMany(b => b.Orders)
            .HasForeignKey(o => o.BillId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<Payment>()
            .HasOne(p => p.Bill)
            .WithMany(b => b.Payments)
            .HasForeignKey(p => p.BillId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<PrintJob>()
            .HasOne(p => p.Bill)
            .WithMany(b => b.PrintJobs)
            .HasForeignKey(p => p.BillId)
            .OnDelete(DeleteBehavior.Cascade);

        // Order -> OrderItems
        model.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(mi => mi.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> KitchenTicket (1-1)
        model.Entity<KitchenTicket>()
            .HasOne(k => k.Order)
            .WithOne(o => o.KitchenTicket)
            .HasForeignKey<KitchenTicket>(k => k.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bill opened by user
        model.Entity<Bill>()
            .HasOne(b => b.OpenedByUser)
            .WithMany(u => u.OpenedBills)
            .HasForeignKey(b => b.OpenedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order created by staff user
        model.Entity<Order>()
            .HasOne(o => o.CreatedByUser)
            .WithMany(u => u.CreatedOrders)
            .HasForeignKey(o => o.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order created by customer session (QR)
        model.Entity<Order>()
            .HasOne(o => o.TableSession)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        // MenuItem created/updated by user
        model.Entity<MenuItem>()
            .HasOne(i => i.CreatedByUser)
            .WithMany(u => u.CreatedMenuItems)
            .HasForeignKey(i => i.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<MenuItem>()
            .HasOne(i => i.UpdatedByUser)
            .WithMany(u => u.UpdatedMenuItems)
            .HasForeignKey(i => i.UpdatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // RBAC: UserRole
        model.Entity<UserRole>()
            .HasOne(x => x.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<UserRole>()
            .HasOne(x => x.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        // RBAC: RolePermission
        model.Entity<RolePermission>()
            .HasOne(x => x.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        model.Entity<RolePermission>()
            .HasOne(x => x.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===============================
        // 4) Indexes / Constraints
        // ===============================

        // unique store+table code
        model.Entity<Table>()
            .HasIndex(x => new { x.StoreId, x.Code })
            .IsUnique();

        // 1 OPEN bill per table
        model.Entity<Bill>()
            .HasIndex(x => x.TableId)
            .IsUnique()
            .HasFilter($"[Status] = '{BillStatus.OPEN}'");

        // 1 active QR per table
        model.Entity<TableQr>()
            .HasIndex(x => x.TableId)
            .IsUnique()
            .HasFilter("[IsActive] = 1");

        // unique username
        model.Entity<User>()
            .HasIndex(x => x.Username)
            .IsUnique();

        // unique role/permission code (khuyến nghị)
        model.Entity<Role>()
            .HasIndex(x => x.Code)
            .IsUnique();

        model.Entity<Permission>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // ===============================
        // 5) Precision for money
        // ===============================
        model.Entity<MenuItem>().Property(x => x.Price).HasPrecision(18, 2);
        model.Entity<Bill>().Property(x => x.Subtotal).HasPrecision(18, 2);
        model.Entity<Bill>().Property(x => x.Discount).HasPrecision(18, 2);
        model.Entity<Bill>().Property(x => x.TotalAmount).HasPrecision(18, 2);
        model.Entity<OrderItem>().Property(x => x.PriceAtTime).HasPrecision(18, 2);
        model.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);

        // ===============================
        // 6) Length constraints
        // ===============================
        model.Entity<User>().Property(x => x.Username).HasMaxLength(100);
        model.Entity<Table>().Property(x => x.Code).HasMaxLength(30);
        model.Entity<Table>().Property(x => x.Name).HasMaxLength(100);
        model.Entity<MenuItem>().Property(x => x.Name).HasMaxLength(200);

        // ===============================
        // 7) Seed data trực tiếp (HasData)
        //    -> chạy khi tạo migration/update DB
        // ===============================

        // Roles
        model.Entity<Role>().HasData(
            new Role { Id = 1, Code = "ADMIN", Name = "Admin" },
            new Role { Id = 2, Code = "MANAGER", Name = "Manager/Cashier" },
            new Role { Id = 3, Code = "ORDER_STAFF", Name = "Order Staff" },
            new Role { Id = 4, Code = "KITCHEN", Name = "Kitchen/Bar" }
        );

        // Permissions (tối thiểu)
        model.Entity<Permission>().HasData(
            new Permission { Id = 1, Code = "menu.create", Description = "Create menu item" },
            new Permission { Id = 2, Code = "menu.update", Description = "Update menu item" },
            new Permission { Id = 3, Code = "user.create", Description = "Create staff user" },
            new Permission { Id = 4, Code = "user.assign_role", Description = "Assign role" },
            new Permission { Id = 5, Code = "order.confirm", Description = "Confirm customer orders" },
            new Permission { Id = 6, Code = "kitchen.update", Description = "Update kitchen item status" }
        );

        // RolePermissions (gợi ý tối thiểu)
        model.Entity<RolePermission>().HasData(
            // ADMIN: tất cả
            new RolePermission { RoleId = 1, PermissionId = 1 },
            new RolePermission { RoleId = 1, PermissionId = 2 },
            new RolePermission { RoleId = 1, PermissionId = 3 },
            new RolePermission { RoleId = 1, PermissionId = 4 },
            new RolePermission { RoleId = 1, PermissionId = 5 },
            new RolePermission { RoleId = 1, PermissionId = 6 },

            // MANAGER
            new RolePermission { RoleId = 2, PermissionId = 1 },
            new RolePermission { RoleId = 2, PermissionId = 2 },
            new RolePermission { RoleId = 2, PermissionId = 5 },

            // KITCHEN
            new RolePermission { RoleId = 4, PermissionId = 6 }
        );

        // Store mẫu (tuỳ chọn)
        model.Entity<Store>().HasData(
            new Store
            {
                Id = 1,
                Name = "Store 1",
                Address = "N/A",
                Status = "ACTIVE",
                CreatedAt = new DateTime(2026, 01, 01, 0, 0, 0, DateTimeKind.Utc)
            }
        );

      

        // Seed admin user
        var adminUser = new User
        {
            Id = 1,
            StoreId = null,
            Name = "Default Admin",
            Username = "admin",
            PasswordHash = new PasswordHasher().Hash("Admin@123"), // Replace with your PasswordHasher logic
            Status = "ACTIVE",
            CreatedByUserId = null // System-created
        };
        model.Entity<User>().HasData(adminUser);

        // Assign ADMIN role to admin user
        model.Entity<UserRole>().HasData(new UserRole
        {
            UserId = adminUser.Id,
            RoleId = 1
        });
    }
}
