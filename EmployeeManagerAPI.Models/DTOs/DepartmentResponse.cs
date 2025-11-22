namespace EmpolyeeManagerAPI.Models.DTOs
{
    public class DepartmentResponse
    {
        public int Id { get; set; }
        public string DeptName { get; set; } = null!;
        public string DeptCode { get; set; } = null!;
    }
}
