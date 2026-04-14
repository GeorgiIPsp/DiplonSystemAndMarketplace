using System;
using System.Collections.Generic;

namespace SystemToMarketplace.Models;

public partial class OrderItem
{
    public int OrderItemsId { get; set; }

    public int OrderId { get; set; }

    public int PresentCardId { get; set; }

    public int Count { get; set; }

    public string? ReasonCancellation { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual PresentCard PresentCard { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<StatusHistoryOrder> StatusHistoryOrders { get; set; } = new List<StatusHistoryOrder>();
}
