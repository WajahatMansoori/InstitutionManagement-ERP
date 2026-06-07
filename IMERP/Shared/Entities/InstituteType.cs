using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class InstituteType
{
    public int InstituteTypeId { get; set; }

    public string InstituteTypeName { get; set; } = null!;

    public virtual ICollection<Institute> Institutes { get; set; } = new List<Institute>();
}
