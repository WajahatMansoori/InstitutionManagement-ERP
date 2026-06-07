using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class MaritalStatus
{
    public int MaritalStatusId { get; set; }

    public string MaritalStatusName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
