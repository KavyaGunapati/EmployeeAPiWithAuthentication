using AutoMapper;
using EmployeeManagerAPI.DataAccess.Entities;
using EmployeeManagerAPI.Interfaces.IGenericRepository;
using EmployeeManagerAPI.Interfaces.IManager;
using EmployeeManagerAPI.Models.DTOs;
using EmpolyeeManagerAPI.Models.DTOs;

namespace EmployeeManagerAPI.Managers
{
    public class DepartmentManager : IDepartmentManager
    {
        private readonly IGenericRepository<Department> _repository;
        private readonly IMapper _mapper;
        public DepartmentManager(IGenericRepository<Department> repository, IMapper mappper)
        {
            _repository = repository;
            _mapper = mappper;
        }

        public async Task AddAsync(DepartmentCreate departmentCreate)
        {
            try
            {
                var dept = _mapper.Map<Department>(departmentCreate);
                await _repository.AddAsync(dept);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding Department: {ex.Message}",ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try {
                var dept = await _repository.GetByIdAsync(id);
                if (dept == null) throw new KeyNotFoundException("Department not found");
                await _repository.DeleteAsync(dept);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Department: {ex.Message}", ex);
            }

        }

        public async Task<IEnumerable<DepartmentResponse>> GetAllAsync()
        {
            try
            {
                var depts = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<DepartmentResponse>>(depts);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting Departments: {ex.Message}", ex);
            }
        }

        public async Task<DepartmentResponse> GetByIdAsync(int id)
        {
            try
            {
                var dept = await _repository.GetByIdAsync(id);
                if(dept == null)
                       throw new KeyNotFoundException("Department not found");

                return _mapper.Map<DepartmentResponse>(dept);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting Department: {ex.Message}", ex);
            }
        }

        public async Task UpdateAsync(int id, DepartmentCreate departmentUpdate)
        {
            try
            {
                var dept = await _repository.GetByIdAsync(id);
                if (dept == null)
                    throw new KeyNotFoundException("Department not found");
                _mapper.Map(departmentUpdate, dept);
                await _repository.UpdateAsync(dept);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Department: {ex.Message}", ex);
            }

        }
        public async Task UpdatePatchAsync(int id, DepartmentCreate departmentPatch)
        {
            try
            {
                var dept = await _repository.GetByIdAsync(id);
                if (dept == null)
                    throw new KeyNotFoundException("Department not found");
                _mapper.Map(departmentPatch, dept);
                await _repository.UpdateAsync(dept);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while pathupdate Department: {ex.Message}", ex);
            }
            
        }
    }
}
