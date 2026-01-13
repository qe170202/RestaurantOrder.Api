using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantOrder.Api.Application.Services;

public class QrSignatureService(IConfiguration config)
{
    public bool Verify(long storeId, string storeCode, string tableCode, long tableId, long exp, string sigHex)
    {
        var secret = config[$"Qr:StoreSecrets:{storeId}"];
        if (string.IsNullOrWhiteSpace(secret)) return false;

        var payload = $"{storeCode}|{tableCode}|{tableId}|{exp}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var computed = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return computed == sigHex.ToLowerInvariant();
    }
}
