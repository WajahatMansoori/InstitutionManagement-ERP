using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int? ClientOrderId { get; set; }

    public int? InstituteId { get; set; }

    public decimal? Amount { get; set; }

    public int? PaymentStatusId { get; set; }

    public string? TransactionId { get; set; }

    public int? PaymentMethodId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ClientOrder? ClientOrder { get; set; }

    public virtual Institute? Institute { get; set; }

    public virtual PaymentMethod? PaymentMethod { get; set; }

    public virtual PaymentStatus? PaymentStatus { get; set; }
}
