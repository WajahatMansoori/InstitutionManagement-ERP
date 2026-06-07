using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class InstituteWorkFlow
{
    public int InstituteWorkFlowId { get; set; }

    public int? WorkFlowId { get; set; }

    public int? WorkFlowSetupId { get; set; }

    public int? ReferenceTableId { get; set; }

    public int? ReferenceId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ReferenceTable? ReferenceTable { get; set; }

    public virtual WorkFlow? WorkFlow { get; set; }

    public virtual WorkFlowSetup? WorkFlowSetup { get; set; }
}
