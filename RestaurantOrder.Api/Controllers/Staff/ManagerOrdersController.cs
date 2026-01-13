using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Application.Security;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Staff;

[ApiController]
[Authorize(Roles = "MANAGER,ADMIN")]
[Route("staff/orders")]
public class ManagerOrdersController(AppDbContext db) : ControllerBase
{
    [HttpGet("pending")]
    public async Task<IActionResult> Pending([FromQuery] long storeId)
    {
        var result = await (from o in db.Orders
                            join b in db.Bills on o.BillId equals b.Id
                            where b.StoreId == storeId && o.Status == OrderStatus.PENDING_CONFIRM
                            orderby o.CreatedAt
                            select new { o.Id, o.BillId, o.CreatedAt, o.Status })
                           .ToListAsync();

        return Ok(result);
    }

    [HttpPost("{orderId:long}/confirm")]
    public async Task<IActionResult> Confirm(long orderId)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null) return NotFound("ORDER_NOT_FOUND");
        if (order.Status != OrderStatus.PENDING_CONFIRM) return BadRequest("ORDER_NOT_PENDING");

        order.Status = OrderStatus.CONFIRMED;
        order.ConfirmedAt = DateTime.UtcNow;

        var items = await db.OrderItems.Where(i => i.OrderId == orderId).ToListAsync();
        foreach (var it in items)
        {
            it.KitchenStatus = KitchenStatus.WAITING;
            it.UpdatedAt = DateTime.UtcNow;
        }

        // KitchenTicket 1-1
        if (!await db.KitchenTickets.AnyAsync(k => k.OrderId == orderId))
        {
            db.KitchenTickets.Add(new KitchenTicket
            {
                OrderId = orderId,
                Status = "NEW",
                CreatedAt = DateTime.UtcNow
            });
        }

        // PrintJob KOT (tuỳ policy)
        db.PrintJobs.Add(new PrintJob
        {
            BillId = order.BillId,
            Type = "KOT",
            Target = "KITCHEN_PRINTER",
            Status = "QUEUED",
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();

        // TODO: emit realtime order.confirmed + kitchen queue

        return Ok(new { orderId = order.Id, status = order.Status });
    }
}
