using Employee.BL.Abstractions;
using Employee.BL.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeDto dto)
        {
            var empId = await _service.CreateEmployee(dto);
            return Ok(new { EmployeeId = empId });
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _service.GetEmployeeById(id);
            return employee == null ? NotFound() : Ok(employee);
        }

        [AllowAnonymous]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeDto dto)
        {
            var updated = await _service.UpdateEmployee(id, dto);
            return updated ? Ok("Updated") : NotFound();
        }
    }
}
