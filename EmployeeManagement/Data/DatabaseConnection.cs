using Microsoft.Data.SqlClient;
namespace EmployeeManagement.Data
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;
        public DatabaseConnection(IConfiguration configuration)
        {

                _connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
       
            
            
            
    }
}
