using System;
using System.Collections.Generic;
using RestaurantOrder.Api.Domain.Entities;

namespace RestaurantOrder.Api.Domain.Entities;

public class Order
{
    public long Id { get; set; }
    public long BillId { get; set; }
    public Bill Bill { get; set; } = null!;
    public long? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    public long? TableSessionId { get; set; }
    public TableSession? TableSession { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAt { get; set; }
    public KitchenTicket? KitchenTicket { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
