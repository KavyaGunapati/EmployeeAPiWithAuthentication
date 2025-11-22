using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeeLogin
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
