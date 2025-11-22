
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerAPI.Models.DTOs
{
    
    public class DepartmentCreate
    {
        [Required, MaxLength(100, ErrorMessage = "Department name must be less than 100 characters")]
        public string DeptName { get; set; } = null!;

        [Required, MaxLength(10, ErrorMessage = "Department code must be less than or equal to 10 characters")]
        public string DeptCode { get; set; } = null!;
    }
   
}
