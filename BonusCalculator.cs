using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePerformanceDemo
{
    public static class BonusCalculator
    {
        private static readonly decimal DefaultBaseSalary = 50000m;
        public static decimal CalculateBonusPercentage(decimal avgScore)
        {
            if (avgScore >= 4.6m && avgScore <= 5.0m) return 0.15m; // 15%
            if (avgScore >= 4.0m && avgScore <= 4.5m) return 0.10m; // 10%
            return 0m;
        }

        public static decimal CalculateBonusAmount(decimal baseSalary, decimal avgScore, bool completedProjectOnTime)
        {
            //base salary is invalid, use default
            var baseSal = baseSalary <= 0 ? DefaultBaseSalary : baseSalary;

            // Get the base bonus percentage (0%, 10%, or 15%)
            var pct = CalculateBonusPercentage(avgScore);

            if (pct == 0m) return 0m; // Not eligible for base bonus

            // Calculate the base bonus amount
            var bonus = baseSal * pct;

            // Add the 5% boost if eligible
            if (completedProjectOnTime)
                bonus += baseSal * 0.05m;

            // Round the final amount to two decimal places
            return Math.Round(bonus, 2);
        }
    }
}
