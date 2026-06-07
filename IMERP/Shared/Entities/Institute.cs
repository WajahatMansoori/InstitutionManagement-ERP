using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Institute
{
    public int InstituteId { get; set; }

    public string? InstituteName { get; set; }

    public string? InstituteSlogan { get; set; }

    public int? InstituteTypeId { get; set; }

    public string? InstituteCode { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? WebsiteUrl { get; set; }

    public DateTime? EstablishedDate { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<ClientOrder> ClientOrders { get; set; } = new List<ClientOrder>();

    public virtual ICollection<InstituteAcademicSetup> InstituteAcademicSetups { get; set; } = new List<InstituteAcademicSetup>();

    public virtual InstituteType? InstituteType { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<StorageUsage> StorageUsages { get; set; } = new List<StorageUsage>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
