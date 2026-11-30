using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class SkillCategory
{
    public int Id { get; set; }

    public string SkillCategoryName { get; set; } = null!;

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
