namespace RestaurantOrder.Api.Contracts.Customer;

public record OrderItemInput(long MenuItemId, int Quantity, string? Note);

public record CreateOrderRequest(long TableSessionId, List<OrderItemInput> Items);
