using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public virtual Customer Customer { get; set; }
        public OrderStatus orderStatus { get; set; }
        public virtual List<OrderItem> Items { get; set; }
        public virtual Payment Payment { get; set; }

    }
}
