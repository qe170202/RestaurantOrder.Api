using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Application.Security;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("admin/users")]
public class UsersController(AppDbContext db, PasswordHasher hasher) : ControllerBase
{
    public record CreateUserRequest(long? StoreId, string Name, string Username, string Password, List<string> Roles);
    public record UpdateUserRequest(string Name, string? Password, string Status, List<string> Roles);

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest req)
    {
        if (await db.Users.AnyAsync(u => u.Username == req.Username))
            return BadRequest("USERNAME_EXISTS");

        var user = new User
        {
            StoreId = req.StoreId,
            Name = req.Name.Trim(),
            Username = req.Username.Trim(),
            PasswordHash = hasher.Hash(req.Password),
            Status = "ACTIVE",
            CreatedByUserId = User.GetUserId()
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var roles = await db.Roles.Where(r => req.Roles.Contains(r.Code)).ToListAsync();
        foreach (var r in roles)
            db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = r.Id });

        await db.SaveChangesAsync();
        return Created($"/admin/users/{user.Id}", new { userId = user.Id, user.Username });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await db.Users
            .Include(u => u.Store) // Bao gồm thông tin Store nếu có
            .Include(u => u.UserRoles) // Bao gồm thông tin các vai trò
                .ThenInclude(ur => ur.Role) // Bao gồm chi tiết Role
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Username,
                u.Status,
                Store = u.Store != null ? new { u.Store.Id, u.Store.Address } : null,
                Roles = u.UserRoles.Select(ur => new { ur.Role.Id, ur.Role.Code }).ToList(),
                CreatedByUserId = u.CreatedByUserId
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateUserRequest req)
    {
        var user = await db.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
            return NotFound("USER_NOT_FOUND");

        // Cập nhật thông tin cơ bản
        user.Name = req.Name.Trim();
        user.Status = req.Status;

        // Nếu cần cập nhật mật khẩu
        if (!string.IsNullOrWhiteSpace(req.Password))
        {
            user.PasswordHash = hasher.Hash(req.Password);
        }

        // Cập nhật danh sách vai trò
        var existingRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var newRoles = await db.Roles.Where(r => req.Roles.Contains(r.Code)).ToListAsync();
        var newRoleIds = newRoles.Select(r => r.Id).ToList();

        // Xóa các vai trò không còn trong danh sách mới
        var rolesToRemove = user.UserRoles.Where(ur => !newRoleIds.Contains(ur.RoleId)).ToList();
        db.UserRoles.RemoveRange(rolesToRemove);

        // Thêm các vai trò mới
        var rolesToAdd = newRoles.Where(r => !existingRoleIds.Contains(r.Id))
            .Select(r => new UserRole { UserId = user.Id, RoleId = r.Id })
            .ToList();
        db.UserRoles.AddRange(rolesToAdd);

        await db.SaveChangesAsync();
        return Ok(new { user.Id, user.Username });
    }
}
