using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class Skill
{
    public int Id { get; set; }

    public string SkillName { get; set; } = null!;

    public int? SkillCategoryId { get; set; }

    public string? SkillDescription { get; set; }

    public virtual ICollection<OrgEmployeeSkill> OrgEmployeeSkills { get; set; } = new List<OrgEmployeeSkill>();

    public virtual SkillCategory? SkillCategory { get; set; }
}
