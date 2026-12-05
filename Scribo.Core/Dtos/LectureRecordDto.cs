

namespace Scribo.Core.Dtos
{
    public record LectureRecordDto
    {
        public int Id { get; init; }
        public string CourseName { get; init; } = string.Empty;
        public string Subject { get; init; } = string.Empty;
        public string? FormattedNotes { get; init; } = null;
        public string Status { get; set; } = string.Empty;
        public int DurationSeconds { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? CompletedAt { get; init; }
        public string? ErrorMessage { get; set; }
        public int Progress { get; set; } = 0;
        public string? ProgressMessage { get; set; }

    }
}
