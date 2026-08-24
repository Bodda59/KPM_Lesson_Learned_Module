using Application.DTOs;
using Application.Services.DepartmentFunction;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KPM_Lesson_Leraned_Module.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class departmentFunctionController : ControllerBase
    {
        public readonly departmentFunctionService _departmentFunctionService;

        public departmentFunctionController(departmentFunctionService departmentFunctionService)
        {
            _departmentFunctionService = departmentFunctionService;
        }

        [HttpPost("CreateDepartmentFunction")]
        public async Task<IActionResult> CreateDepartmentFunction([FromBody] departmentFunctionDTO dto)
        {
            var created = await _departmentFunctionService.CreateDepartmentFunction(dto);
            if (created == null)
            {
                return BadRequest("Department function already exists or invalid IDs.");
            }
            return Ok(created);
        }

        [HttpGet("GetAllDepartmentFunctions")]
        public async Task<IActionResult> GetAllDepartmentFunctions()
        {
            var result = await _departmentFunctionService.GetAllDepartmentFunctions();
            return Ok(result);
        }

        [HttpGet("GetDepartmentFunction/{functionId}/{departmentId}")]
        public async Task<IActionResult> GetDepartmentFunction(Guid functionId, Guid departmentId)
        {
            var result = await _departmentFunctionService.GetDepartmentFunction(functionId, departmentId);
            if (result == null)
            {
                return NotFound("Department function not found.");
            }
            return Ok(result);
        }

        [HttpDelete("DeleteDepartmentFunction/{functionId}/{departmentId}")]
        public async Task<IActionResult> DeleteDepartmentFunction(Guid functionId, Guid departmentId)
        {
            var deleted = await _departmentFunctionService.DeleteDepartmentFunction(functionId, departmentId);
            if (!deleted)
            {
                return NotFound("Department function not found.");
            }
            return Ok();
        }
    }
}