using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class AcademicSystemType
{
    public int AcademicSystemTypeId { get; set; }

    public string? AcademicSystemTypeName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<InstituteAcademicSetup> InstituteAcademicSetups { get; set; } = new List<InstituteAcademicSetup>();
}
