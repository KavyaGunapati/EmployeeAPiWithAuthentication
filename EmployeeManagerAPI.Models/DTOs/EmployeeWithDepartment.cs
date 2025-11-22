namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeeWithDepartment
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = null!;
        public string DepartmentCode { get; set; } = null!;
    }
}
