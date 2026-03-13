using EmployeePerformanceDemo;
using EmployeePerformanceDemo.Data;

class Program
{
    static void Main(string[] args)
    {
            PerformanceDbContext performanceDbContext  = new PerformanceDbContext();
        
            var system = new PerformanceBonusSystem(performanceDbContext);

            Console.WriteLine("Employee Performance and Bonus Calculation System. \n");

            //Average Performance Score Example
            Console.WriteLine("Average Performance Score Example");
            decimal employeeAvg = system.CalculateAveragePerformanceScore(1).Result;
            Console.WriteLine($"Employee1 (ID {1}) Average Score: {employeeAvg}");

            // Eligible Employees for Bonus
            Console.WriteLine("\nEligible Employees for Bonus");
            var eligibleEmployees = system.GetEligibleEmployeesForBonus();
            foreach (dynamic emp in eligibleEmployees)
            {
                Console.WriteLine($"{emp.Name} : Bonus Amount: {emp.CalculatedBonus}");
            }

            //Employee Project History Example
            Console.WriteLine("\nEmployee Project History");
            var empProjects = system.GetEmployeeProjectHistory(1);
            foreach (dynamic proj in empProjects)
            {
                string completionStatus = "In Progress";
                Console.WriteLine($"{proj.ProjectName}: {completionStatus}");
            }

            //Performance & Bonus Summary Report
            Console.WriteLine("\nPerformance & Bonus Summary Report");
            var asOfDate = DateTime.Today;
            var report = system.GeneratePerformanceBonusSummaryReport(asOfDate);
            Console.WriteLine("| Employee | Avg Score | Projects Completed | Eligible | Bonus Amount |");
            Console.WriteLine("|----------|-----------|--------------------|----------|--------------|");
            foreach (var item in report)
            {
                Console.WriteLine($"| {item.EmployeeName} | {item.AverageScore} | {item.ProjectsCompleted} | {item.IsBonusEligible} | {item.BonusAmount} |");
                if (item.CompletedProjectNames.Any())
                {
                    Console.WriteLine($"| Projects: {string.Join(", ", item.CompletedProjectNames)} |");
                }
            }
        }
    }

