using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class Evaluation
{
    public int Id { get; set; }

    public int? EvaluationPeriodId { get; set; }

    public int? EmployeeId { get; set; }

    public int? Grade { get; set; }

    public string? Comment { get; set; }

    public DateTime EvaluationDate { get; set; }

    public virtual OrgEmployee? Employee { get; set; }

    public virtual EvaluationPeriod? EvaluationPeriod { get; set; }
}
