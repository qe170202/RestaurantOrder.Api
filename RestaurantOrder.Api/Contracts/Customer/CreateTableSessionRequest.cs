namespace RestaurantOrder.Api.Contracts.Customer;

// Bắt buộc có QR payload để đảm bảo "không order từ trang chủ"
public record CreateTableSessionRequest(
    string StoreCode,
    string TableCode,
    long Exp,
    string Sig,
    string CustomerName,
    string? DeviceFingerprint,
    string? WifiToken
);
