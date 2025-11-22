using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeeUpdate
    {
        [Required, MaxLength(50)]
        public string FName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LName { get; set; } = string.Empty;

        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
    }
}
