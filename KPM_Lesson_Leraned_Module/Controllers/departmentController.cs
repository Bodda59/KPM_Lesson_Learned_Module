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
    public class FunctionController : ControllerBase
    {
        public readonly functionService _functionService;

        public FunctionController(functionService functionService)
        {
            _functionService = functionService;
        }

        [HttpPost("AddFunction")]
        public async Task<IActionResult> CreateFunction([FromBody] functionDTO functionDTO)
        {
            var createdFunction = await _functionService.CreateFunction(functionDTO);
            if (createdFunction == null)
            {
                return BadRequest("Function with the same name already exists.");
            }
            return Ok(createdFunction);
        }

        [HttpGet("GetAllFunctions")]
        public async Task<IActionResult> GetAllFunctions()
        {
            var functions = await _functionService.GetAllFunctions();
            return Ok(functions);
        }

        [HttpGet("GetFunctionById/{id}")]
        public async Task<IActionResult> GetFunctionById(Guid id)
        {
            var function = await _functionService.GetFunctionById(id);
            if (function == null)
            {
                return NotFound("Function not found.");
            }
            return Ok(function);
        }

        [HttpPut("UpdateFunction/{id}")]
        public async Task<IActionResult> UpdateFunction(Guid id, [FromBody] functionDTO functionDTO)
        {
            var updatedFunction = await _functionService.UpdateFunction(id, functionDTO);
            if (updatedFunction == false)
            {
                return NotFound("Function not found.");
            }
            return Ok(updatedFunction);
        }

        [HttpDelete("DeleteFunction/{id}")]
        public async Task<IActionResult> DeleteFunction(Guid id)
        {
            var deletedFunction = await _functionService.DeleteFunction(id);
            if (deletedFunction == false)
            {
                return NotFound("Function not found.");
            }
            return Ok(deletedFunction);
        }
    }

}
