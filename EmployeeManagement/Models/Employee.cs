using System.ComponentModel.DataAnnotations;
namespace EmployeeManagement.Models


{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100,MinimumLength =2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage ="Please enter a valid email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Age is required")]

        [Range(18,65,ErrorMessage ="Age must be between 18 and 65")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; }
        [Required(ErrorMessage = "Salary is required ")]

        [Range(0.01, 1000000,ErrorMessage = "Salary must be greater than 0")]
        public decimal Salary { get; set; }

    }
}
