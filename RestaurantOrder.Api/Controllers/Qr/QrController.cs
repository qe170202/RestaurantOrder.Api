using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Application.Services;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Qr;

[ApiController]
[Route("qr")]
public class QrController(AppDbContext db, Clock clock, QrSignatureService sig) : ControllerBase
{
    [HttpGet("verify")]
    public async Task<IActionResult> Verify(
        [FromQuery] string storeCode,
        [FromQuery] string tableCode,
        [FromQuery] long exp,
        [FromQuery] string sigHex)
    {
        if (exp < clock.UtcNowUnixSeconds()) return Unauthorized("QR_EXPIRED");

        // storeCode có thể là storeId string hoặc name (tuỳ bạn)
        var store = await db.Stores.FirstOrDefaultAsync(s => s.Id.ToString() == storeCode || s.Name == storeCode);
        if (store is null) return NotFound("STORE_NOT_FOUND");

        var table = await db.Tables.FirstOrDefaultAsync(t => t.StoreId == store.Id && t.Code == tableCode);
        if (table is null) return NotFound("TABLE_NOT_FOUND");

        if (!sig.Verify(store.Id, storeCode, tableCode, table.Id, exp, sigHex))
            return Unauthorized("QR_INVALID_SIGNATURE");

        return Ok(new { storeId = store.Id, tableId = table.Id });
    }
}
