namespace RestaurantOrder.Api.Contracts.Public;
public record CreateReservationRequest(long StoreId, string CustomerName, string Phone, DateTime ReservedAt, int PartySize, string? Note);
