using EmployeePerformanceDemo.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeePerformanceDemo
{
    
    public class PerformanceBonusSystem : IPerformanceBonusSystem
    {
        // DbContext 
        private readonly PerformanceDbContext _context;
        private readonly DateTime _oneYearAgo;

        // DBContext is injected into the constructor via Dependency Injection
        public PerformanceBonusSystem(PerformanceDbContext context)
        {
            _context = context;
            _oneYearAgo = DateTime.Today.AddYears(-1);
        }

        /// <summary>
        /// Method to calculate an employee’s average score for the past year.(Using LINQ)
        /// </summary>
        public async Task<decimal> CalculateAveragePerformanceScore(int employeeId)
        {
             var averageScore = await _context.PerformanceReviews
                .Where(r => r.EmployeeId == employeeId && r.ReviewDate >= _oneYearAgo)                
                .AverageAsync(r => (decimal?)r.Score);   // AverageAsync handles translation to SQL AVG()
            return Math.Round(averageScore ?? 0m, 2);
        }

        /// <summary>
        ///Return a list of employees with average score ≥ 4, including their name and calculated bonus amount.
        /// </summary>
        public IEnumerable<object> GetEligibleEmployeesForBonus()
        {
            // get the average score
            var employeeScores = _context.Employees
                .Select(e => new
                {
                    Employee = e,
                    AverageScore = _context.PerformanceReviews
                        .Where(r => r.EmployeeId == e.EmployeeId && r.ReviewDate >= _oneYearAgo)
                        .Average(r => (decimal?)r.Score) ?? 0m
                })
                .Where(x => x.AverageScore >= 4.0m) //Filter employees eligible for a bonus (Avg Score >= 4.0)                
                .ToList()   //results in inmemory              
                .Select(x => new
                {
                    Name = $"{x.Employee.FirstName} {x.Employee.LastName}",
                    CalculatedBonus = BonusCalculator.CalculateBonusAmount(x.Employee.BaseSalary, x.AverageScore,
                    x.Employee.EmployeeProjects.Any(ep => ep.CompletionDate.HasValue &&
                       ep.Project.IsCompleted == true))       
                })  // Client-side projection/calculation
                .OrderByDescending(x => x.CalculatedBonus);

            return employeeScores;
        }

        /// <summary>
        /// List of projects assigned to an employee in the past year, including project name and completion date.
        /// </summary>
        public IEnumerable<object> GetEmployeeProjectHistory(int employeeId)
        {   
            var projectHistory = _context.EmployeeProjects
                .Where(ep => ep.EmployeeId == employeeId && ep.Project.StartDate >= _oneYearAgo)
                .Join(  //LINQ explicit joins
                    _context.Projects,
                    ep => ep.ProjectId,
                    p => p.ProjectId,
                    (ep, p) => new
                    {
                        ProjectName = p.ProjectName,
                        CompletionDate = ep.CompletionDate
                    }
                )
                .OrderBy(x => x.CompletionDate)
                .ToList(); 

            return projectHistory;
        }

        /// <summary>
        /// Summary of all employees showing:
        //Average performance score
        //Projects completed
        //Bonus eligibility and amount
        /// </summary>
        public List<EmployeeBonusReport> GeneratePerformanceBonusSummaryReport(DateTime asOfDate)
        {
            var asOfDateOnly = DateTime.Today;

            var employeesData = _context.Employees
                  .Include(e => e.PerformanceReviews
                  .Where(r => r.ReviewDate >= _oneYearAgo && r.ReviewDate <= asOfDateOnly))
                  .Include(e => e.EmployeeProjects // Filter completed EmployeeProjects for the past year
                  .Where(ep => ep.CompletionDate.HasValue && ep.CompletionDate.Value >= _oneYearAgo && ep.CompletionDate.Value <= asOfDateOnly))
                  .ThenInclude(ep => ep.Project)  // Load the related Project entity to access DueDate
                  .AsEnumerable(); 

            //Report generation
            var report = employeesData
                .Select(e =>
                {
                    //Calculate Average Score 
                    var scores = e.PerformanceReviews.Select(r => r.Score).ToList();
                    var avg = scores.Any() ? Math.Round(scores.Average(), 2) : 0m;

                    //Check if any project was completed ON TIME within the filtered set.
                    bool hasProjectBoost = e.EmployeeProjects.Any(ep =>
                        ep.CompletionDate.HasValue &&
                        ep.Project?.IsCompleted == true &&
                        ep.CompletionDate.Value <= ep.Project.DueDate 
                    );

                    // Get the list of completed project names for the report
                    var completedProjectNames = e.EmployeeProjects
                        .Where(ep => ep.CompletionDate.HasValue)
                        .Select(ep => ep.Project.ProjectName)
                        .ToList();

                    // Calculate the final bonus amount
                    var bonusAmount = BonusCalculator.CalculateBonusAmount(e.BaseSalary, avg, hasProjectBoost);

                    return new EmployeeBonusReport
                    {
                        EmployeeName = $"{e.FirstName} {e.LastName}",
                        AverageScore = avg,
                        ProjectsCompleted = completedProjectNames.Count,
                        IsBonusEligible = avg >= 4.0m,
                        BonusAmount = bonusAmount,
                        CompletedProjectNames = completedProjectNames
                    };
                }).ToList();

            return report;
        }
    }
}
