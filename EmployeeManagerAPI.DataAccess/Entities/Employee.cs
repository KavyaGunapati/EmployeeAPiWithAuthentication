using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagerAPI.DataAccess.Entities
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; } = null!;

        [MaxLength(50)]
        [Required]
        public string LastName { get; set; } = null!;

        [MaxLength(100), EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;

        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; } 
        public ICollection<Employee>? Subordinates { get; set; } 

        public string PasswordHash { get; set; } = null!; 

        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
