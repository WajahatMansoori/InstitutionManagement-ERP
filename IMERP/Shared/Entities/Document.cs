using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class Document
{
    public int DocumentId { get; set; }

    public int? ReferenceTableId { get; set; }

    public int? ReferenceId { get; set; }

    public int? DocumentTypeId { get; set; }

    public string? FileName { get; set; }

    public string? FileUrl { get; set; }

    public long? FileSizeBytes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual DocumentType? DocumentType { get; set; }

    public virtual ReferenceTable? ReferenceTable { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
