using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeManagerAPI.DataAccess.Entities
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [MaxLength(100)]
        [Required]
        public string DepartmentName { get; set; } = null!;

        [MaxLength(10)]
        [Required]
        public string Code { get; set; } = null!;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}

