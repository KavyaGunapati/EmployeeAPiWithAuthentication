using EmployeeManagerAPI.Interfaces.IManager;
using EmployeeManagerAPI.Interfaces.IServices;
using EmployeeManagerAPI.Models.DTOs;
using EmpolyeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentManager _manager;
        public DepartmentService(IDepartmentManager manager)
        {
            _manager = manager;
        }
        public async Task AddAsync(DepartmentCreate departmentCreate)
        {
            await _manager.AddAsync(departmentCreate);
        }

        public async Task DeleteAsync(int id)
        {
            await _manager.DeleteAsync(id);
        }

        public async Task<IEnumerable<DepartmentResponse>> GetAllAsync()
        {
            return await _manager.GetAllAsync();
        }

        public async Task<DepartmentResponse> GetByIdAsync(int id)
        {
            return await _manager.GetByIdAsync(id);
        }

        public async Task UpdateAsync(int id, DepartmentCreate departmentUpdate)
        {
            await _manager.UpdateAsync(id, departmentUpdate);
        }

        public async Task UpdatePatchAsync(int id, DepartmentCreate departmentPatch)
        {
            await _manager.UpdatePatchAsync(id, departmentPatch);
        }
    }
}
