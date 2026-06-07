using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class DocumentType
{
    public int DocumentTypeId { get; set; }

    public string? DocumentTypeName { get; set; }

    public bool? IsRequired { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
