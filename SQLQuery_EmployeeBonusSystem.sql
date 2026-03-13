/*===============================================================
 Stores employee master data. 
 Each employee has a base salary, hire date and info.
===============================================================*/
CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200),
    BaseSalary DECIMAL(18,2) NOT NULL,
    DateHired DATE NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
/*===============================================================
 Stores quarterly performance review scores (1-5). 
===============================================================*/
CREATE TABLE PerformanceReviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL,
    ReviewDate DATE NOT NULL,
    Score DECIMAL(3,2) NOT NULL CHECK (Score >= 1.0 AND Score <= 5.0),
    Comments NVARCHAR(MAX) NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
/*============================================== =================
 Project details such as Project Name, Due Date
===============================================================*/
CREATE TABLE Projects (
    ProjectId INT PRIMARY KEY IDENTITY(1,1),
    ProjectName NVARCHAR(200) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    IsCompleted BIT NOT NULL DEFAULT 0
);
/*===============================================================
 Project assignment details with completion date 
===============================================================*/
CREATE TABLE EmployeeProjects (
    EmployeeProjectId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL,
    ProjectId INT NOT NULL,  
    CompletionDate DATE NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    FOREIGN KEY (ProjectId) REFERENCES Projects(ProjectId)
);


-- Indexes for performance
CREATE INDEX IX_PerformanceReviews_EmployeeId_ReviewDate ON PerformanceReviews(EmployeeId, ReviewDate);
CREATE INDEX IX_EmployeeProjects_EmployeeId_CompletionDate ON EmployeeProjects(EmployeeId, CompletionDate);
