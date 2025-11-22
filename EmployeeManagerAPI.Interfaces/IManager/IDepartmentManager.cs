using EmployeeManagerAPI.Models.DTOs;
using EmpolyeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Interfaces.IManager
{
    public interface IDepartmentManager
    {
        Task<IEnumerable<DepartmentResponse>> GetAllAsync();
        Task<DepartmentResponse> GetByIdAsync(int id);
        Task AddAsync(DepartmentCreate departmentCreate);
        Task UpdateAsync(int id, DepartmentCreate departmentUpdate);
        Task UpdatePatchAsync(int id, DepartmentCreate departmentPatch);
        Task DeleteAsync(int id);

    }
}
