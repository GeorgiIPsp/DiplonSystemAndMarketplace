using System;
using System.Collections.Generic;

namespace SystemToMarketplace.Models;

public partial class StatusHistoryOrder
{
    public int StatusHistoryOrderId { get; set; }

    public int DictionaryStatusHistoryId { get; set; }

    public int OrderItemsId { get; set; }

    public DateTime? DataEdit { get; set; }

    public virtual DictionaryStatusHistory DictionaryStatusHistory { get; set; } = null!;

    public virtual OrderItem OrderItems { get; set; } = null!;
}
