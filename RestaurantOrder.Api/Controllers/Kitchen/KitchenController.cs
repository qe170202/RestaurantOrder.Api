using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Kitchen;

[ApiController]
[Authorize(Roles = "KITCHEN,MANAGER,ADMIN")]
[Route("kitchen")]
public class KitchenController(AppDbContext db) : ControllerBase
{
    [HttpGet("queue")]
    public async Task<IActionResult> Queue([FromQuery] long storeId)
    {
        var items = await (from oi in db.OrderItems
                           join o in db.Orders on oi.OrderId equals o.Id
                           join b in db.Bills on o.BillId equals b.Id
                           join mi in db.MenuItems on oi.MenuItemId equals mi.Id
                           where b.StoreId == storeId
                                 && o.Status == OrderStatus.CONFIRMED
                                 && oi.KitchenStatus != null
                           orderby oi.CreatedAt
                           select new
                           {
                               orderId = o.Id,
                               orderItemId = oi.Id,
                               itemName = mi.Name,
                               qty = oi.Quantity,
                               note = oi.Note,
                               kitchenStatus = oi.KitchenStatus,
                               createdAt = oi.CreatedAt
                           }).ToListAsync();

        return Ok(items);
    }

    public record UpdateKitchenStatusRequest(string Status);

    [HttpPatch("order-items/{orderItemId:long}/status")]
    public async Task<IActionResult> UpdateItemStatus(long orderItemId, UpdateKitchenStatusRequest req)
    {
        if (req.Status is not (KitchenStatus.WAITING or KitchenStatus.COOKING or KitchenStatus.DONE))
            return BadRequest("INVALID_KITCHEN_STATUS");

        var item = await db.OrderItems.FirstOrDefaultAsync(x => x.Id == orderItemId);
        if (item is null) return NotFound("ORDER_ITEM_NOT_FOUND");
        if (item.KitchenStatus is null) return BadRequest("ITEM_NOT_IN_KITCHEN");

        // transition rules
        if (item.KitchenStatus == KitchenStatus.WAITING && req.Status == KitchenStatus.DONE) return BadRequest("INVALID_TRANSITION");
        if (item.KitchenStatus == KitchenStatus.DONE && req.Status != KitchenStatus.DONE) return BadRequest("INVALID_TRANSITION");

        item.KitchenStatus = req.Status;
        item.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        // TODO: realtime order_item.status_changed
        return Ok(new { orderItemId, kitchenStatus = item.KitchenStatus });
    }
}
