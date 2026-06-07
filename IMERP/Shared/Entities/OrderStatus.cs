using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class OrderStatus
{
    public int OrderStatusId { get; set; }

    public string OrderStatusName { get; set; } = null!;

    public virtual ICollection<ClientOrder> ClientOrders { get; set; } = new List<ClientOrder>();
}
