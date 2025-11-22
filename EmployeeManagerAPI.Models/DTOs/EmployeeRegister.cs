using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerAPI.Models.DTOs
{

    public class EmployeeRegister
    {
        [Required, MaxLength(50)]
        public string FName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string LName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }
    }

}
