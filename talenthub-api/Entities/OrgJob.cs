using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class OrgJob
{
    public int Id { get; set; }

    public string JobName { get; set; } = null!;

    public string? JobDescription { get; set; }

    public virtual ICollection<OrgEmployee> OrgEmployees { get; set; } = new List<OrgEmployee>();
}
