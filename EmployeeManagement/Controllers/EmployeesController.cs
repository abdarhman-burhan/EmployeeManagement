using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly DatabaseConnection _databaseConnection;

        public EmployeesController(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public IActionResult Index(string search , string department)
        {
            List<Employee> employees = new List<Employee>();

            using (var connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query;

                query = "SELECT Id, Name, Email, Age, Depatment, Salary FROM Employees WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += " AND Name LIKE @Search";
                }
                if (!string.IsNullOrWhiteSpace(department)) 
                {
                    query += " AND Depatment = @Department";
                }

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        command.Parameters.AddWithValue("@Search", "%" + search + "%");
                    }
                    if (!string.IsNullOrWhiteSpace(department)) 
                    {
                        command.Parameters.AddWithValue("@Department", department);
                    }
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Employee employee = new Employee();

                            employee.Id = Convert.ToInt32(reader["Id"]);
                            employee.Name = reader["Name"].ToString();
                            employee.Email = reader["Email"].ToString();
                            employee.Age = Convert.ToInt32(reader["Age"]);
                            employee.Department = reader["Depatment"].ToString();
                            employee.Salary = Convert.ToDecimal(reader["Salary"]);

                            employees.Add(employee);
                        }
                    }
                }
            }

            return View(employees);
        }


        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }
            using (var connection = _databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO Employees
                (Name, Email, Age, Depatment, Salary) 
                VALUES 
                (@Name, @Email, @Age, @Depatment, @Salary)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", employee.Name);
                    command.Parameters.AddWithValue("@Email", employee.Email);
                    command.Parameters.AddWithValue("@Age", employee.Age);
                    command.Parameters.AddWithValue("@Depatment", employee.Department);
                    command.Parameters.AddWithValue("@Salary", employee.Salary);

                    command.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }
        
        public IActionResult Edit(int id) 
        {
            using (var connection= _databaseConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT Id, Name, Email, Age, Depatment, Salary FROM Employees WHERE Id=@Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            Employee employee = new Employee();
                            employee.Id = Convert.ToInt32(reader["Id"]);
                            employee.Name = reader ["Name"].ToString();
                            employee.Email = reader["Email"].ToString();
                            employee.Age = Convert.ToInt32(reader["Age"]);
                            employee.Department = reader["Depatment"].ToString();
                            employee.Salary = Convert.ToDecimal(reader["Salary"]);

                            return View(employee);
                        }
                        
                    }

                }
            }
            return NotFound();
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }
            using (var connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"UPDATE Employees
                         SET Name=@Name,
                             Email=@Email,
                             Age=@Age,
                             Depatment=@Depatment,
                             Salary=@Salary
                         WHERE Id=@Id";

                using (SqlCommand command = new SqlCommand(query,connection) )
                {
                    command.Parameters.AddWithValue("@Name", employee.Name);
                    command.Parameters.AddWithValue("@Email", employee.Email);
                    command.Parameters.AddWithValue("@Age", employee.Age);
                    command.Parameters.AddWithValue("@Depatment", employee.Department);
                    command.Parameters.AddWithValue("@Salary", employee.Salary);
                    command.Parameters.AddWithValue("@Id", employee.Id);

                    command.ExecuteNonQuery();
                
                }

            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) 
        {
            using (var connection= _databaseConnection.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Employees WHERE Id=@Id";
                using (SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery ();
                }
            }
            return RedirectToAction("Index");
        }
    }
}