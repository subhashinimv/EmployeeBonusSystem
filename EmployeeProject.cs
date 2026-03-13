using System;
using System.Collections.Generic;

namespace EmployeePerformanceDemo.Models;

public partial class EmployeeProject
{
    public int EmployeeProjectId { get; set; }

    public int EmployeeId { get; set; }

    public int ProjectId { get; set; }

    public DateTime? CompletionDate { get; set; }

    public DateTime? AssignedDate { get; set; }
    public bool IsCompletedOnTime { get; set; }
    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
