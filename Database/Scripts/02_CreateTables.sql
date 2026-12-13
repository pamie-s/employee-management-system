
USE EmployeeManagementDB;
GO

-- Create Departments table
CREATE TABLE Departments (
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL
);
GO

-- Ensure department names are unique
CREATE UNIQUE INDEX UX_Departments_DepartmentName
ON Departments(DepartmentName);
GO

-- Create Employees table
CREATE TABLE Employees (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NULL,
    Email NVARCHAR(255) NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    DepartmentId INT NOT NULL,
    Position NVARCHAR(100) NULL,
    DateJoined DATE NOT NULL,

    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId)
        REFERENCES Departments(DepartmentId)
);
GO

-- Ensure non-null employee emails are unique
CREATE UNIQUE INDEX UX_Employees_Email
ON Employees(Email)
WHERE Email IS NOT NULL;
GO
