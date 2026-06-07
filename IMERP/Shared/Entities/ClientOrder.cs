using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class ClientOrder
{
    public int ClientOrderId { get; set; }

    public int? InstituteId { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? OrderStatusId { get; set; }

    public string? OrderCode { get; set; }

    public DateTime? OrderDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<ClientOrderDetail> ClientOrderDetails { get; set; } = new List<ClientOrderDetail>();

    public virtual Institute? Institute { get; set; }

    public virtual OrderStatus? OrderStatus { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
