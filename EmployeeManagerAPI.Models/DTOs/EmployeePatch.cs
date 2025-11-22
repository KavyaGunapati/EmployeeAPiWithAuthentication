namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeePatch
    {
        public int EmployeeId { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public decimal? Salary { get; set; }
    }
}
