
USE EmployeeManagementDB;
GO

-- Insert default departments if they do not already exist
IF NOT EXISTS (
    SELECT 1 FROM Departments WHERE DepartmentName = 'Engineering'
)
    INSERT INTO Departments (DepartmentName)
    VALUES ('Engineering');

IF NOT EXISTS (
    SELECT 1 FROM Departments WHERE DepartmentName = 'Human Resource'
)
    INSERT INTO Departments (DepartmentName)
    VALUES ('Human Resource');

IF NOT EXISTS (
    SELECT 1 FROM Departments WHERE DepartmentName = 'Marketing'
)
    INSERT INTO Departments (DepartmentName)
    VALUES ('Marketing');

IF NOT EXISTS (
    SELECT 1 FROM Departments WHERE DepartmentName = 'Finance'
)
    INSERT INTO Departments (DepartmentName)
    VALUES ('Finance');
GO

-- Verify seeded departments
SELECT DepartmentId, DepartmentName
FROM Departments
ORDER BY DepartmentId;
GO
