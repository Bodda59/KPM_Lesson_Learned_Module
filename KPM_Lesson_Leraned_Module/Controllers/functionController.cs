using Application.DTOs;
using Application.Services.Department;
using Application.Services.Industry;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace KPM_Lesson_Leraned_Module.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        public readonly departmentService _departmentService;

        public DepartmentController(departmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] departmentDTO departmentDTO)
        {
            var createdDepartment = await _departmentService.CreateDepartment(departmentDTO);
            if (createdDepartment == null)
            {
                return BadRequest("Department with the same name already exists.");
            }
            return Ok(createdDepartment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartments();
            return Ok(departments);
        }

        [HttpGet("GetDepartmentById/{id}")]
        public async Task<IActionResult> GetDepartmentById(Guid id)
        {
            var department = await _departmentService.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound("Department not found.");
            }
            return Ok(department);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] departmentDTO departmentDTO)
        {
            var updatedDepartment = await _departmentService.UpdateDepartment(id, departmentDTO);
            if (updatedDepartment == false)
            {
                return NotFound("Department not found.");
            }
            return Ok(updatedDepartment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(Guid id)
        {
            var deletedDepartment = await _departmentService.DeleteDepartment(id);
            if (deletedDepartment == null)
            {
                return NotFound("Department not found.");
            }
            return Ok(deletedDepartment);
        }
    }

}
