using Application.DTOs;
using Application.Services.Industry;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace KPM_Lesson_Leraned_Module.Controllers
{
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class IndustryController : ControllerBase
    {
        public readonly IndustryService _industryService;

        public IndustryController(IndustryService industryService)
        {
            _industryService = industryService;
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> CreateIndustry([FromBody] IndustryDTO industryDTO)
        {
            var createdIndustry = await _industryService.CreateIndustry(industryDTO);
            if (createdIndustry == null)
            {
                return BadRequest("Industry with the same name already exists.");
            }
            return Ok(createdIndustry);
        }

        [HttpGet("GetAllIndustries")]
        public async Task<IActionResult> GetAllIndustries()
        {
            var industries = await _industryService.GetAllIndustries();
            return Ok(industries);
        }

        [HttpGet("GetIndustryById/{id}")]
        public async Task<IActionResult> GetIndustryById(Guid id)
        {
            var industry = await _industryService.GetIndustryById(id);
            if (industry == null)
            {
                return NotFound("Industry not found.");
            }
            return Ok(industry);
        }

        [HttpPut("UpdateIndustry/{id}")]
        public async Task<IActionResult> UpdateIndustry(Guid id, [FromBody] IndustryDTO industryDTO)
        {
            var updatedIndustry = await _industryService.UpdateIndustry(id, industryDTO);
            if (updatedIndustry == null)
            {
                return NotFound("Industry not found.");
            }
            return Ok(updatedIndustry);
        }

        [HttpDelete("DeleteIndustry/{id}")]
        public async Task<IActionResult> DeleteIndustry(Guid id)
        {
            var deletedIndustry = await _industryService.DeleteIndustry(id);
            if (deletedIndustry == null)
            {
                return NotFound("Industry not found.");
            }
            return Ok(deletedIndustry);
        }
    }

}
