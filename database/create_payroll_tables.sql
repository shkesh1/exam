IF OBJECT_ID(N'dbo.Payslips', N'U') IS NOT NULL
    DROP TABLE dbo.Payslips;
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NOT NULL
    DROP TABLE dbo.Employees;
GO

IF OBJECT_ID(N'dbo.Departments', N'U') IS NOT NULL
    DROP TABLE dbo.Departments;
GO

IF OBJECT_ID(N'dbo.Countries', N'U') IS NOT NULL
    DROP TABLE dbo.Countries;
GO

CREATE TABLE dbo.Countries
(
    CountryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CountryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Departments
(
    DepartmentId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Country NVARCHAR(100) NOT NULL UNIQUE,
    CONSTRAINT FK_Departments_Countries
        FOREIGN KEY (Country) REFERENCES dbo.Countries (CountryName)
);
GO

CREATE TABLE dbo.Employees
(
    EmployeeId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    DepartmentId INT NOT NULL,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId)
);
GO

CREATE TABLE dbo.Payslips
(
    PayslipId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Month] DATE NOT NULL,
    EmployeeId INT NOT NULL,
    TotalHours INT NOT NULL CHECK (TotalHours >= 0),
    SalaryRate INT NOT NULL CHECK (SalaryRate >= 0),
    PremiumPercentage TINYINT NOT NULL
        CHECK (PremiumPercentage IN (10, 15, 25, 35)),
    CONSTRAINT FK_Payslips_Employees
        FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (EmployeeId)
);
GO
