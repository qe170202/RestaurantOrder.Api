using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Staff;

[ApiController]
[Authorize]
[Route("staff/tables")]
public class TablesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] long storeId)
    {
        var tables = await db.Tables.AsNoTracking().Where(t => t.StoreId == storeId).OrderBy(t => t.Code).ToListAsync();
        return Ok(tables);
    }

    public record UpdateTableStatusRequest(string Status);

    [HttpPatch("{tableId:long}/status")]
    public async Task<IActionResult> UpdateStatus(long tableId, UpdateTableStatusRequest req)
    {
        if (req.Status is not (TableStatus.FREE or TableStatus.OCCUPIED or TableStatus.NEED_CLEANING))
            return BadRequest("INVALID_TABLE_STATUS");

        var table = await db.Tables.FirstOrDefaultAsync(t => t.Id == tableId);
        if (table is null) return NotFound("TABLE_NOT_FOUND");

        table.Status = req.Status;
        await db.SaveChangesAsync();
        return Ok(new { tableId, status = table.Status });
    }
}
