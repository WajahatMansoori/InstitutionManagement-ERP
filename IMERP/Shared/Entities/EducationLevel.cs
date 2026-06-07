using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class EducationLevel
{
    public int EducationLevelId { get; set; }

    public string EducationLevelName { get; set; } = null!;

    public virtual ICollection<InstituteAcademicSetup> InstituteAcademicSetups { get; set; } = new List<InstituteAcademicSetup>();
}
