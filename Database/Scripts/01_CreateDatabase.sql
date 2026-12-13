
USE master;
GO

IF DB_ID('EmployeeManagementDB') IS NULL
BEGIN
    CREATE DATABASE EmployeeManagementDB;
END;
GO

USE EmployeeManagementDB;
GO

SELECT DB_NAME() AS CurrentDatabase;
GO
