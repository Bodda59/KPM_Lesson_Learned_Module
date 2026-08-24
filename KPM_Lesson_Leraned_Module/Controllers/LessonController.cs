using Application.DTOs;
using Application.Services.Lesson;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KPM_Lesson_Leraned_Module.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class LessonController : ControllerBase
    {
        public readonly LessonService _lessonService;

        public LessonController(LessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpPost("CreateLesson")]
        public async Task<IActionResult> CreateLesson([FromBody] LessonDTO dto)
        {
            var created = await _lessonService.CreateLesson(dto);
            if (created == null)
            {
                return BadRequest("Invalid department, function, or industry.");
            }
            return Ok(created);
        }

        [HttpGet("GetAllLessons")]
        public async Task<IActionResult> GetAllLessons()
        {
            var result = await _lessonService.GetAllLessons();
            return Ok(result);
        }

        [HttpGet("GetLessonById/{id}")]
        public async Task<IActionResult> GetLessonById(Guid id)
        {
            var result = await _lessonService.GetLessonById(id);
            if (result == null)
            {
                return NotFound("Lesson not found.");
            }
            return Ok(result);
        }

        [HttpPut("UpdateLesson")]
        public async Task<IActionResult> UpdateLesson([FromBody] LessonDTO dto)
        {
            var updated = await _lessonService.UpdateLesson(dto);
            if (!updated)
            {
                return NotFound("Lesson not found.");
            }
            return Ok();
        }

        [HttpDelete("DeleteLesson/{id}")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            var deleted = await _lessonService.DeleteLesson(id);
            if (!deleted)
            {
                return NotFound("Lesson not found.");
            }
            return Ok();
        }
    }
}