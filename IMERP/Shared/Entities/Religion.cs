using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Religion
{
    public int ReligionId { get; set; }

    public string ReligionName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
