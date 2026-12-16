# Employee Management System
This is a simple Employee Management System that I built using ASP.NET Core MVC and SQL Server.
I created this project to practice working with ASP.NET Core MVC, C#, SQL Server, CRUD operations, form validation, search, and filtering.

## Features
- Add new employees
- View all employees
- Edit employee information
- Delete employees
- Search employees by name
- Filter employees by department
- Form validation
- Responsive design
  
## Technologies
- C#
- ASP.NET Core MVC
- .NET 8
- SQL Server
- Microsoft.Data.SqlClient
- HTML
- CSS
- Bootstrap
- Razor Views

## Database
The project uses SQL Server to store employee information.
The `Employees` table contains:
- Id
- Name
- Email
- Age
- Department
- Salary
  
I used `Microsoft.Data.SqlClient` and SQL commands to connect the application to the database.

## Project Structure
- `Controllers` - Contains the EmployeesController
- `Data` - Contains the database connection
- `Models` - Contains the Employee model
- `Views` - Contains the application pages
- `wwwroot` - Contains CSS, JavaScript, and other static files
- `Program.cs` - Application configuration
- `appsettings.json` - Database connection and application settings

## CRUD Operations
The application supports:
- **Create** – Add a new employee
- **Read** – Display employees
- **Update** – Edit employee information
- **Delete** – Delete an employee

## Search and Filter
The employee list includes:
- Search by employee name
- Filter by department
Available departments:
- IT
- HR
- Finance

## Validation
I used Data Annotations in the `Employee` model to validate the entered data.
For example:
- Name is required
- Email must be valid
- Age must be between 18 and 65
- Department is required
- Salary must be greater than 0

## User Interface
I used Bootstrap to style the application and make the pages responsive.
The project includes styled:
- Forms
- Buttons
- Tables
- Search and filter controls
- Validation messages
- Navigation

## How to Run

### 1. Clone the repository
Clone this repository to your computer.

### 2. Open the project
Open `EmployeeManagement.sln` using Visual Studio 2022.

### 3. Database
The project uses SQL Server LocalDB.
The connection string is configured in `appsettings.json`.
The database name is:
```text
EmployeeManagement
```

### 4. Run the project
Build the project and run it from Visual Studio.
The application will open in the browser.

## Screenshots

### Employees List
![Employees List](EmployeeManagement/screenshots/Employees%20List.png)

### Add Employee
![Add Employee](EmployeeManagement/screenshots/Add%20Employee.png)

### Edit Employee
![Edit Employee](EmployeeManagement/screenshots/Edit%20Employee.png)

### Search & Filter
![Search & Filter](EmployeeManagement/screenshots/Search%20%26%20Filter.png)

## What I Learned

While building this project, I practiced:
- ASP.NET Core MVC
- C#
- SQL Server
- SQL queries
- CRUD operations
- Razor Views
- Data validation
- Dependency Injection
- Bootstrap
- Connecting an ASP.NET Core application to a database

## Author
**Abdelrahman Mostafa**
Software Engineering Graduate
Interested in .NET and Web Development.
