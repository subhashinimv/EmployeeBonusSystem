using System;
using System.Collections.Generic;

namespace EmployeePerformanceDemo.Models;

public partial class PerformanceReview
{
    public int ReviewId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime ReviewDate { get; set; }

    public decimal Score { get; set; }

    public string? Comments { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
