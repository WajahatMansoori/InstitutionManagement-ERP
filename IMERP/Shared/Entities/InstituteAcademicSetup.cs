using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class InstituteAcademicSetup
{
    public int InstituteAcademicSetupId { get; set; }

    public int? InstituteId { get; set; }

    public int? EducationLevelId { get; set; }

    public bool? HasMultipleBranch { get; set; }

    public int? GradingTypeId { get; set; }

    public int? AcademicSystemTypeId { get; set; }

    public int? NoOfClass { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual AcademicSystemType? AcademicSystemType { get; set; }

    public virtual EducationLevel? EducationLevel { get; set; }

    public virtual GradingType? GradingType { get; set; }

    public virtual Institute? Institute { get; set; }
}
