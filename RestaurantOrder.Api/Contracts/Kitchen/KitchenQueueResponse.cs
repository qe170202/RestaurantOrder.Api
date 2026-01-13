namespace RestaurantOrder.Api.Contracts.Kitchen;

public record KitchenQueueItem(
    long OrderId,
    long OrderItemId,
    string ItemName,
    int Quantity,
    string? Note,
    string KitchenStatus,
    DateTime CreatedAt
);

public record KitchenQueueResponse(long StoreId, List<KitchenQueueItem> Items);
