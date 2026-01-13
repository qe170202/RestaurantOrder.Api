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
}
