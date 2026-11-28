using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class OrgEmployeeSkill
{
    public int EmployeeId { get; set; }

    public int SkillId { get; set; }

    public int? SkillLevelId { get; set; }

    public virtual OrgEmployee Employee { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;
}
