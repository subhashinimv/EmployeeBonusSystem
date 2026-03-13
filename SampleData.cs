using EmployeePerformanceDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePerformanceDemo
{
    public static class SampleData
    {
        public static List<Employee> GetEmployees() => new List<Employee>
        {
            new Employee { EmployeeId = 1, FirstName = "Alice", LastName = "Smith", BaseSalary = 60000.00m },
        };

        public static List<PerformanceReview> GetPerformanceReviews() => new List<PerformanceReview>
        {
            // Alice: Avg (4.5 + 4.0 + 4.5 + 4.0) / 4 = 4.25 (Eligible: 10% base)
            new PerformanceReview { ReviewId = 1, EmployeeId = 1, ReviewDate = DateTime.Today.AddMonths(-3), Score = 4.5m },
            new PerformanceReview { ReviewId = 2, EmployeeId = 1, ReviewDate = DateTime.Today.AddMonths(-6), Score = 4.0m },
            new PerformanceReview { ReviewId = 3, EmployeeId = 1, ReviewDate = DateTime.Today.AddMonths(-9), Score = 4.5m },
            new PerformanceReview { ReviewId = 4, EmployeeId = 1, ReviewDate = DateTime.Today.AddMonths(-12), Score = 4.0m },
        
        };

        public static List<Project> GetProjects() => new List<Project>
        {
            new Project { ProjectId = 101, ProjectName = "Website Redesign" },
            new Project { ProjectId = 102, ProjectName = "API Integration" },
            new Project { ProjectId = 103, ProjectName = "Mobile App Launch" }
        };

        public static List<EmployeeProject> GetEmployeeProjects() => new List<EmployeeProject>
        {
            // Alice: Completed Project 102, on time  (Gets 5% boost)
            new EmployeeProject { EmployeeProjectId = 1, EmployeeId = 1, ProjectId = 101, AssignedDate = DateTime.Today.AddMonths(-10), CompletionDate = DateTime.Today.AddMonths(-1), IsCompletedOnTime = true },
        
        };
    }
}
