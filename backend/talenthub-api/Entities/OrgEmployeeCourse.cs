using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class OrgEmployeeCourse
{
    public int EmployeeId { get; set; }

    public int CourseId { get; set; }

    public DateTime? EnrollmentDate { get; set; }

    public int? CourseStateId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual OrgEmployee Employee { get; set; } = null!;
}
