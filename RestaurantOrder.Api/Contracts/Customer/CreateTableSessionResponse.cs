namespace RestaurantOrder.Api.Contracts.Customer;
public record CreateTableSessionResponse(long SessionId, DateTime ExpiresAt, long TableId, long StoreId);
