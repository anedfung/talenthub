using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class SecRole
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public string? RoleDescription { get; set; }

    public virtual ICollection<SecUser> Users { get; set; } = new List<SecUser>();
}
