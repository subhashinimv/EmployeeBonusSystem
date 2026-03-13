namespace EmployeePerformanceDemo
{
    public class EmployeeBonusReport
    {
        public string EmployeeName { get; set; }
        public decimal AverageScore { get; set; }
        public int ProjectsCompleted { get; set; }
        public bool IsBonusEligible { get; set; }
        public decimal BonusAmount { get; set; }
        public List<string> CompletedProjectNames { get; set; } = new List<string>();
    }
}