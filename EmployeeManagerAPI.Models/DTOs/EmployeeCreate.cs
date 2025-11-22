using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeeCreate
    {
        [Required, MaxLength(50)]
        public string FName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string LName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(100)]
        public string OfficialEmail { get; set; } = string.Empty;

        [Range(1, double.MaxValue, ErrorMessage = "Salary must be greater than 0")]
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }

        [Required, MinLength(6), MaxLength(20)]
        public string Password { get; set; } = null!;
    }
}
