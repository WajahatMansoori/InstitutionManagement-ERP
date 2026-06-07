using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class StoragePlan
{
    public int StoragePlanId { get; set; }

    public string StoragePlanName { get; set; } = null!;

    public int TotalGb { get; set; }

    public decimal PricePerMonth { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }
}
