using System;
using System.Collections.Generic;

namespace Shared.Entities;

public partial class ReferenceTable
{
    public int ReferenceTableId { get; set; }

    public string ReferenceTableName { get; set; } = null!;

    public virtual ICollection<ClientOrderDetail> ClientOrderDetails { get; set; } = new List<ClientOrderDetail>();

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<InstituteWorkFlow> InstituteWorkFlows { get; set; } = new List<InstituteWorkFlow>();
}
