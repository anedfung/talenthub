using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class OrgEmployee
{
    public int Id { get; set; }

    public string NationalId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telephone { get; set; }

    public int? DepartmentId { get; set; }

    public int? JobId { get; set; }

    public DateTime EntryDate { get; set; }

    public bool? Active { get; set; }

    public virtual OrgDepartment? Department { get; set; }

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual OrgJob? Job { get; set; }

    public virtual ICollection<OrgEmployeeCourse> OrgEmployeeCourses { get; set; } = new List<OrgEmployeeCourse>();

    public virtual ICollection<OrgEmployeeSkill> OrgEmployeeSkills { get; set; } = new List<OrgEmployeeSkill>();
}
