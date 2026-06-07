using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class AccessRole
{
    public int AccessRoleId { get; set; }

    public string? AccessRoleName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }
}
