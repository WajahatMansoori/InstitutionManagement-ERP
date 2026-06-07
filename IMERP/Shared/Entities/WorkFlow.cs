using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class WorkFlow
{
    public int WorkFlowId { get; set; }

    public string? WorkFlowName { get; set; }

    public int? WorkFlowSetupId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<InstituteWorkFlow> InstituteWorkFlows { get; set; } = new List<InstituteWorkFlow>();

    public virtual WorkFlowSetup? WorkFlowSetup { get; set; }
}
