using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = null!;
}
