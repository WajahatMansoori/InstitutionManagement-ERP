using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class PlanType
{
    public int PlanTypeId { get; set; }

    public string PlanTypeName { get; set; } = null!;
}
