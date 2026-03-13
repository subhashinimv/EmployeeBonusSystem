using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePerformanceDemo
{
    public interface IPerformanceBonusSystem
    {
        // Contract methods for the business logic
        Task<decimal> CalculateAveragePerformanceScore(int employeeId);
        IEnumerable<object> GetEligibleEmployeesForBonus();
        IEnumerable<object> GetEmployeeProjectHistory(int employeeId);
        List<EmployeeBonusReport> GeneratePerformanceBonusSummaryReport(DateTime asOfDate);
    }
}
