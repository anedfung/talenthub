using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class OrgDepartment
{
    public int Id { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string? DepartmentDescription { get; set; }

    public virtual ICollection<OrgEmployee> OrgEmployees { get; set; } = new List<OrgEmployee>();
}
