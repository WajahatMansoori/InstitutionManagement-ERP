using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public string? AccessRoleJson { get; set; }

    public int? GenderId { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? BloodGroupId { get; set; }

    public int? ReligionId { get; set; }

    public int? NationalityId { get; set; }

    public int? MaritalStatusId { get; set; }

    public string? PhoneNumber { get; set; }

    public int? Age { get; set; }

    public int? ProfileDocumentId { get; set; }

    public int? InstituteId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual BloodGroup? BloodGroup { get; set; }

    public virtual Gender? Gender { get; set; }

    public virtual Institute? Institute { get; set; }

    public virtual MaritalStatus? MaritalStatus { get; set; }

    public virtual Nationality? Nationality { get; set; }

    public virtual Document? ProfileDocument { get; set; }

    public virtual Religion? Religion { get; set; }
}
