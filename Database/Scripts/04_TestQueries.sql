
USE EmployeeManagementDB;
GO

-- Verify current database
SELECT DB_NAME() AS CurrentDatabase;
GO

-- View all departments
SELECT *
FROM Departments
ORDER BY DepartmentId;
GO

-- View all employees
SELECT
    E.EmployeeId,
    E.FirstName,
    E.LastName,
    E.Email,
    E.PhoneNumber,
    D.DepartmentName,
    E.Position,
    E.DateJoined
FROM Employees AS E
INNER JOIN Departments AS D
    ON E.DepartmentId = D.DepartmentId
ORDER BY E.EmployeeId;
GO

-- Verify employee count
SELECT COUNT(*) AS TotalEmployees
FROM Employees;
GO

-- Verify department count
SELECT COUNT(*) AS TotalDepartments
FROM Departments;
GO
