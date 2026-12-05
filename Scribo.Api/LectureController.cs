using Microsoft.AspNetCore.Mvc;
using Scribo.Core.Dtos;
using Scribo.Core.Interfaces;

namespace Scribo.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class LectureController(IServiceManager serviceManager) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;

        [HttpGet]
        public async Task<IActionResult> GetLecturesByCourse([FromQuery] string? courseName = null, [FromQuery] DateTime? date = null)
        {
            var records = await _serviceManager.LectureService
                .GetAllLectureRecordsByCourseNameAsync(courseName, date, false);

            return Ok(records);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSingleLectureRecord(int id)
        {
            var record = await _serviceManager.LectureService
                .GetSingleLectureRecordAsync(id, false);

            if (record is null)
                return NotFound();

            return Ok(record);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLectureRecord([FromForm] LectureRecordForCreationDto recordDto, CancellationToken cancellationToken)
        {
            if (recordDto is null || recordDto.AudioFile is null || recordDto.AudioFile.Length == 0)
                return BadRequest("Geçerli bir ses dosyası yüklemelisiniz.");

            var createdRecord = await _serviceManager.LectureService.CreateLectureRecordAsync(recordDto, cancellationToken);
            return AcceptedAtAction(nameof(GetSingleLectureRecord), new { id = createdRecord.Id }, createdRecord);
        }

        [HttpDelete("{id}/soft-delete")]
        public async Task<IActionResult> SoftDeleteById(int id)
        {
            await _serviceManager.LectureService.SoftDeleteByIdAsync(id);
            return NoContent();
        }

        [HttpGet("courses")]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _serviceManager.LectureService.GetCourseSummariesAsync();
            return Ok(courses);
        }

        [HttpPost("{id:int}/retry")]

        public async Task<IActionResult> RetryLectureAsync(int id) 
        {
            await _serviceManager.LectureService.RetryLectureAsync(id);
            return Accepted();
            
        }
    }
}
