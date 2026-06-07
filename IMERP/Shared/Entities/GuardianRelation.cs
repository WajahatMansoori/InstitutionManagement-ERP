using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class GuardianRelation
{
    public int GuardianRelationId { get; set; }

    public string GuardianRelationName { get; set; } = null!;
}
