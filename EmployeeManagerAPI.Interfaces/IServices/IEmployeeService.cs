using EmployeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Interfaces.IServices
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeWithDepartment>> GetAllAsync();
        Task<EmployeeWithDepartment> GetByIdAsync(int id);
        Task AddAsync(EmployeeCreate employeeCreate);
        Task UpdateAsync(int id, EmployeeUpdate employeeUpdate);
        Task UpdatePatchAsync( EmployeePatch employeePatch);
        Task<IEnumerable<EmployeeWithDepartment>> GetActiveEmployees();
        Task<IEnumerable<EmployeeWithDepartment>> FilterEmployees(EmployeeFilter employeeFilter);
        Task<bool> EmployeeRegister(EmployeeRegister employeeRegister);
        Task<bool> EmployeeLogin(EmployeeLogin employeeLogin);
        Task DeleteAsync(int id);
    }
}
