using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class ClientOrderDetail
{
    public int ClientOrderDetailId { get; set; }

    public int? ClientOrderId { get; set; }

    public int? ReferenceTableId { get; set; }

    public int? ReferenceId { get; set; }

    public decimal? Amount { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ClientOrder? ClientOrder { get; set; }

    public virtual ReferenceTable? ReferenceTable { get; set; }
}
