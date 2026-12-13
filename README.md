# Employee Management System (EMS)

A full-stack Employee Management System built using Angular, ASP.NET Core Web API, Entity Framework Core and Microsoft SQL Server.

The application provides employee management functionality, including employee listing, creation, editing and deletion, with form validation and API error handling.

## 1. Technology Stack

|Layer|Technology|
|---|---|
|Frontend|Angular 22|
|Backend|ASP.NET Core Web API (.NET 10)|
|ORM|Entity Framework Core 10|
|Database|Microsoft SQL Server|
|API Documentation|Swagger UI|

## 2. Project Structure

```
EMS-Assessment/
│
├── Database/
│   ├── Backup/
│   │   └── EmployeeManagementDB.bak
│   └── Scripts/
│       ├── 01_CreateDatabase.sql
│       ├── 02_CreateTables.sql
│       ├── 03_SeedData.sql
│       └── 04_TestQueries.sql
│
├── Back End/
│   └── EmployeeManagement/
│       ├── EmployeeManagement.slnx
│       └── EmployeeManagement.API/
│
├── Front End/
│   └── employee-management/
│
└── README.md
```

## 3. Prerequisites

Ensure the following tools are installed:

- Node.js and npm
    
- Angular CLI
    
- .NET 10 SDK
    
- Microsoft SQL Server
    
- SQL Server Management Studio (SSMS)
    
- Visual Studio or Visual Studio Code
    

## 4. Database Setup

The application uses a SQL Server database named `EmployeeManagementDB`.

### Option A: Create the database using SQL scripts

The `Database/Scripts/` directory contains four scripts.

|Script|Description|
|---|---|
|`01_CreateDatabase.sql`|Creates the database if it does not already exist.|
|`02_CreateTables.sql`|Creates the Departments and Employees tables, primary keys, foreign key constraints and unique indexes.|
|`03_SeedData.sql`|Inserts the default departments.|
|`04_TestQueries.sql`|Contains queries to verify the database records and setup.|

**Execution order:**

1. Open SQL Server Management Studio.
    
2. Connect to your SQL Server instance.
    
3. Execute `01_CreateDatabase.sql`.
    
4. Execute `02_CreateTables.sql`.
    
5. Execute `03_SeedData.sql`.
    
6. Execute `04_TestQueries.sql` to verify the database.
    

The default departments are:

- Engineering
    
- Human Resource
    
- Marketing
    
- Finance
    

**Important:** The table creation script is intended for a fresh