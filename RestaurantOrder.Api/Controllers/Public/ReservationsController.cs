using Microsoft.AspNetCore.Mvc;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Domain.Enums;
using RestaurantOrder.Api.Infrastructure.Persistence;

namespace RestaurantOrder.Api.Controllers.Public;

[ApiController]
[Route("public/reservations")]
public class ReservationsController(AppDbContext db) : ControllerBase
{
    public record CreateReservationRequest(long StoreId, string CustomerName, string Phone, DateTime ReservedAt, int PartySize, string? Note);

    [HttpPost]
    public async Task<IActionResult> Create(CreateReservationRequest req)
    {
        var reservation = new Reservation
        {
            StoreId = req.StoreId,
            CustomerName = req.CustomerName.Trim(),
            Phone = req.Phone.Trim(),
            ReservedAt = req.ReservedAt,
            PartySize = req.PartySize,
            Note = req.Note,
            Status = ReservationStatus.REQUESTED,
            CreatedAt = DateTime.UtcNow
        };

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        return Created($"/public/reservations/{reservation.Id}", reservation);
    }
}
