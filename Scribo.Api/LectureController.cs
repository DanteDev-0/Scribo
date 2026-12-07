using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Scribo.Core.Dtos;
using Scribo.Core.Interfaces;
using Scribo.Infrastructure.Repositories;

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
        [EnableRateLimiting("upload")]
        [RequestSizeLimit(104_857_600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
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
        [EnableRateLimiting("upload")]
        public async Task<IActionResult> RetryLectureAsync(int id) 
        {
            await _serviceManager.LectureService.RetryLectureAsync(id);
            return Accepted();
            
        }

        [HttpGet("check-duplicate")]
        public async Task<IActionResult> CheckDuplicate([FromQuery] string courseName, [FromQuery] string subject)
        {
            if (string.IsNullOrWhiteSpace(courseName) || string.IsNullOrWhiteSpace(subject))
                return BadRequest("Ders adı ve konu boş olamaz.");

            var exists = await _serviceManager.LectureService.IsDuplicateSubjectAsync(courseName, subject);
            return Ok(new { exists });
        }

        [HttpPost("{id:int}/resummarize")]
        public async Task<IActionResult> ResummarizeAsync(int id, CancellationToken cancellationToken)
        {
            await _serviceManager.LectureService.ResummarizeLectureAsync(id, cancellationToken);
            return Accepted(new { id, message = "Yeniden özetleme kuyruğuna alındı." });
        }
    }
}
