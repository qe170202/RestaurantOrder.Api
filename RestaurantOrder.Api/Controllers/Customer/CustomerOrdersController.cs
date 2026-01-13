using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Customer;

[ApiController]
[Route("customer/orders")]
public class CustomerOrdersController(AppDbContext db) : ControllerBase
{
    public record OrderItemInput(long MenuItemId, int Quantity, string? Note);
    public record CreateOrderRequest(long TableSessionId, List<OrderItemInput> Items);

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest req)
    {
        if (req.Items is null || req.Items.Count == 0) return BadRequest("EMPTY_ITEMS");

        var session = await db.TableSessions.FirstOrDefaultAsync(s => s.Id == req.TableSessionId && s.Status == "ACTIVE" && s.ExpiresAt > DateTime.UtcNow);
        if (session is null) return Unauthorized("SESSION_INVALID");

        var table = await db.Tables.FirstAsync(t => t.Id == session.TableId);

        // 1 bàn chỉ có 1 bill OPEN
        var bill = await db.Bills.FirstOrDefaultAsync(b => b.TableId == table.Id && b.Status == BillStatus.OPEN);
        if (bill is null)
        {
            bill = new Bill
            {
                StoreId = table.StoreId,
                TableId = table.Id,
                Status = BillStatus.OPEN,
                Subtotal = 0,
                Discount = 0,
                TotalAmount = 0,
                OpenedAt = DateTime.UtcNow
            };
            db.Bills.Add(bill);
            table.Status = TableStatus.OCCUPIED;
            await db.SaveChangesAsync();
        }

        // RULE chống spam: mỗi bàn chỉ cho tối đa 1 order pending (tuỳ bạn)
        var hasPending = await db.Orders.AnyAsync(o => o.BillId == bill.Id && o.Status == OrderStatus.PENDING_CONFIRM);
        if (hasPending) return Conflict("TABLE_HAS_PENDING_ORDER");

        var order = new Order
        {
            BillId = bill.Id,
            TableSessionId = session.Id,
            Status = OrderStatus.PENDING_CONFIRM,
            CreatedAt = DateTime.UtcNow
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var menuIds = req.Items.Select(x => x.MenuItemId).Distinct().ToList();
        var menuMap = await db.MenuItems
            .Where(m => m.StoreId == table.StoreId && m.IsAvailable && menuIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        foreach (var it in req.Items)
        {
            if (it.Quantity <= 0) return BadRequest("INVALID_QUANTITY");
            if (!menuMap.TryGetValue(it.MenuItemId, out var menu)) return BadRequest($"MENU_ITEM_NOT_AVAILABLE:{it.MenuItemId}");

            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                MenuItemId = menu.Id,
                Quantity = it.Quantity,
                PriceAtTime = menu.Price,
                Note = it.Note,
                KitchenStatus = null,
                CreatedAt = DateTime.UtcNow
            });

            bill.Subtotal += menu.Price * it.Quantity;
        }

        bill.TotalAmount = bill.Subtotal - bill.Discount;

        await db.SaveChangesAsync();

        // TODO: emit realtime order.created

        return Created($"/customer/orders/{order.Id}", new { orderId = order.Id, status = order.Status });
    }

    [HttpGet("{orderId:long}")]
    public async Task<IActionResult> Get(long orderId)
    {
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == orderId);
        return order is null ? NotFound() : Ok(order);
    }
}
