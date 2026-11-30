using System;
using System.Collections.Generic;

namespace talenthub.Models;

public partial class EvaluationPeriod
{
    public int Id { get; set; }

    public string EvaluationPeriodName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
}
