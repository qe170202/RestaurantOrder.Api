namespace RestaurantOrder.Api.Contracts.Admin;

public record CreateUserRequest(
    long? StoreId,
    string Name,
    string Username,
    string Password,
    List<string> Roles
);
