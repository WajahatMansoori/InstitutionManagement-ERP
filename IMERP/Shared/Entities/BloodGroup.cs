using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class BloodGroup
{
    public int BloodGroupId { get; set; }

    public string BloodGroupName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
