using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class StorageUsage
{
    public int StorageUsageId { get; set; }

    public int? InstituteId { get; set; }

    public long? TotalStorageBytes { get; set; }

    public long? UsedStorageBytes { get; set; }

    public long? FileCount { get; set; }

    public DateTime? LastCalculatedOn { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual Institute? Institute { get; set; }
}
