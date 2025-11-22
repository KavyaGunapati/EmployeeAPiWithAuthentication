using AutoMapper;
using EmployeeManagerAPI.DataAccess.Entities;
using EmployeeManagerAPI.Interfaces.IGenericRepository;
using EmployeeManagerAPI.Interfaces.IManager;
using EmployeeManagerAPI.Models.DTOs;
namespace EmployeeManagerAPI.Managers
{
    public class Employeemanager : IEmployeeManager
    {
        private readonly IGenericRepository<Employee> _repository;
        private readonly IMapper _mapper;
        public Employeemanager(IGenericRepository<Employee> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<EmployeeWithDepartment>> GetActiveEmployees()
        {
            try
            {
                var employees = await _repository.GetAllAsync();
                var activeEmployee = employees.Where(e => e.IsActive).ToList();
                return _mapper.Map<IEnumerable<EmployeeWithDepartment>>(employees);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching active employees: {ex.Message}", ex);
            }
        }
        public async Task AddAsync(EmployeeCreate employeeCreate)
        {
            try
            {
                var employee = _mapper.Map<Employee>(employeeCreate);
                employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(employee.PasswordHash);
                await _repository.AddAsync(employee);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding employee: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var employee = await _repository.GetByIdAsync(id);
                if (employee == null) throw new KeyNotFoundException("Employee not found");
                employee.IsActive = false;
                await _repository.UpdateAsync(employee);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting employee: {ex.Message}", ex);
            }

        }

        public async Task<IEnumerable<EmployeeWithDepartment>> FilterEmployees(EmployeeFilter employeeFilter)
        {
            try
            {
                var employees = await _repository.GetAllAsync();
                var query = employees.AsQueryable();
                if (employeeFilter.DepartmentId.HasValue)
                {
                    query = query.Where(e => e.DepartmentId == employeeFilter.DepartmentId);
                }
                if (!string.IsNullOrWhiteSpace(employeeFilter.Search))
                {
                    query = query.Where(e => e.FirstName.ToLower().Contains(employeeFilter.Search.ToLower()) || e.LastName.ToLower().Contains(employeeFilter.Search.ToLower()));
                }
                if (employeeFilter.MinSalary.HasValue)
                {
                    query = query.Where(e => e.Salary >= employeeFilter.MinSalary);
                }
                if (employeeFilter.MaxSalary.HasValue)
                {
                    query = query.Where(e => e.Salary <= employeeFilter.MaxSalary);
                }
                if (employeeFilter.IsActive.HasValue)
                {
                    query = query.Where(e => e.IsActive == employeeFilter.IsActive);
                }
                if (employeeFilter.ManagerId.HasValue)
                {
                    query = query.Where(e => e.ManagerId == employeeFilter.ManagerId);
                }
                return _mapper.Map<IEnumerable<EmployeeWithDepartment>>(query.ToList());
            }
            catch (Exception ex)
            {
                throw new Exception($"Error filtering employees: {ex.Message}", ex);
            }

        }

        public async Task<IEnumerable<EmployeeWithDepartment>> GetAllAsync()
        {
            try
            {
                var employees = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<EmployeeWithDepartment>>(employees);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching employees: {ex.Message}", ex);
            }

        }

        public async Task<EmployeeWithDepartment> GetByIdAsync(int id)
        {
            try
            {
                var employee = await _repository.GetByIdAsync(id);
                if (employee == null) throw new KeyNotFoundException("Employee not found");
                return _mapper.Map<EmployeeWithDepartment>(employee);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting employee: {ex.Message}", ex);
            }

        }

        public async Task UpdateAsync(int id, EmployeeUpdate employeeUpdate)
        {
            try
            {
                var employee = await _repository.GetByIdAsync(id);
                if (employee == null) throw new KeyNotFoundException("Employee not found");

                _mapper.Map(employeeUpdate, employee);
                await _repository.UpdateAsync(employee);
            }

            catch (Exception ex)
            {
                throw new Exception($"Error updating employee: {ex.Message}", ex);
            }

        }

        public async Task UpdatePatchAsync(EmployeePatch employeePatch)
        {
            try
            {
                var employee = await _repository.GetByIdAsync(employeePatch.EmployeeId);
                if (employee == null) throw new KeyNotFoundException("Employee not found");

                _mapper.Map(employeePatch, employee);
                await _repository.UpdateAsync(employee);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error patching employee: {ex.Message}", ex);
            }

        }

        public async Task<bool> EmployeeRegister(EmployeeRegister employeeRegister)
        {
            try
            {
                var employees = await _repository.GetAllAsync();
                if (employees.Any(e => e.Email == employeeRegister.Email)) return false;
                var newEmployee = new Employee
                {
                    FirstName=employeeRegister.FName,
                    LastName=employeeRegister.LName,

                    Email = employeeRegister.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(employeeRegister.Password),
                    Salary = employeeRegister.Salary,
                    DepartmentId = employeeRegister.DepartmentId,
                    ManagerId = employeeRegister.ManagerId,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                };
                await _repository.AddAsync(newEmployee);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error registering employee: {ex.Message}", ex);
            }

        }

        public async Task<bool> EmployeeLogin(EmployeeLogin employeeLogin)
        {
            try
            {
                var employees = await _repository.GetAllAsync();
                var employee = employees.FirstOrDefault(e => e.Email == employeeLogin.Email);
                if (employee == null) return false;
                return BCrypt.Net.BCrypt.Verify(employeeLogin.Password, employee.PasswordHash);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error logging in employee: {ex.Message}", ex);
            }

        }
    }
}
