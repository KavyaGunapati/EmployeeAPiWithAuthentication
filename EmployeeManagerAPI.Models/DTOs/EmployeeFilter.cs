namespace EmployeeManagerAPI.Models.DTOs
{
    public class EmployeeFilter
    {
        public int? DepartmentId { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }
        public int? ManagerId { get; set; }
    }
}
