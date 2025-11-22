using EmployeeManagerAPI.Interfaces.IServices;
using EmployeeManagerAPI.Models.DTOs;
using EmployeeManagerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly TokenService _tokenService;
        public AuthController(IEmployeeService service, TokenService tokenService)
        {
            _service = service;
            _tokenService = tokenService;
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> EmployeeLogin(EmployeeLogin employeeLogin)
        {
            try
            {
                var isValid = await _service.EmployeeLogin(employeeLogin);
                if (!isValid) return Unauthorized("Invalid credentials");
                var token = _tokenService.GenerateToken(employeeLogin.Email);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> EmployeeRegister(EmployeeRegister employeeRegister)
        {
            try
            {
                var success = await _service.EmployeeRegister(employeeRegister);
                if (!success) return BadRequest("Email already exists");
                return Ok(new { message = "Registration successful" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
