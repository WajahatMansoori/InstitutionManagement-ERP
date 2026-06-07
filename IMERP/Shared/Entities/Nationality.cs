using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Nationality
{
    public int NationalityId { get; set; }

    public string NationalityName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
