using EmployeeManagerAPI.Interfaces.IServices;
using EmployeeManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] EmployeeCreate employeeCreate)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                await _service.AddAsync(employeeCreate);
                return Ok("Employee Added Succesfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok("Employee Deleted Succesfully");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Employee not found" });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            try
            {
                var employees = await _service.GetAllAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIDAsync([FromRoute] int id)
        {
            try
            {
                var employee = await _service.GetByIdAsync(id);
                return Ok(employee);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Employee not found" });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] EmployeeUpdate employeeUpdate)
        {
            try
            {
                await _service.UpdateAsync(id, employeeUpdate);
                return Ok("Employee updated Successfully");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Employee not found" });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAsync(EmployeePatch employeePatch)
        {
            try {
                await _service.UpdatePatchAsync(employeePatch);
                return Ok("Patched");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Employee not found" });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost("Filter")]
        public async Task<IActionResult> FilterAsync(EmployeeFilter employeeFilter)
        {
            try
            {
                var employees = await _service.FilterEmployees(employeeFilter);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("activeEmployees")]
        public async Task<IActionResult> GetActiveEmployees()
        {
            try
            {
                var employees = await _service.GetActiveEmployees();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
       
       
    }
}
