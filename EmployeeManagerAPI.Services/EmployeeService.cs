using EmployeeManagerAPI.Interfaces.IManager;
using EmployeeManagerAPI.Interfaces.IServices;
using EmployeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeManager _manager;
        public EmployeeService(IEmployeeManager manager)
        {
            _manager = manager;
        }
        public async Task AddAsync(EmployeeCreate employeeCreate)
        {
            await _manager.AddAsync(employeeCreate);
        }

        public async Task DeleteAsync(int id)
        {
            await _manager.DeleteAsync(id);
        }

        public async Task<bool> EmployeeLogin(EmployeeLogin employeeLogin)
        {
            return await _manager.EmployeeLogin(employeeLogin);
        }

        public async Task<bool> EmployeeRegister(EmployeeRegister employeeRegister)
        {
            return await _manager.EmployeeRegister(employeeRegister);
        }

        public async Task<IEnumerable<EmployeeWithDepartment>> FilterEmployees(EmployeeFilter employeeFilter)
        {
            return await _manager.FilterEmployees(employeeFilter);
        }

        public async Task<IEnumerable<EmployeeWithDepartment>> GetActiveEmployees()
        {
            return await _manager.GetActiveEmployees();
        }

        public async Task<IEnumerable<EmployeeWithDepartment>> GetAllAsync()
        {
            return await _manager.GetAllAsync();
        }

        public async Task<EmployeeWithDepartment> GetByIdAsync(int id)
        {
            return await _manager.GetByIdAsync(id);
        }

        public async Task UpdateAsync(int id, EmployeeUpdate employeeUpdate)
        {
            await _manager.UpdateAsync(id, employeeUpdate);
        }

        public async Task UpdatePatchAsync(EmployeePatch employeePatch)
        {
            await _manager.UpdatePatchAsync(employeePatch);
        }
    }
}
