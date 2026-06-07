using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class BillingFrequency
{
    public int BillingFrequencyId { get; set; }

    public string BillingFrequencyName { get; set; } = null!;
}
