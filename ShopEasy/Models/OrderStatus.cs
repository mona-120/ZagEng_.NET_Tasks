using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public enum OrderStatus
    {
        Shipped,
        Delivered,
        Refunded,
        Pending,
        Cancelled
    }
}
