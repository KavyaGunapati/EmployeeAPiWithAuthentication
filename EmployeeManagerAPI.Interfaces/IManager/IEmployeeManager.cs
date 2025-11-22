using EmployeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Interfaces.IManager
{
    public interface IEmployeeManager
    {
        Task<IEnumerable<EmployeeWithDepartment>> GetAllAsync();
        Task<EmployeeWithDepartment> GetByIdAsync(int id);
        Task AddAsync(EmployeeCreate employeeCreate);
        Task UpdateAsync(int id, EmployeeUpdate employeeUpdate);
        Task UpdatePatchAsync(EmployeePatch employeePatch);
        Task DeleteAsync(int id);
        Task<bool> EmployeeRegister(EmployeeRegister employeeRegister);
        Task<bool> EmployeeLogin(EmployeeLogin employeeLogin);
        Task<IEnumerable<EmployeeWithDepartment>> GetActiveEmployees();
        Task<IEnumerable<EmployeeWithDepartment>> FilterEmployees(EmployeeFilter employeeFilter);
    }
}
