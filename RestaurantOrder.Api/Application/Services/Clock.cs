namespace RestaurantOrder.Api.Application.Services;

public class Clock
{
    public long UtcNowUnixSeconds() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
}
