using System.Security.Claims;

namespace RestaurantOrder.Api.Application.Security;

public static class ClaimsExtensions
{
    public static long GetUserId(this ClaimsPrincipal user)
        => long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? user.FindFirstValue("sub")
                      ?? throw new InvalidOperationException("Missing user id claim"));

    public static long? GetStoreId(this ClaimsPrincipal user)
    {
        var v = user.FindFirstValue("storeId");
        return string.IsNullOrWhiteSpace(v) ? null : long.Parse(v);
    }

    public static bool IsInAnyRole(this ClaimsPrincipal user, params string[] roles)
        => roles.Any(user.IsInRole);
}
