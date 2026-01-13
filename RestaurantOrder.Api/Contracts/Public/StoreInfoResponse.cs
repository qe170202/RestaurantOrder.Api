namespace RestaurantOrder.Api.Contracts.Public;
public record StoreInfoResponse(long StoreId, string Name, string? Address, string Status);
