using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Application.Security;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Staff;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, PasswordHasher hasher, JwtTokenService jwt) : ControllerBase
{
    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user is null) return Unauthorized("INVALID_CREDENTIALS");
        if (user.Status != "ACTIVE") return Unauthorized("USER_BLOCKED");

        if (!hasher.Verify(req.Password, user.PasswordHash)) return Unauthorized("INVALID_CREDENTIALS");

        var roleCodes = await (from ur in db.UserRoles
                               join r in db.Roles on ur.RoleId equals r.Id
                               where ur.UserId == user.Id
                               select r.Code).ToListAsync();

        var token = jwt.CreateToken(user, roleCodes);
        return Ok(new { token, roles = roleCodes });
    }
}
