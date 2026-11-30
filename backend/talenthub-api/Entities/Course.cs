using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class Course
{
    public int Id { get; set; }

    public string CourseName { get; set; } = null!;

    public string? CourseDescription { get; set; }

    public int DurationMinutes { get; set; }

    public virtual ICollection<OrgEmployeeCourse> OrgEmployeeCourses { get; set; } = new List<OrgEmployeeCourse>();
}
