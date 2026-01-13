using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Public;

[ApiController]
[Route("public")]
public class PublicController(AppDbContext db) : ControllerBase
{
    [HttpGet("store-info")]
    public async Task<IActionResult> StoreInfo([FromQuery] long storeId)
    {
        var store = await db.Stores.AsNoTracking().FirstOrDefaultAsync(x => x.Id == storeId);
        return store is null ? NotFound("STORE_NOT_FOUND") : Ok(store);
    }

    // Menu read-only
    [HttpGet("menu")]
    public async Task<IActionResult> Menu([FromQuery] long storeId)
    {
        var categories = await db.MenuCategories.AsNoTracking()
            .Where(x => x.StoreId == storeId && x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();

        var items = await db.MenuItems.AsNoTracking()
            .Where(x => x.StoreId == storeId && x.IsAvailable)
            .ToListAsync();

        return Ok(new { categories, items });
    }
}
