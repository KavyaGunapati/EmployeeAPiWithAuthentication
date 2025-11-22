using EmployeeManagerAPI.Interfaces.IServices;
using EmployeeManagerAPI.Models.DTOs;
using EmpolyeeManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;
        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] DepartmentCreate departmentCreate)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                await _service.AddAsync(departmentCreate);
                return Ok("Department Added Succesfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500,new { error = ex.Message });
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok("Department Deleted Succesfully");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Department not found" });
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
                var departments = await _service.GetAllAsync();
                return Ok(departments);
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
                var department = await _service.GetByIdAsync(id);
                return Ok(department);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Department not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DepartmentCreate department)
        {
            try
            {
                await _service.UpdateAsync(id, department);
                return Ok("Department updated Successfully");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Department not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAsync(int id, DepartmentCreate departmentPatch)
        {
            try {
                await _service.UpdatePatchAsync(id, departmentPatch);
                return Ok("Patched");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Department not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
