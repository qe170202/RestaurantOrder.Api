using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RestaurantOrder.Api.Application.Services;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Infrastructure.Persistence;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantOrder.Api.Controllers.Customer;

[ApiController]
[Route("table-sessions")]
public class TableSessionsController(AppDbContext db, Clock clock, QrSignatureService sig, IConfiguration config) : ControllerBase
{
    public record CreateTableSessionRequest(
        string StoreCode,
        string TableCode,
        long Exp,
        string Sig,
        string CustomerName,
        string? DeviceFingerprint,
        string? WifiToken);

    [HttpPost]
    public async Task<IActionResult> Create(CreateTableSessionRequest req)
    {
        if (req.Exp < clock.UtcNowUnixSeconds()) return Unauthorized("QR_EXPIRED");

        var store = await db.Stores.FirstOrDefaultAsync(s => s.Id.ToString() == req.StoreCode || s.Name == req.StoreCode);
        if (store is null) return NotFound("STORE_NOT_FOUND");

        var table = await db.Tables.FirstOrDefaultAsync(t => t.StoreId == store.Id && t.Code == req.TableCode);
        if (table is null) return NotFound("TABLE_NOT_FOUND");

        if (!sig.Verify(store.Id, req.StoreCode, req.TableCode, table.Id, req.Exp, req.Sig))
            return Unauthorized("QR_INVALID_SIGNATURE");

        // Optional: require WiFi token
        var requireWifi = config.GetValue<bool>("WiFi:RequireWifiToken");
        long? wifiTokenId = null;
        if (requireWifi)
        {
            if (string.IsNullOrWhiteSpace(req.WifiToken)) return Unauthorized("WIFI_TOKEN_REQUIRED");

            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(req.WifiToken));
            var token = await db.WifiTokens.FirstOrDefaultAsync(x => x.StoreId == store.Id && x.ExpiresAt > DateTime.UtcNow && x.TokenHash == hash);
            if (token is null) return Unauthorized("WIFI_TOKEN_INVALID");
            wifiTokenId = token.Id;
        }

        var session = new TableSession
        {
            TableId = table.Id,
            WifiTokenId = wifiTokenId,
            CustomerName = req.CustomerName.Trim(),
            DeviceFingerprint = req.DeviceFingerprint,
            Status = "ACTIVE",
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(4)
        };

        db.TableSessions.Add(session);
        await db.SaveChangesAsync();

        return Created($"/table-sessions/{session.Id}", new { sessionId = session.Id, tableId = table.Id, storeId = store.Id, expiresAt = session.ExpiresAt });
    }
}
