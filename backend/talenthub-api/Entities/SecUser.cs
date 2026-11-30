using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class SecUser
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Email { get; set; }

    public bool? Active { get; set; }

    public DateTime CreationDate { get; set; }

    public virtual ICollection<SecRole> Roles { get; set; } = new List<SecRole>();
}
